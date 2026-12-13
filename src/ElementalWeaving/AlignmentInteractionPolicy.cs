namespace TheSingularityWorkshop.Experiences.ElementalWeaving;
public enum AlignmentInteractionKind { None = 0, Required = 1, Reinforcing = 2, Reductive = 3 }
/// <summary>Opaque SURPS rule reference. No local thresholds, deltas, costs or consequences are inferred.</summary>
public sealed record SurpsRuleReference
{
    public SurpsRuleReference(string ruleId, string ruleVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ruleId); ArgumentException.ThrowIfNullOrWhiteSpace(ruleVersion);
        RuleId = ruleId.Trim(); RuleVersion = ruleVersion.Trim();
    }
    public string Authority => "SURPS";
    public string RuleId { get; }
    public string RuleVersion { get; }
}
public sealed record AlignmentInteractionPolicy
{
    public AlignmentInteractionPolicy(AlignmentInteractionKind kind, SurpsRuleReference? ruleReference = null)
    {
        if (!Enum.IsDefined(kind)) throw new ArgumentOutOfRangeException(nameof(kind));
        if (kind == AlignmentInteractionKind.None && ruleReference is not null)
            throw new ArgumentException("A neutral policy cannot carry an alignment rule reference.", nameof(ruleReference));
        if (kind != AlignmentInteractionKind.None && ruleReference is null)
            throw new ArgumentException("An alignment interaction requires a canonical SURPS rule reference.", nameof(ruleReference));
        Kind = kind; RuleReference = ruleReference;
    }
    public AlignmentInteractionKind Kind { get; }
    public SurpsRuleReference? RuleReference { get; }
}
