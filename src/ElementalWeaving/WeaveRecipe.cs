namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

public enum WeavePhaseMode
{
    SustainedHold = 0,
    AlternatingPresses = 1
}

/// <summary>One ordered recipe phase. Null hand aspects mean that hand is not required for this phase.</summary>
public sealed class WeavePhase
{
    private WeavePhase(
        string phaseId,
        ElementalAspect? leftAspect,
        ElementalAspect? rightAspect,
        WeavePhaseMode mode,
        long requiredHoldNanoseconds,
        int requiredAlternatingPresses,
        long minimumPressIntervalNanoseconds,
        long maximumPressIntervalNanoseconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phaseId);
        if (leftAspect is null && rightAspect is null)
            throw new ArgumentException("A phase must require at least one hand connection.");
        if (leftAspect.HasValue && rightAspect.HasValue && leftAspect.Value == rightAspect.Value)
            throw new ArgumentException("Two-hand weaving phases must connect distinct aspects.");
        if (leftAspect.HasValue && !Enum.IsDefined(leftAspect.Value))
            throw new ArgumentOutOfRangeException(nameof(leftAspect));
        if (rightAspect.HasValue && !Enum.IsDefined(rightAspect.Value))
            throw new ArgumentOutOfRangeException(nameof(rightAspect));

        PhaseId = phaseId.Trim();
        LeftAspect = leftAspect;
        RightAspect = rightAspect;
        Mode = mode;
        RequiredHoldNanoseconds = requiredHoldNanoseconds;
        RequiredAlternatingPresses = requiredAlternatingPresses;
        MinimumPressIntervalNanoseconds = minimumPressIntervalNanoseconds;
        MaximumPressIntervalNanoseconds = maximumPressIntervalNanoseconds;
        RequiredAspects = Array.AsReadOnly(
            new[] { leftAspect, rightAspect }.Where(value => value.HasValue).Select(value => value!.Value).ToArray());
    }

    public string PhaseId { get; }
    public ElementalAspect? LeftAspect { get; }
    public ElementalAspect? RightAspect { get; }
    public WeavePhaseMode Mode { get; }
    public long RequiredHoldNanoseconds { get; }
    public int RequiredAlternatingPresses { get; }
    public long MinimumPressIntervalNanoseconds { get; }
    public long MaximumPressIntervalNanoseconds { get; }
    public IReadOnlyList<ElementalAspect> RequiredAspects { get; }

    public static WeavePhase SustainedHold(
        string phaseId,
        ElementalAspect? leftAspect,
        ElementalAspect? rightAspect,
        long requiredHoldNanoseconds)
    {
        if (requiredHoldNanoseconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(requiredHoldNanoseconds));
        return new WeavePhase(phaseId, leftAspect, rightAspect, WeavePhaseMode.SustainedHold,
            requiredHoldNanoseconds, 0, 0, 0);
    }

    public static WeavePhase AlternatingPresses(
        string phaseId,
        ElementalAspect leftAspect,
        ElementalAspect rightAspect,
        int requiredPresses,
        long minimumPressIntervalNanoseconds,
        long maximumPressIntervalNanoseconds)
    {
        if (requiredPresses < 2)
            throw new ArgumentOutOfRangeException(nameof(requiredPresses), "Alternation requires at least two press edges.");
        if (minimumPressIntervalNanoseconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(minimumPressIntervalNanoseconds));
        if (maximumPressIntervalNanoseconds < minimumPressIntervalNanoseconds)
            throw new ArgumentOutOfRangeException(nameof(maximumPressIntervalNanoseconds));
        return new WeavePhase(phaseId, leftAspect, rightAspect, WeavePhaseMode.AlternatingPresses,
            0, requiredPresses, minimumPressIntervalNanoseconds, maximumPressIntervalNanoseconds);
    }
}

