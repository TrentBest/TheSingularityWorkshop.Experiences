namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

/// <summary>
/// Deterministic spell-phase evaluator. It consumes normalized observations and accepted
/// affordance results; it does not acquire devices or perform spatial gesture recognition.
/// </summary>
public sealed class WeaveSession
{
    private readonly WeaveRecipe _recipe;
    private readonly List<WeaveThreadContribution> _threads = [];
    private readonly List<CastingAudioCue> _audioCues = [];
    private long _lastTimestampNanoseconds;
    private long _holdElapsedNanoseconds;
    private int _phaseIndex;
    private int _completedPhaseCount;
    private int _alternatingPressCount;
    private WeaveHand? _lastPressHand;
    private long _lastPressTimestampNanoseconds;
    private double _phaseRhythmPowerSum;
    private int _phaseRhythmPowerSamples;
    private double _overallRhythmPowerSum;
    private int _overallRhythmPowerSamples;
    private double _phaseProgress;
    private double _strain;
    private bool _connectionsMatchedAtPreviousObservation;
    private long _nextAudioSequence;
    private WeaveSessionState _state = WeaveSessionState.InProgress;
    private WeaveInterruptionReason _interruptionReason;

    private WeaveSession(WeaveRecipe recipe, string castId, long startTimestampNanoseconds)
    {
        _recipe = recipe;
        CastId = castId.Trim();
        RuneLayout = RuneLayoutGenerator.Create(recipe.RunePermutationSeed, recipe.AlignmentAspect, recipe.CoordinateFrameId);
        _lastTimestampNanoseconds = startTimestampNanoseconds;
    }

    /// <summary>Gets the stable identifier of this casting session.</summary>
    public string CastId { get; }
    /// <summary>Gets the stable identity of the recipe evaluated by this session.</summary>
    public string RecipeId => _recipe.RecipeId;
    /// <summary>Gets the deterministic rune layout selected by the recipe seed.</summary>
    public RuneLayout RuneLayout { get; }

    /// <summary>Starts a session after validating simultaneous trigger admission.</summary>
    public static WeaveSession Start(
        WeaveRecipe recipe,
        string castId,
        CastingAdmissionObservation admission)
    {
        ArgumentNullException.ThrowIfNull(recipe);
        ArgumentException.ThrowIfNullOrWhiteSpace(castId);
        if (!CastingAdmissionEvaluator.Evaluate(admission).IsAdmitted)
            throw new InvalidOperationException("Both hand triggers must be held simultaneously before a weave session can start.");

        return new WeaveSession(recipe, castId, admission.TimestampNanoseconds);
    }

    /// <summary>Applies the next normalized observation and returns the resulting authoritative snapshot.</summary>
    public WeaveSessionSnapshot Apply(WeaveObservation observation)
    {
        EnsureInProgress();

        if (observation.TimestampNanoseconds <= _lastTimestampNanoseconds)
        {
            Interrupt(WeaveInterruptionReason.NonMonotonicTimestamp);
            return Snapshot;
        }

        var deltaNanoseconds = observation.TimestampNanoseconds - _lastTimestampNanoseconds;
        _lastTimestampNanoseconds = observation.TimestampNanoseconds;

        if (deltaNanoseconds > _recipe.MaximumObservationGapNanoseconds)
        {
            Interrupt(WeaveInterruptionReason.StaleObservation);
            return Snapshot;
        }
        if (!observation.TrackingIsValid)
        {
            Interrupt(WeaveInterruptionReason.TrackingLost);
            return Snapshot;
        }
        if (!observation.FrameIsValid || !StringComparer.Ordinal.Equals(observation.CoordinateFrameId, _recipe.CoordinateFrameId))
        {
            Interrupt(WeaveInterruptionReason.InvalidFrame);
            return Snapshot;
        }
        if (!observation.LeftTriggerHeld || !observation.RightTriggerHeld)
        {
            Interrupt(WeaveInterruptionReason.TriggerReleased);
            return Snapshot;
        }

        var phase = _recipe.Phases[_phaseIndex];
        if (!ConnectionsMatch(phase, observation))
        {
            _connectionsMatchedAtPreviousObservation = false;
            ResetPhaseProgress();
            RemovePhaseThreads(phase.PhaseId);
            RecoverStrain(deltaNanoseconds);
            return Snapshot;
        }

        // The first matching sample establishes contact; it cannot prove that contact
        // was held during the interval that ended at this observation.
        var activeDeltaNanoseconds = _connectionsMatchedAtPreviousObservation ? deltaNanoseconds : 0L;
        _connectionsMatchedAtPreviousObservation = true;
        if (activeDeltaNanoseconds > 0 && !ApplyActiveStrain(activeDeltaNanoseconds))
            return Snapshot;

        if (phase.Mode == WeavePhaseMode.SustainedHold)
        {
            var remaining = phase.RequiredHoldNanoseconds - _holdElapsedNanoseconds;
            _holdElapsedNanoseconds += Math.Min(activeDeltaNanoseconds, remaining);
            _phaseProgress = (double)_holdElapsedNanoseconds / phase.RequiredHoldNanoseconds;
            UpdatePhaseThreads(phase, _phaseProgress);
            if (_holdElapsedNanoseconds >= phase.RequiredHoldNanoseconds)
                CompletePhase(phase, 1d);
        }
        else
        {
            ProcessAlternatingPresses(phase, observation);
            _phaseProgress = _alternatingPressCount <= 1
                ? 0d
                : Math.Min(1d, (double)(_alternatingPressCount - 1) / (phase.RequiredAlternatingPresses - 1));
            UpdatePhaseThreads(phase, _phaseProgress);
            if (_alternatingPressCount >= phase.RequiredAlternatingPresses)
            {
                var intensity = _phaseRhythmPowerSamples == 0
                    ? 0d
                    : _phaseRhythmPowerSum / _phaseRhythmPowerSamples;
                CompletePhase(phase, intensity);
            }
        }

        return Snapshot;
    }

