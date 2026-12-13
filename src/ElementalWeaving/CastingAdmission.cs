namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Provides the casting admission observation value for the Academy domain.</summary>
public readonly record struct CastingAdmissionObservation
{
    /// <summary>Executes casting admission observation for the declared Academy contract.</summary>
    public CastingAdmissionObservation(long timestampNanoseconds, bool leftTriggerHeld, bool rightTriggerHeld)
    {
        if (timestampNanoseconds < 0) throw new ArgumentOutOfRangeException(nameof(timestampNanoseconds));
        TimestampNanoseconds = timestampNanoseconds; LeftTriggerHeld = leftTriggerHeld; RightTriggerHeld = rightTriggerHeld;
    }
    /// <summary>Provides the timestamp nanoseconds value for the Academy domain.</summary>
    public long TimestampNanoseconds { get; }
    /// <summary>Provides the left trigger held value for the Academy domain.</summary>
    public bool LeftTriggerHeld { get; }
    /// <summary>Provides the right trigger held value for the Academy domain.</summary>
    public bool RightTriggerHeld { get; }
}
/// <summary>Identifies the casting admission status values used by the Academy domain.</summary>
public enum CastingAdmissionStatus
{
    /// <summary>Represents the admitted value in the Academy contract.</summary>
    Admitted = 0,
    /// <summary>Represents the both triggers missing value in the Academy contract.</summary>
    BothTriggersMissing = 1,
    /// <summary>Represents the left trigger missing value in the Academy contract.</summary>
    LeftTriggerMissing = 2,
    /// <summary>Represents the right trigger missing value in the Academy contract.</summary>
    RightTriggerMissing = 3
}
/// <summary>Captures the casting admission result returned or consumed by the Academy domain.</summary>
/// <param name="Status">The status value.</param>
/// <param name="TimestampNanoseconds">The timestamp nanoseconds value.</param>
public readonly record struct CastingAdmissionResult(CastingAdmissionStatus Status, long TimestampNanoseconds)
{
    /// <summary>Provides the is admitted value for the Academy domain.</summary>
    public bool IsAdmitted => Status == CastingAdmissionStatus.Admitted;
}
/// <summary>Evaluates a host-normalized simultaneous trigger snapshot; does not acquire input or recognize gestures.</summary>
public static class CastingAdmissionEvaluator
{
    /// <summary>Executes evaluate for the declared Academy contract.</summary>
    public static CastingAdmissionResult Evaluate(CastingAdmissionObservation observation)
    {
        var status = (observation.LeftTriggerHeld, observation.RightTriggerHeld) switch
        {
            (true, true) => CastingAdmissionStatus.Admitted,
            (false, false) => CastingAdmissionStatus.BothTriggersMissing,
            (false, true) => CastingAdmissionStatus.LeftTriggerMissing,
            (true, false) => CastingAdmissionStatus.RightTriggerMissing
        };
        return new CastingAdmissionResult(status, observation.TimestampNanoseconds);
    }
}
