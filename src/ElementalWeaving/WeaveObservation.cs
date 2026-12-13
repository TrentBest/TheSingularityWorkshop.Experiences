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

/// <summary>Provides the weave session snapshot value for the Academy domain.</summary>
public sealed record WeaveSessionSnapshot(
    /// <summary>Provides the cast id value for the Academy domain.</summary>
    string CastId,
    /// <summary>Provides the recipe id value for the Academy domain.</summary>
    string RecipeId,
    /// <summary>Provides the state value for the Academy domain.</summary>
    WeaveSessionState State,
    /// <summary>Provides the interruption reason value for the Academy domain.</summary>
    WeaveInterruptionReason InterruptionReason,
    /// <summary>Provides the current phase index value for the Academy domain.</summary>
    int CurrentPhaseIndex,
    /// <summary>Provides the completed phase count value for the Academy domain.</summary>
    int CompletedPhaseCount,
    /// <summary>Provides the current phase id value for the Academy domain.</summary>
    string? CurrentPhaseId,
    /// <summary>Provides the phase progress value for the Academy domain.</summary>
    double PhaseProgress,
    /// <summary>Provides the sphere progress value for the Academy domain.</summary>
    double SphereProgress,
    /// <summary>Provides the strain value for the Academy domain.</summary>
    double Strain,
    /// <summary>Provides the strain warning value for the Academy domain.</summary>
    bool StrainWarning,
    /// <summary>Provides the rhythm power contribution value for the Academy domain.</summary>
    double RhythmPowerContribution,
    /// <summary>Provides the last timestamp nanoseconds value for the Academy domain.</summary>
    long LastTimestampNanoseconds,
    /// <summary>Provides the threads value for the Academy domain.</summary>
    IReadOnlyList<WeaveThreadContribution> Threads,
    /// <summary>Provides the audio cues value for the Academy domain.</summary>
    IReadOnlyList<CastingAudioCue> AudioCues,
    /// <summary>Provides the rune layout value for the Academy domain.</summary>
    RuneLayout RuneLayout);
