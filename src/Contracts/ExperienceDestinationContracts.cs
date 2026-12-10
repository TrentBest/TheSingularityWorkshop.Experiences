namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>
/// The relationship an Experience declares with another independently identified Experience.
/// These values describe domain relationships; they do not grant a host permission to compose or execute.
/// </summary>
public enum ExperienceRelationshipKind
{
    Embedding,
    Connection,
    Continuation
}

/// <summary>
/// Evidence state for one independently evaluated destination-readiness gate.
/// Unknown is not success, and a later gate never implies an earlier one.
/// </summary>
public enum ExperienceEvidenceState
{
    Unknown,
    Passed,
    Failed
}

/// <summary>
/// A portable reference to one exact authored Experience revision.
/// Identity is copied from ExperienceManifest v1; artifact roots remain immutable ontology/version/digest identities.
/// </summary>
public sealed record ExperienceRevisionReference(
    ulong ExperienceId,
    string ExperienceKey,
    string Version,
    IReadOnlyList<ArtifactIdentity> ArtifactRoots)
{
    public static ExperienceRevisionReference FromManifest(ExperienceManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        manifest.Validate();
        return new ExperienceRevisionReference(
            manifest.ExperienceId,
            manifest.ExperienceKey,
            manifest.Version,
            manifest.Artifacts.ToArray());
    }

    public void Validate()
    {
        if (ExperienceId == 0)
            throw new InvalidOperationException("Experience revision ID must be non-zero.");
        if (string.IsNullOrWhiteSpace(ExperienceKey) ||
            !string.Equals(ExperienceKey, ExperienceKey.Trim(), StringComparison.Ordinal) ||
            ExperienceKey.Any(char.IsControl))
            throw new InvalidOperationException("Experience revision key must be non-empty, trimmed, and contain no control characters.");
        if (string.IsNullOrWhiteSpace(Version) ||
            !string.Equals(Version, Version.Trim(), StringComparison.Ordinal) ||
            Version.Any(char.IsControl))
            throw new InvalidOperationException("Experience revision version must be non-empty, trimmed, and contain no control characters.");
        if (ArtifactRoots is null || ArtifactRoots.Count == 0)
            throw new InvalidOperationException("An Experience revision must retain at least one immutable artifact root.");

        var identities = new HashSet<string>(StringComparer.Ordinal);
        foreach (var artifact in ArtifactRoots)
        {
            if (artifact is null || !artifact.IsValid)
                throw new InvalidOperationException("Every Experience revision artifact root must have a valid ontology, version, and SHA-256.");
            if (!identities.Add(artifact.StableKey))
                throw new InvalidOperationException("Experience revision artifact roots cannot contain duplicate immutable identities.");
        }
    }

    public bool IdentifiesSameExperience(ExperienceRevisionReference other) =>
        other is not null &&
        ExperienceId == other.ExperienceId &&
        string.Equals(ExperienceKey, other.ExperienceKey, StringComparison.Ordinal);

    public bool IdentifiesSameRevision(ExperienceRevisionReference other) =>
        other is not null &&
        ArtifactRoots is not null &&
        other.ArtifactRoots is not null &&
        IdentifiesSameExperience(other) &&
        string.Equals(Version, other.Version, StringComparison.Ordinal) &&
        ArtifactRoots.Select(item => item?.StableKey).Order(StringComparer.Ordinal)
            .SequenceEqual(other.ArtifactRoots.Select(item => item?.StableKey).Order(StringComparer.Ordinal), StringComparer.Ordinal);
}