    /// <summary>Interrupts an in-progress session with the cancellation reason.</summary>
    public WeaveSessionSnapshot Cancel()
    {
        if (_state == WeaveSessionState.InProgress)
            Interrupt(WeaveInterruptionReason.Cancelled);
        return Snapshot;
    }

    /// <summary>Gets an immutable view of current phase, progress, strain, threads and emitted audio cues.</summary>
    public WeaveSessionSnapshot Snapshot
    {
        get
        {
            var currentPhaseId = _phaseIndex < _recipe.Phases.Count
                ? _recipe.Phases[_phaseIndex].PhaseId
                : null;
            var sphereProgress = _state == WeaveSessionState.Completed
                ? 1d
                : Math.Clamp((_completedPhaseCount + _phaseProgress) / _recipe.Phases.Count, 0d, 1d);
            var rhythmPower = _overallRhythmPowerSamples == 0
                ? 0d
                : _overallRhythmPowerSum / _overallRhythmPowerSamples;

            return new WeaveSessionSnapshot(
                CastId,
                _recipe.RecipeId,
                _state,
                _interruptionReason,
                _phaseIndex,
                _completedPhaseCount,
                currentPhaseId,
                _phaseProgress,
                sphereProgress,
                _strain,
                _strain >= _recipe.StrainPolicy.WarningThreshold,
                rhythmPower,
                _lastTimestampNanoseconds,
                Array.AsReadOnly(_threads.ToArray()),
                Array.AsReadOnly(_audioCues.ToArray()),
                RuneLayout);
        }
    }

    private bool ConnectionsMatch(WeavePhase phase, WeaveObservation observation) =>
        Matches(phase.LeftAspect, observation.LeftContact) &&
        Matches(phase.RightAspect, observation.RightContact);

    private static bool Matches(ElementalAspect? requiredAspect, WeaveContactObservation? contact)
    {
        if (!requiredAspect.HasValue)
            return true;
        return contact.HasValue &&
               contact.Value.Aspect == requiredAspect.Value &&
               contact.Value.AffordanceAccepted &&
               contact.Value.IsHeld;
    }

    private bool ApplyActiveStrain(long deltaNanoseconds)
    {
        var elapsedSeconds = deltaNanoseconds / 1_000_000_000d;
        _strain = Math.Min(1d, _strain + elapsedSeconds * _recipe.StrainPolicy.StrainPerSecond);
        if (_strain < _recipe.StrainPolicy.BurnoutThreshold)
            return true;

        _state = WeaveSessionState.BurnedOut;
        _interruptionReason = WeaveInterruptionReason.Burnout;
        return false;
    }

    private void RecoverStrain(long deltaNanoseconds)
    {
        var elapsedSeconds = deltaNanoseconds / 1_000_000_000d;
        _strain = Math.Max(0d, _strain - elapsedSeconds * _recipe.StrainPolicy.RecoveryPerSecond);
    }

