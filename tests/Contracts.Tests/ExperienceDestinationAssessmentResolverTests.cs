using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class ExperienceDestinationAssessmentResolverTests
{
    private static ArtifactIdentity Artifact(string id, char hash) =>
        new(id, "1.0.0", new string(hash, 64));

    private static readonly ArtifactIdentity ExperienceArtifact =
        Artifact("puzzles.sudoku.experience", 'a');

    private static readonly ArtifactIdentity InputProviderArtifact =
        Artifact("workshop.input.pointer", 'b');

    private static ExperienceManifest Manifest() => new()
    {
        ExperienceId = 7101,
        ExperienceKey = "sudoku",
        Version = "1.0.0",
        Title = "Sudoku",
        Artifacts = [ExperienceArtifact],
        Requirements =
        [
            new("workshop.input.pointer", new(new(1, 0, 0), new(2, 0, 0)))
        ]
    };

    private static ExperienceDestinationDescriptor Destination(ExperienceManifest manifest) =>
        ExperienceDestinationDescriptor.FromManifest(
            manifest, "A deterministic number-placement puzzle.", "Playable browser experience");

    private static SemanticCapabilityProvider[] Providers() =>
    [
        new("pointer-provider", InputProviderArtifact,
            [new("workshop.input.pointer", new(1, 2, 0))])
    ];

    private static ArtifactDescriptor[] Catalog() =>
    [
        new(ExperienceArtifact, []),
        new(InputProviderArtifact, [])
    ];

    private static ProvidedSemanticCapability[] HostCapabilities() =>
    [
        new("workshop.input.pointer", new(1, 1, 0))
    ];

    [Fact]
    public void AssessmentPassesDomainEvidenceButNeverClaimsRuntimeEntry()
    {
        var manifest = Manifest();
        var result = ExperienceManifestResolver.Resolve(manifest, Providers(), Catalog());
        var verified = result.OrderedArtifacts.Select(item => item.Identity).ToArray();

        var assessment = ExperienceDestinationAssessmentResolver.Assess(
            manifest, Destination(manifest), Providers(), Catalog(), HostCapabilities(), verified);

        assessment.Readiness.Validate();
        Assert.Equal(ExperienceEvidenceState.Passed, assessment.Readiness.Authored);
        Assert.Equal(ExperienceEvidenceState.Passed, assessment.Readiness.ArtifactsResolvable);
        Assert.Equal(ExperienceEvidenceState.Passed, assessment.Readiness.HostCompatible);
        Assert.Equal(ExperienceEvidenceState.Passed, assessment.Readiness.ArtifactsVerified);
        Assert.Equal(ExperienceEvidenceState.Unknown, assessment.Readiness.Enterable);
        Assert.False(assessment.Readiness.CanEnter);
    }

    [Fact]
    public void AssessmentFailsClosedWhenVerifiedClosureOmitsAResolvedArtifact()
    {
        var manifest = Manifest();

        var assessment = ExperienceDestinationAssessmentResolver.Assess(
            manifest, Destination(manifest), Providers(), Catalog(), HostCapabilities(),
            [ExperienceArtifact]);

        Assert.Equal(ExperienceEvidenceState.Failed, assessment.Readiness.ArtifactsVerified);
        Assert.Contains(assessment.Readiness.Issues, issue => issue.Code == "artifact.verification.closure-mismatch");
        Assert.False(assessment.Readiness.CanEnter);
    }

    [Fact]
    public void AssessmentStopsAtMissingRequiredHostCapability()
    {
        var manifest = Manifest();

        var assessment = ExperienceDestinationAssessmentResolver.Assess(
            manifest, Destination(manifest), Providers(), Catalog(), [],
            [ExperienceArtifact, InputProviderArtifact]);

        Assert.Equal(ExperienceEvidenceState.Passed, assessment.Readiness.ArtifactsResolvable);
        Assert.Equal(ExperienceEvidenceState.Failed, assessment.Readiness.HostCompatible);
        Assert.Equal(ExperienceEvidenceState.Unknown, assessment.Readiness.ArtifactsVerified);
        Assert.Contains(assessment.Readiness.Issues, issue => issue.Code == "host.capability.missing");
    }

    [Fact]
    public void AssessmentRejectsDestinationProjectionThatDoesNotMatchManifest()
    {
        var manifest = Manifest();
        var stale = Destination(manifest) with { Title = "Different title" };

        var assessment = ExperienceDestinationAssessmentResolver.Assess(
            manifest, stale, Providers(), Catalog(), HostCapabilities(), []);

        Assert.Equal(ExperienceEvidenceState.Failed, assessment.Readiness.Authored);
        Assert.Equal(ExperienceEvidenceState.Unknown, assessment.Readiness.ArtifactsResolvable);
        Assert.Contains(assessment.Readiness.Issues, issue => issue.Code == "destination.authored.invalid");
    }

    [Fact]
    public void AssessmentRejectsDuplicateVerifiedArtifactEvidence()
    {
        var manifest = Manifest();

        var assessment = ExperienceDestinationAssessmentResolver.Assess(
            manifest, Destination(manifest), Providers(), Catalog(), HostCapabilities(),
            [ExperienceArtifact, InputProviderArtifact, InputProviderArtifact]);

        Assert.Equal(ExperienceEvidenceState.Failed, assessment.Readiness.ArtifactsVerified);
        Assert.Contains(assessment.Readiness.Issues, issue => issue.Code == "artifact.verification.duplicate");
    }
}