/// <summary>
/// A host-neutral destination projection. It reuses manifest v1 identity and immutable artifact roots
/// without adding destination, relationship, maturity, or host fields to the manifest wire schema.
/// </summary>
public sealed record ExperienceDestinationDescriptor(
    int ContractVersion,
    ExperienceRevisionReference Revision,
    string Title,
    string Purpose,
    string Maturity,
    IReadOnlyList<SemanticInteractionRequirement> Requirements,
    IReadOnlyList<ExperienceRelationshipKind> SupportedRelationships,
    IReadOnlyList<string> EvidenceReferences)
{
    public const int CurrentContractVersion = 1;

    public static ExperienceDestinationDescriptor FromManifest(
        ExperienceManifest manifest,
        string purpose,
        string maturity,
        IReadOnlyList<ExperienceRelationshipKind>? supportedRelationships = null,
        IReadOnlyList<string>? evidenceReferences = null)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        manifest.Validate();
        var descriptor = new ExperienceDestinationDescriptor(
            CurrentContractVersion,
            ExperienceRevisionReference.FromManifest(manifest),
            manifest.Title,
            purpose,
            maturity,
            manifest.Requirements.ToArray(),
            supportedRelationships?.Distinct().Order().ToArray() ?? [],
            evidenceReferences?.ToArray() ?? []);
        descriptor.Validate();
        return descriptor;
    }

    public void Validate()
    {
        if (ContractVersion != CurrentContractVersion)
            throw new InvalidOperationException($"Unsupported Experience destination contract version: {ContractVersion}.");
        if (Revision is null)
            throw new InvalidOperationException("An Experience destination must reference an exact Experience revision.");
        Revision.Validate();
        if (string.IsNullOrWhiteSpace(Title))
            throw new InvalidOperationException("An Experience destination title is required.");
        if (string.IsNullOrWhiteSpace(Purpose))
            throw new InvalidOperationException("An Experience destination purpose is required.");
        if (string.IsNullOrWhiteSpace(Maturity))
            throw new InvalidOperationException("An Experience destination maturity description is required.");
        if (Requirements is null || Requirements.Any(item => item is null))
            throw new InvalidOperationException("An Experience destination requirement list cannot be null or contain null entries.");
        if (SupportedRelationships is null ||
            SupportedRelationships.Any(kind => !Enum.IsDefined(kind)) ||
            SupportedRelationships.Distinct().Count() != SupportedRelationships.Count)
            throw new InvalidOperationException("An Experience destination relationship list cannot be null, contain unknown kinds, or contain duplicates.");
        if (EvidenceReferences is null || EvidenceReferences.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException("An Experience destination evidence-reference list cannot be null or contain blank entries.");
    }

    public void ValidateAgainst(ExperienceManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        manifest.Validate();
        Validate();
        var expected = ExperienceRevisionReference.FromManifest(manifest);
        if (!Revision.IdentifiesSameRevision(expected))
            throw new InvalidOperationException("Destination identity or immutable artifact roots do not match the supplied Experience manifest.");
        if (!string.Equals(Title, manifest.Title, StringComparison.Ordinal))
            throw new InvalidOperationException("Destination title must match the referenced Experience manifest.");
        if (!Requirements.SequenceEqual(manifest.Requirements))
            throw new InvalidOperationException("Destination semantic requirements must match the referenced Experience manifest.");
    }
}

/// <summary>
/// Readiness evidence is supplied by the owning resolver/host pipeline. This value object does not
/// perform repository I/O, capability negotiation, artifact hashing, composition, or activation.
/// </summary>
public sealed record ExperienceDestinationReadiness(
    ExperienceEvidenceState Authored,
    ExperienceEvidenceState ArtifactsResolvable,
    ExperienceEvidenceState HostCompatible,
    ExperienceEvidenceState ArtifactsVerified,
    ExperienceEvidenceState Enterable,
    IReadOnlyList<ContractIssue> Issues)
{
    public bool CanEnter =>
        Authored == ExperienceEvidenceState.Passed &&
        ArtifactsResolvable == ExperienceEvidenceState.Passed &&
        HostCompatible == ExperienceEvidenceState.Passed &&
        ArtifactsVerified == ExperienceEvidenceState.Passed &&
        Enterable == ExperienceEvidenceState.Passed &&
        Issues is not null &&
        Issues.Count == 0;

    public void Validate()
    {
        if (Issues is null || Issues.Any(issue => issue is null))
            throw new InvalidOperationException("Readiness issues cannot be null or contain null entries.");

        var gates = new[] { Authored, ArtifactsResolvable, HostCompatible, ArtifactsVerified, Enterable };
        if (gates.Any(state => !Enum.IsDefined(state)))
            throw new InvalidOperationException("A destination readiness gate has an unknown evidence state.");

        for (var index = 1; index < gates.Length; index++)
        {
            if (gates[index] == ExperienceEvidenceState.Passed &&
                gates[index - 1] != ExperienceEvidenceState.Passed)
                throw new InvalidOperationException("A later readiness gate cannot pass unless every preceding gate has passed.");
        }

        if (CanEnter && Issues.Count != 0)
            throw new InvalidOperationException("An enterable destination cannot contain blocking issues.");
    }
}

