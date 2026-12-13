namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
/// <summary>Identifies the alignment interaction kind values used by the Academy domain.</summary>
public enum AlignmentInteractionKind
{
    /// <summary>Represents the none value in the Academy contract.</summary>
    None = 0,
    /// <summary>Represents the required value in the Academy contract.</summary>
    Required = 1,
    /// <summary>Represents the reinforcing value in the Academy contract.</summary>
    Reinforcing = 2,
    /// <summary>Represents the reductive value in the Academy contract.</summary>
    Reductive = 3
}
/// <summary>Opaque SURPS rule reference. No local thresholds, deltas, costs or consequences are inferred.</summary>
public sealed record SurpsRuleReference
{
    /// <summary>Executes surps rule reference for the declared Academy contract.</summary>
    public SurpsRuleReference(string ruleId, string ruleVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleId); ArgumentException.ThrowIfNullOrWhiteSpace(ruleVersion);
        RuleId = ruleId.Trim(); RuleVersion = ruleVersion.Trim();
    }
    /// <summary>Provides the authority value for the Academy domain.</summary>
    public string Authority => "SURPS";
    /// <summary>Provides the rule id value for the Academy domain.</summary>
    public string RuleId { get; }
    /// <summary>Provides the rule version value for the Academy domain.</summary>
    public string RuleVersion { get; }
}
/// <summary>Provides the alignment interaction policy value for the Academy domain.</summary>
public sealed record AlignmentInteractionPolicy
{
    /// <summary>Executes alignment interaction policy for the declared Academy contract.</summary>
    public AlignmentInteractionPolicy(AlignmentInteractionKind kind, SurpsRuleReference? ruleReference = null)
    {
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind));
        if (kind == AlignmentInteractionKind.None && ruleReference is not null)
            throw new ArgumentException("A neutral policy cannot carry an alignment rule reference.", nameof(ruleReference));
        if (kind != AlignmentInteractionKind.None && ruleReference is null)
            throw new ArgumentException("An alignment interaction requires a canonical SURPS rule reference.", nameof(ruleReference));
        Kind = kind; RuleReference = ruleReference;
    }
    /// <summary>Provides the kind value for the Academy domain.</summary>
    public AlignmentInteractionKind Kind { get; }
    /// <summary>Provides the rule reference value for the Academy domain.</summary>
    public SurpsRuleReference? RuleReference { get; }
}
