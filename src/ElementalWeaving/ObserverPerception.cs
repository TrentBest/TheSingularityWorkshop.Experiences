namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Identifies the magic observer kind values used by the Academy domain.</summary>
public enum MagicObserverKind
{
    /// <summary>Represents the caster value in the Academy contract.</summary>
    Caster = 0,
    /// <summary>Represents the magic user value in the Academy contract.</summary>
    MagicUser = 1,
    /// <summary>Represents the non magic user value in the Academy contract.</summary>
    NonMagicUser = 2
}
/// <summary>Observer identity and alignment for the world's in-progress magic perception rules.</summary>
public sealed class MagicObserverProfile
{
    private MagicObserverProfile(MagicObserverKind kind, ElementalAspect? alignmentAspect) { Kind = kind; AlignmentAspect = alignmentAspect; }
    /// <summary>Provides the kind value for the Academy domain.</summary>
    public MagicObserverKind Kind { get; }
    /// <summary>Provides the alignment aspect value for the Academy domain.</summary>
    public ElementalAspect? AlignmentAspect { get; }
    /// <summary>Executes caster for the declared Academy contract.</summary>
    public static MagicObserverProfile Caster(ElementalAspect alignmentAspect) => new(MagicObserverKind.Caster, ValidateAlignment(alignmentAspect));
    /// <summary>Executes magic user for the declared Academy contract.</summary>
    public static MagicObserverProfile MagicUser(ElementalAspect alignmentAspect) => new(MagicObserverKind.MagicUser, ValidateAlignment(alignmentAspect));
    /// <summary>Executes non magic user for the declared Academy contract.</summary>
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
    /// <summary>Executes can see in progress aspect for the declared Academy contract.</summary>
    public static bool CanSeeInProgressAspect(MagicObserverProfile observer, ElementalAspect aspect)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!Enum.IsDefined(aspect)) throw new ArgumentOutOfRangeException(nameof(aspect));
        if (observer.Kind == MagicObserverKind.NonMagicUser) return false;
        if (observer.Kind == MagicObserverKind.Caster) return true;
        return !(observer.AlignmentAspect == ElementalAspect.Spirit && aspect == ElementalAspect.Soul) &&
               !(observer.AlignmentAspect == ElementalAspect.Soul && aspect == ElementalAspect.Spirit);
    }
    /// <summary>Executes can see hand positions for the declared Academy contract.</summary>
    public static bool CanSeeHandPositions(MagicObserverProfile observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return observer.Kind != MagicObserverKind.NonMagicUser;
    }
    /// <summary>Executes can see post elbow contribution for the declared Academy contract.</summary>
    public static bool CanSeePostElbowContribution(MagicObserverProfile observer, WeaveThreadContribution contribution)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return CanSeeInProgressAspect(observer, contribution.Aspect);
    }
    /// <summary>Executes can see in progress sphere for the declared Academy contract.</summary>
    public static bool CanSeeInProgressSphere(MagicObserverProfile observer, IEnumerable<WeaveThreadContribution> contributions)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentNullException.ThrowIfNull(contributions);
        if (observer.Kind == MagicObserverKind.Caster) return true;
        if (observer.Kind == MagicObserverKind.NonMagicUser) return false;
        return contributions.Any(contribution => CanSeePostElbowContribution(observer, contribution));
    }
    /// <summary>Executes can hear casting audio for the declared Academy contract.</summary>
    public static bool CanHearCastingAudio(MagicObserverProfile observer, CastingAudioCue cue)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentNullException.ThrowIfNull(cue);
        return cue.AudibleToAllObservers;
    }
    /// <summary>Executes can see completed manifestation for the declared Academy contract.</summary>
    public static bool CanSeeCompletedManifestation(MagicObserverProfile observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return true;
    }
}