/// <summary>
/// An authored edge between two exact Experience revisions. Continuation requires an explicit
/// state-handoff contract; embedding and connection remain distinct relationship kinds.
/// </summary>
public sealed record ExperienceRelationship(
    ExperienceRevisionReference Source,
    ExperienceRevisionReference Target,
    ExperienceRelationshipKind Kind,
    string ContractId,
    ContractVersionRange ContractVersions,
    string? StateHandoffContractId = null)
{
    public void Validate()
    {
        if (Source is null || Target is null)
            throw new InvalidOperationException("An Experience relationship requires source and target revisions.");
        Source.Validate();
        Target.Validate();
        if (!Enum.IsDefined(Kind))
            throw new InvalidOperationException("An Experience relationship kind is not recognized.");
        if (Source.IdentifiesSameRevision(Target))
            throw new InvalidOperationException("An Experience relationship cannot target the exact same revision as its source.");
        if (string.IsNullOrWhiteSpace(ContractId))
            throw new InvalidOperationException("An Experience relationship contract ID is required.");
        if (ContractVersions is null || !ContractVersions.IsValid)
            throw new InvalidOperationException("An Experience relationship contract version range is invalid.");
        if (Kind == ExperienceRelationshipKind.Continuation && string.IsNullOrWhiteSpace(StateHandoffContractId))
            throw new InvalidOperationException("A continuation relationship requires an explicit state-handoff contract ID.");
        if (Kind != ExperienceRelationshipKind.Continuation && StateHandoffContractId is not null)
            throw new InvalidOperationException("Only a continuation relationship may declare a state-handoff contract ID.");
    }
}

/// <summary>
/// A host-facing request to admit a transition to an exact destination revision. It is a request,
/// not an instruction to load code or activate a runtime; the host and FSM_COS retain those responsibilities.
/// </summary>
public sealed record ExperienceTransitionRequest(
    string RequestId,
    ExperienceRevisionReference Destination,
    ExperienceRelationshipKind Relationship,
    ExperienceRevisionReference? Source = null)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(RequestId) ||
            !string.Equals(RequestId, RequestId.Trim(), StringComparison.Ordinal) ||
            RequestId.Any(char.IsControl))
            throw new InvalidOperationException("An Experience transition request requires a non-empty, trimmed request ID.");
        if (Destination is null)
            throw new InvalidOperationException("An Experience transition request requires an exact destination revision.");
        Destination.Validate();
        if (!Enum.IsDefined(Relationship))
            throw new InvalidOperationException("An Experience transition relationship kind is not recognized.");
        Source?.Validate();
        if (Source is not null && Source.IdentifiesSameRevision(Destination))
            throw new InvalidOperationException("A transition cannot target the exact revision that is already the source.");
    }
}

/// <summary>
/// The domain admission decision for a requested transition. Accepted means the request passed
/// domain admission only; it does not mean the host composed, loaded, or entered the destination.
/// </summary>
public sealed record ExperienceTransitionDecision(
    bool Accepted,
    ExperienceRevisionReference Destination,
    string? RejectionCode,
    string? RejectionMessage)
{
    public void Validate()
    {
        if (Destination is null)
            throw new InvalidOperationException("A transition decision must retain its exact destination revision.");
        Destination.Validate();
        if (Accepted && (!string.IsNullOrWhiteSpace(RejectionCode) || !string.IsNullOrWhiteSpace(RejectionMessage)))
            throw new InvalidOperationException("An accepted transition decision cannot contain rejection diagnostics.");
        if (!Accepted && (string.IsNullOrWhiteSpace(RejectionCode) || string.IsNullOrWhiteSpace(RejectionMessage)))
            throw new InvalidOperationException("A rejected transition decision requires an inspectable code and message.");
    }
}
