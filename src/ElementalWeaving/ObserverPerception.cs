namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public enum MagicObserverKind { Caster = 0, MagicUser = 1, NonMagicUser = 2 }
/// <summary>Observer identity and alignment for the world's in-progress magic perception rules.</summary>
public sealed class MagicObserverProfile
{
    private MagicObserverProfile(MagicObserverKind kind, ElementalAspect? alignmentAspect) { Kind = kind; AlignmentAspect = alignmentAspect; }
    public MagicObserverKind Kind { get; }
    public ElementalAspect? AlignmentAspect { get; }
    public static MagicObserverProfile Caster(ElementalAspect alignmentAspect) => new(MagicObserverKind.Caster, ValidateAlignment(alignmentAspect));
    public static MagicObserverProfile MagicUser(ElementalAspect alignmentAspect) => new(MagicObserverKind.MagicUser, ValidateAlignment(alignmentAspect));
    public static MagicObserverProfile NonMagicUser() => new(MagicObserverKind.NonMagicUser, null);
    private static ElementalAspect ValidateAlignment(ElementalAspect alignmentAspect)
    {
        if (alignmentAspect is not (ElementalAspect.Spirit or ElementalAspect.Soul))
            throw new ArgumentOutOfRangeException(nameof(alignmentAspect), "A magic-user observer must be Spirit- or Soul-aligned.");
        return alignmentAspect;
    }
}
/// <summary>Encodes world perception, not a renderer toggle. Visual filtering never changes shared-world audibility.</summary>
public static class MagicPerceptionPolicy
{
    public static bool CanSeeInProgressAspect(MagicObserverProfile observer, ElementalAspect aspect)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!Enum.IsDefined(aspect)) throw new ArgumentOutOfRangeException(nameof(aspect));
        if (observer.Kind == MagicObserverKind.NonMagicUser) return false;
        if (observer.Kind == MagicObserverKind.Caster) return true;
        return !(observer.AlignmentAspect == ElementalAspect.Spirit && aspect == ElementalAspect.Soul) &&
               !(observer.AlignmentAspect == ElementalAspect.Soul && aspect == ElementalAspect.Spirit);
    }
    public static bool CanSeeHandPositions(MagicObserverProfile observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return observer.Kind != MagicObserverKind.NonMagicUser;
    }
    public static bool CanSeePostElbowContribution(MagicObserverProfile observer, WeaveThreadContribution contribution)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return CanSeeInProgressAspect(observer, contribution.Aspect);
    }
    public static bool CanSeeInProgressSphere(MagicObserverProfile observer, IEnumerable<WeaveThreadContribution> contributions)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentNullException.ThrowIfNull(contributions);
        if (observer.Kind == MagicObserverKind.Caster) return true;
        if (observer.Kind == MagicObserverKind.NonMagicUser) return false;
        return contributions.Any(contribution => CanSeePostElbowContribution(observer, contribution));
    }
    public static bool CanHearCastingAudio(MagicObserverProfile observer, CastingAudioCue cue)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentNullException.ThrowIfNull(cue);
        return cue.AudibleToAllObservers;
    }
    public static bool CanSeeCompletedManifestation(MagicObserverProfile observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return true;
    }
}
