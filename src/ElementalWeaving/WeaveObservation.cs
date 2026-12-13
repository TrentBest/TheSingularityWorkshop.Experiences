namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

/// <summary>Provides the weave hand value for the Academy domain.</summary>
public enum WeaveHand
{
    /// <summary>Represents the left value in the Academy contract.</summary>
    Left = 0,
    /// <summary>Represents the right value in the Academy contract.</summary>
    Right = 1
}

/// <summary>A host-normalized contact result. AffordanceAccepted is supplied by the procedure adapter.</summary>
public readonly record struct WeaveContactObservation
{
    /// <summary>Executes weave contact observation for the declared Academy contract.</summary>
    public WeaveContactObservation(ElementalAspect aspect, bool affordanceAccepted, bool isHeld, bool secondaryButtonPressed)
    {
        if (!Enum.IsDefined(aspect))
            throw new ArgumentOutOfRangeException(nameof(aspect));
        Aspect = aspect;
        AffordanceAccepted = affordanceAccepted;
        IsHeld = isHeld;
        SecondaryButtonPressed = secondaryButtonPressed;
    }

    /// <summary>Provides the aspect value for the Academy domain.</summary>
    public ElementalAspect Aspect { get; }
    /// <summary>Provides the affordance accepted value for the Academy domain.</summary>
    public bool AffordanceAccepted { get; }
    /// <summary>Provides the is held value for the Academy domain.</summary>
    public bool IsHeld { get; }
    /// <summary>One normalized press edge, not a raw vendor button state.</summary>
    public bool SecondaryButtonPressed { get; }
}

/// <summary>One deterministic input sample after host tracking and procedure normalization.</summary>
public readonly record struct WeaveObservation
{
    /// <summary>Executes weave observation for the declared Academy contract.</summary>
    public WeaveObservation(
        long timestampNanoseconds,
        string coordinateFrameId,
        bool frameIsValid,
        bool trackingIsValid,
        bool leftTriggerHeld,
        bool rightTriggerHeld,
        WeaveContactObservation? leftContact,
        WeaveContactObservation? rightContact)
    {
        if (timestampNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(timestampNanoseconds));
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);

        TimestampNanoseconds = timestampNanoseconds;
        CoordinateFrameId = coordinateFrameId.Trim();
        FrameIsValid = frameIsValid;
        TrackingIsValid = trackingIsValid;
        LeftTriggerHeld = leftTriggerHeld;
        RightTriggerHeld = rightTriggerHeld;
        LeftContact = leftContact;
        RightContact = rightContact;
    }

    /// <summary>Provides the timestamp nanoseconds value for the Academy domain.</summary>
    public long TimestampNanoseconds { get; }
    /// <summary>Provides the coordinate frame id value for the Academy domain.</summary>
    public string CoordinateFrameId { get; }
    /// <summary>Provides the frame is valid value for the Academy domain.</summary>
    public bool FrameIsValid { get; }
    /// <summary>Provides the tracking is valid value for the Academy domain.</summary>
    public bool TrackingIsValid { get; }
    /// <summary>Provides the left trigger held value for the Academy domain.</summary>
    public bool LeftTriggerHeld { get; }
    /// <summary>Provides the right trigger held value for the Academy domain.</summary>
    public bool RightTriggerHeld { get; }
    /// <summary>Provides the left contact value for the Academy domain.</summary>
    public WeaveContactObservation? LeftContact { get; }
    /// <summary>Provides the right contact value for the Academy domain.</summary>
    public WeaveContactObservation? RightContact { get; }
}

/// <summary>Provides the weave session state value for the Academy domain.</summary>
public enum WeaveSessionState
{
    /// <summary>Represents the in progress value in the Academy contract.</summary>
    InProgress = 0,
    /// <summary>Represents the completed value in the Academy contract.</summary>
    Completed = 1,
    /// <summary>Represents the interrupted value in the Academy contract.</summary>
    Interrupted = 2,
    /// <summary>Represents the burned out value in the Academy contract.</summary>
    BurnedOut = 3
}

/// <summary>Provides the weave interruption reason value for the Academy domain.</summary>
public enum WeaveInterruptionReason
{
    /// <summary>Represents the none value in the Academy contract.</summary>
    None = 0,
    /// <summary>Represents the trigger released value in the Academy contract.</summary>
    TriggerReleased = 1,
    /// <summary>Represents the tracking lost value in the Academy contract.</summary>
    TrackingLost = 2,
    /// <summary>Represents the invalid frame value in the Academy contract.</summary>
    InvalidFrame = 3,
    /// <summary>Represents the stale observation value in the Academy contract.</summary>
    StaleObservation = 4,
    /// <summary>Represents the non monotonic timestamp value in the Academy contract.</summary>
    NonMonotonicTimestamp = 5,
    /// <summary>Represents the cancelled value in the Academy contract.</summary>
    Cancelled = 6,
    /// <summary>Represents the burnout value in the Academy contract.</summary>
    Burnout = 7
}

/// <summary>Normalized renderer-facing contribution; it is a projection of evaluated domain progress.</summary>
public readonly record struct WeaveThreadContribution(
    string PhaseId,
    WeaveHand Hand,
    ElementalAspect Aspect,
    double HandToElbowProgress,
    double ElbowToSphereProgress,
    double Thickness);

/// <summary>Immutable evaluated cast snapshot, including phase progress, normalized strain, thread contributions, audio events and the deterministic rune layout.</summary>
/// <param name="CastId">Stable identifier for this casting session.</param>
/// <param name="RecipeId">Stable identity of the recipe evaluated by this session.</param>
/// <param name="State">Current terminal or in-progress session state.</param>
/// <param name="InterruptionReason">Reason for interruption or burnout, when applicable.</param>
/// <param name="CurrentPhaseIndex">Zero-based index of the active phase, or the phase count after completion.</param>
/// <param name="CompletedPhaseCount">Number of recipe phases completed successfully.</param>
/// <param name="CurrentPhaseId">Stable identity of the active phase, or null after completion.</param>
/// <param name="PhaseProgress">Normalized progress of the active phase in the range [0, 1].</param>
/// <param name="SphereProgress">Normalized overall weave progress in the range [0, 1].</param>
/// <param name="Strain">Current recipe-normalized strain value.</param>
/// <param name="StrainWarning">Whether current strain has reached the recipe warning threshold.</param>
/// <param name="RhythmPowerContribution">Mean normalized contribution from accepted alternating presses.</param>
/// <param name="LastTimestampNanoseconds">Timestamp of the most recently accepted observation, in nanoseconds.</param>
/// <param name="Threads">Immutable evaluated hand-to-elbow and elbow-to-sphere contribution records.</param>
/// <param name="AudioCues">Ordered recipe-authorized audio cues emitted by completed phases.</param>
/// <param name="RuneLayout">Deterministic rune layout generated from the recipe seed.</param>
public sealed record WeaveSessionSnapshot(
    string CastId,
    string RecipeId,
    WeaveSessionState State,
    WeaveInterruptionReason InterruptionReason,
    int CurrentPhaseIndex,
    int CompletedPhaseCount,
    string? CurrentPhaseId,
    double PhaseProgress,
    double SphereProgress,
    double Strain,
    bool StrainWarning,
    double RhythmPowerContribution,
    long LastTimestampNanoseconds,
    IReadOnlyList<WeaveThreadContribution> Threads,
    IReadOnlyList<CastingAudioCue> AudioCues,
    RuneLayout RuneLayout);
