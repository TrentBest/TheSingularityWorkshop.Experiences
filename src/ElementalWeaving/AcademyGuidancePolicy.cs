namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Identifies the academy guidance context values used by the Academy domain.</summary>
public enum AcademyGuidanceContext
{
    /// <summary>Represents the on campus value in the Academy contract.</summary>
    OnCampus = 0,
    /// <summary>Represents the beyond campus value in the Academy contract.</summary>
    BeyondCampus = 1
}
/// <summary>Instructional affordance availability; it never changes spell identity or evaluation.</summary>
public sealed record AcademyGuidanceAvailability(
    AcademyGuidanceContext Context,
    bool GhostedHandPositions,
    bool EmblemConnectionOrder,
    bool ParticipatingHandCues,
    bool SimultaneousConnectionCues,
    bool RhythmAlternationCues,
    bool SustainedHoldCues,
    bool IdealGestureReplay,
    bool AccessibleStrainWarnings);
/// <summary>Campus instruction is an authored world-context rule, not a host-only difficulty toggle.</summary>
public static class AcademyGuidancePolicy
{
    private static readonly AcademyGuidanceAvailability Campus = new(AcademyGuidanceContext.OnCampus, true, true, true, true, true, true, true, true);
    private static readonly AcademyGuidanceAvailability BeyondCampus = new(AcademyGuidanceContext.BeyondCampus, false, false, false, false, false, false, false, false);
    /// <summary>Executes resolve for the declared Academy contract.</summary>
    public static AcademyGuidanceAvailability Resolve(AcademyGuidanceContext context) => context switch
    {
        AcademyGuidanceContext.OnCampus => Campus,
        AcademyGuidanceContext.BeyondCampus => BeyondCampus,
        _ => throw new ArgumentOutOfRangeException(nameof(context))
    };
}