    private void ProcessAlternatingPresses(WeavePhase phase, WeaveObservation observation)
    {
        var leftPressed = observation.LeftContact?.SecondaryButtonPressed == true;
        var rightPressed = observation.RightContact?.SecondaryButtonPressed == true;

        if (leftPressed && rightPressed)
        {
            ResetRhythm();
            return;
        }
        if (!leftPressed && !rightPressed)
        {
            if (_lastPressHand.HasValue &&
                observation.TimestampNanoseconds - _lastPressTimestampNanoseconds > phase.MaximumPressIntervalNanoseconds)
                ResetRhythm();
            return;
        }

        var hand = leftPressed ? WeaveHand.Left : WeaveHand.Right;
        if (!_lastPressHand.HasValue)
        {
            BeginRhythm(hand, observation.TimestampNanoseconds);
            return;
        }
        if (hand == _lastPressHand.Value)
        {
            ResetRhythm();
            BeginRhythm(hand, observation.TimestampNanoseconds);
            return;
        }

        var interval = observation.TimestampNanoseconds - _lastPressTimestampNanoseconds;
        if (interval < phase.MinimumPressIntervalNanoseconds || interval > phase.MaximumPressIntervalNanoseconds)
        {
            ResetRhythm();
            BeginRhythm(hand, observation.TimestampNanoseconds);
            return;
        }

        _alternatingPressCount++;
        var power = phase.MaximumPressIntervalNanoseconds == phase.MinimumPressIntervalNanoseconds
            ? 1d
            : 1d - (double)(interval - phase.MinimumPressIntervalNanoseconds) /
                  (phase.MaximumPressIntervalNanoseconds - phase.MinimumPressIntervalNanoseconds);
        power = Math.Clamp(power, 0d, 1d);
        _phaseRhythmPowerSum += power;
        _phaseRhythmPowerSamples++;
        _overallRhythmPowerSum += power;
        _overallRhythmPowerSamples++;
        _lastPressHand = hand;
        _lastPressTimestampNanoseconds = observation.TimestampNanoseconds;
    }

    private void BeginRhythm(WeaveHand hand, long timestampNanoseconds)
    {
        _alternatingPressCount = 1;
        _lastPressHand = hand;
        _lastPressTimestampNanoseconds = timestampNanoseconds;
    }

    private void ResetRhythm()
    {
        _alternatingPressCount = 0;
        _lastPressHand = null;
        _lastPressTimestampNanoseconds = 0;
        _phaseRhythmPowerSum = 0d;
        _phaseRhythmPowerSamples = 0;
    }

    private void ResetPhaseProgress()
    {
        _holdElapsedNanoseconds = 0;
        _phaseProgress = 0d;
        ResetRhythm();
    }

    private void UpdatePhaseThreads(WeavePhase phase, double progress)
    {
        RemovePhaseThreads(phase.PhaseId);
        if (progress <= 0d)
            return;

        if (phase.LeftAspect.HasValue)
            _threads.Add(new WeaveThreadContribution(phase.PhaseId, WeaveHand.Left, phase.LeftAspect.Value, progress, progress, progress));
        if (phase.RightAspect.HasValue)
            _threads.Add(new WeaveThreadContribution(phase.PhaseId, WeaveHand.Right, phase.RightAspect.Value, progress, progress, progress));
    }

    private void RemovePhaseThreads(string phaseId) =>
        _threads.RemoveAll(thread => StringComparer.Ordinal.Equals(thread.PhaseId, phaseId));

    private void CompletePhase(WeavePhase phase, double audioIntensity)
    {
        UpdatePhaseThreads(phase, 1d);
        foreach (var aspect in phase.RequiredAspects)
        {
            _audioCues.Add(ElementalWeavingCatalog.CreateCastingCue(
                aspect,
                _recipe.RecipeId,
                Math.Clamp(audioIntensity, 0d, 1d),
                _nextAudioSequence++));
        }

        _completedPhaseCount++;
        _phaseIndex++;
        _holdElapsedNanoseconds = 0;
        _phaseProgress = 0d;
        _connectionsMatchedAtPreviousObservation = false;
        ResetRhythm();
        if (_phaseIndex >= _recipe.Phases.Count)
            _state = WeaveSessionState.Completed;
    }

    private void Interrupt(WeaveInterruptionReason reason)
    {
        _state = WeaveSessionState.Interrupted;
        _interruptionReason = reason;
    }

    private void EnsureInProgress()
    {
        if (_state != WeaveSessionState.InProgress)
            throw new InvalidOperationException("A terminal weave session cannot accept more observations.");
    }
}
