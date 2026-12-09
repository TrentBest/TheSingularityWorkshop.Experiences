namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>
/// A deterministic assessment of the domain-owned readiness gates.
/// Enterable deliberately remains Unknown: only the host/FSM_COS activation lifecycle can establish it.
/// </summary>
public sealed record ExperienceDestinationAssessment(
    ExperienceDestinationReadiness Readiness,
    ExperienceResolution? ArtifactResolution,
    ExperienceHostCompatibilityResolution? HostCompatibility);

/// <summary>
/// Evaluates authored identity, metadata artifact closure, declared host compatibility, and externally
/// supplied verified-byte closure evidence. This class does not perform repository IO or activation.
/// </summary>
public static class ExperienceDestinationAssessmentResolver
{
    public static ExperienceDestinationAssessment Assess(
        ExperienceManifest manifest,
        ExperienceDestinationDescriptor destination,
        IEnumerable<SemanticCapabilityProvider> providers,
        IEnumerable<ArtifactDescriptor> artifactCatalog,
        IEnumerable<ProvidedSemanticCapability> hostCapabilities,
        IEnumerable<ArtifactIdentity> verifiedArtifactClosure)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(providers);
        ArgumentNullException.ThrowIfNull(artifactCatalog);
        ArgumentNullException.ThrowIfNull(hostCapabilities);
        ArgumentNullException.ThrowIfNull(verifiedArtifactClosure);

        try
        {
            destination.ValidateAgainst(manifest);
        }
        catch (InvalidOperationException exception)
        {
            return Assessment(
                ExperienceEvidenceState.Failed,
                ExperienceEvidenceState.Unknown,
                ExperienceEvidenceState.Unknown,
                ExperienceEvidenceState.Unknown,
                [new("destination.authored.invalid", exception.Message)]);
        }

        var resolution = ExperienceManifestResolver.Resolve(manifest, providers, artifactCatalog);
        if (!resolution.Success)
            return Assessment(
                ExperienceEvidenceState.Passed,
                ExperienceEvidenceState.Failed,
                ExperienceEvidenceState.Unknown,
                ExperienceEvidenceState.Unknown,
                resolution.Issues,
                resolution);

        var compatibility = ExperienceHostCompatibilityResolver.Resolve(
            manifest.Requirements, hostCapabilities);
        if (!compatibility.Compatible)
            return Assessment(
                ExperienceEvidenceState.Passed,
                ExperienceEvidenceState.Passed,
                ExperienceEvidenceState.Failed,
                ExperienceEvidenceState.Unknown,
                compatibility.Issues,
                resolution,
                compatibility);

        var supplied = verifiedArtifactClosure.ToArray();
        var suppliedKeys = new HashSet<string>(StringComparer.Ordinal);
        var verificationIssues = new List<ContractIssue>();
        foreach (var artifact in supplied)
        {
            if (artifact is null || !artifact.IsValid)
            {
                verificationIssues.Add(new("artifact.verification.invalid", "Verified artifact evidence contains an invalid immutable artifact identity."));
                continue;
            }

            if (!suppliedKeys.Add(artifact.StableKey))
                verificationIssues.Add(new("artifact.verification.duplicate", "Verified artifact evidence contains a duplicate immutable artifact identity."));
        }

        var expectedKeys = resolution.OrderedArtifacts
            .Select(item => item.Identity.StableKey)
            .ToHashSet(StringComparer.Ordinal);

        if (!expectedKeys.SetEquals(suppliedKeys))
            verificationIssues.Add(new("artifact.verification.closure-mismatch",
                "Verified artifact evidence does not exactly match the resolved dependency-first artifact closure."));

        return Assessment(
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Passed,
            verificationIssues.Count == 0 ? ExperienceEvidenceState.Passed : ExperienceEvidenceState.Failed,
            verificationIssues,
            resolution,
            compatibility);
    }

    private static ExperienceDestinationAssessment Assessment(
        ExperienceEvidenceState authored,
        ExperienceEvidenceState resolvable,
        ExperienceEvidenceState compatible,
        ExperienceEvidenceState verified,
        IReadOnlyList<ContractIssue> issues,
        ExperienceResolution? resolution = null,
        ExperienceHostCompatibilityResolution? hostCompatibility = null)
    {
        var readiness = new ExperienceDestinationReadiness(
            authored,
            resolvable,
            compatible,
            verified,
            ExperienceEvidenceState.Unknown,
            issues);
        readiness.Validate();
        return new(readiness, resolution, hostCompatibility);
    }
}