/// <summary>Recipe-supplied normalized strain behavior. No global or SURPS thresholds are invented here.</summary>
public sealed record StrainPolicy
{
    public StrainPolicy(double warningThreshold, double burnoutThreshold, double strainPerSecond, double recoveryPerSecond)
    {
        if (!double.IsFinite(warningThreshold) || warningThreshold is <= 0d or > 1d)
            throw new ArgumentOutOfRangeException(nameof(warningThreshold));
        if (!double.IsFinite(burnoutThreshold) || burnoutThreshold <= warningThreshold || burnoutThreshold > 1d)
            throw new ArgumentOutOfRangeException(nameof(burnoutThreshold));
        if (!double.IsFinite(strainPerSecond) || strainPerSecond <= 0d)
            throw new ArgumentOutOfRangeException(nameof(strainPerSecond));
        if (!double.IsFinite(recoveryPerSecond) || recoveryPerSecond < 0d)
            throw new ArgumentOutOfRangeException(nameof(recoveryPerSecond));

        WarningThreshold = warningThreshold;
        BurnoutThreshold = burnoutThreshold;
        StrainPerSecond = strainPerSecond;
        RecoveryPerSecond = recoveryPerSecond;
    }

    public double WarningThreshold { get; }
    public double BurnoutThreshold { get; }
    public double StrainPerSecond { get; }
    public double RecoveryPerSecond { get; }
}

/// <summary>
/// Versioned, host-neutral spell recipe. It declares ordered hand/aspect phases and explicit
/// strain policy; it does not duplicate Gestures geometry or evaluate SURPS consequences.
/// </summary>
public sealed class WeaveRecipe
{
    public WeaveRecipe(
        string recipeId,
        int schemaVersion,
        string coordinateFrameId,
        ElementalAspect alignmentAspect,
        ulong runePermutationSeed,
        IEnumerable<WeavePhase> phases,
        long maximumObservationGapNanoseconds,
        StrainPolicy strainPolicy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recipeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        ArgumentNullException.ThrowIfNull(phases);
        ArgumentNullException.ThrowIfNull(strainPolicy);
        if (schemaVersion <= 0)
            throw new ArgumentOutOfRangeException(nameof(schemaVersion));
        if (alignmentAspect is not (ElementalAspect.Spirit or ElementalAspect.Soul))
            throw new ArgumentOutOfRangeException(nameof(alignmentAspect));
        if (maximumObservationGapNanoseconds <= 0)
            throw new ArgumentOutOfRangeException(nameof(maximumObservationGapNanoseconds));

        var phaseArray = phases.ToArray();
        if (phaseArray.Length == 0)
            throw new ArgumentException("A weave recipe must contain at least one phase.", nameof(phases));
        if (phaseArray.Select(phase => phase.PhaseId).Distinct(StringComparer.Ordinal).Count() != phaseArray.Length)
            throw new ArgumentException("Phase IDs must be unique within a recipe.", nameof(phases));

        var activeAspects = new HashSet<ElementalAspect>
        {
            ElementalAspect.Earth,
            ElementalAspect.Water,
            ElementalAspect.Air,
            ElementalAspect.Fire,
            alignmentAspect
        };
        if (phaseArray.SelectMany(phase => phase.RequiredAspects).Any(aspect => !activeAspects.Contains(aspect)))
            throw new ArgumentException("A phase may only use the four common aspects and this recipe's selected alignment aspect.", nameof(phases));

        RecipeId = recipeId.Trim();
        SchemaVersion = schemaVersion;
        CoordinateFrameId = coordinateFrameId.Trim();
        AlignmentAspect = alignmentAspect;
        RunePermutationSeed = runePermutationSeed;
        Phases = Array.AsReadOnly(phaseArray);
        MaximumObservationGapNanoseconds = maximumObservationGapNanoseconds;
        StrainPolicy = strainPolicy;
    }

    public string RecipeId { get; }
    public int SchemaVersion { get; }
    public string CoordinateFrameId { get; }
    public ElementalAspect AlignmentAspect { get; }
    public ulong RunePermutationSeed { get; }
    public IReadOnlyList<WeavePhase> Phases { get; }
    public long MaximumObservationGapNanoseconds { get; }
    public StrainPolicy StrainPolicy { get; }
}
