namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public readonly record struct CastingAdmissionObservation
{
    public CastingAdmissionObservation(long timestampNanoseconds, bool leftTriggerHeld, bool rightTriggerHeld)
    {
        if (timestampNanoseconds < 0) throw new ArgumentOutOfRangeException(nameof(timestampNanoseconds));
        TimestampNanoseconds = timestampNanoseconds; LeftTriggerHeld = leftTriggerHeld; RightTriggerHeld = rightTriggerHeld;
    }
    public long TimestampNanoseconds { get; }
    public bool LeftTriggerHeld { get; }
    public bool RightTriggerHeld { get; }
}
public enum CastingAdmissionStatus { Admitted = 0, BothTriggersMissing = 1, LeftTriggerMissing = 2, RightTriggerMissing = 3 }
public readonly record struct CastingAdmissionResult(CastingAdmissionStatus Status, long TimestampNanoseconds)
{
    public bool IsAdmitted => Status == CastingAdmissionStatus.Admitted;
}
/// <summary>Evaluates a host-normalized simultaneous trigger snapshot; does not acquire input or recognize gestures.</summary>
public static class CastingAdmissionEvaluator
{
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
