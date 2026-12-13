namespace TheSingularityWorkshop.Experiences.ElementalWeaving;

public enum WeaveHand
{
    Left = 0,
    Right = 1
}

/// <summary>A host-normalized contact result. AffordanceAccepted is supplied by the procedure adapter.</summary>
public readonly record struct WeaveContactObservation
{
    public WeaveContactObservation(ElementalAspect aspect, bool affordanceAccepted, bool isHeld, bool secondaryButtonPressed)
    {
        if (!Enum.IsDefined(aspect))
            throw new ArgumentOutOfRangeException(nameof(aspect));
        Aspect = aspect;
        AffordanceAccepted = affordanceAccepted;
        IsHeld = isHeld;
        SecondaryButtonPressed = secondaryButtonPressed;
    }

    public ElementalAspect Aspect { get; }
    public bool AffordanceAccepted { get; }
    public bool IsHeld { get; }
    /// <summary>One normalized press edge, not a raw vendor button state.</summary>
    public bool SecondaryButtonPressed { get; }
}

/// <summary>One deterministic input sample after host tracking and procedure normalization.</summary>
public readonly record struct WeaveObservation
{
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

    public long TimestampNanoseconds { get; }
    public string CoordinateFrameId { get; }
    public bool FrameIsValid { get; }
    public bool TrackingIsValid { get; }
    public bool LeftTriggerHeld { get; }
    public bool RightTriggerHeld { get; }
    public WeaveContactObservation? LeftContact { get; }
    public WeaveContactObservation? RightContact { get; }
}

public enum WeaveSessionState
{
    InProgress = 0,
    Completed = 1,
    Interrupted = 2,
    BurnedOut = 3
}

public enum WeaveInterruptionReason
{
    None = 0,
    TriggerReleased = 1,
    TrackingLost = 2,
    InvalidFrame = 3,
    StaleObservation = 4,
    NonMonotonicTimestamp = 5,
    Cancelled = 6,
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
