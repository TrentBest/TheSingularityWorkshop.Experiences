using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class ExperienceDestinationAssessmentResolverTests
{
    private static ArtifactIdentity Artifact(string id, char hash = 'a') =>
        new(id, "1.0.0", new string(hash, 64));

    private static (ExperienceManifest Manifest, ExperienceDestinationDescriptor Destination) Fixture()
    {
        var manifest = new ExperienceManifest
        {
            ExperienceId = 77, ExperienceKey = "assessment.fixture", Version = "1.0.0",
            Title = "Assessment fixture", Artifacts = [Artifact("assessment.fixture")]
        };
        return (manifest, ExperienceDestinationDescriptor.FromManifest(
            manifest, "Readiness resolver test fixture", "Test-only"));
    }

    [Fact]
    public void ExactDomainEvidencePassesFirstFourGatesButNeverClaimsRuntimeEntry()
    {
        var (manifest, destination) = Fixture();
        var artifact = manifest.Artifacts.Single();
        var result = ExperienceDestinationAssessmentResolver.Assess(manifest, destination,
            [], [new(artifact, [])], [], [artifact]);

        Assert.Equal(ExperienceEvidenceState.Passed, result.Readiness.Authored);
        Assert.Equal(ExperienceEvidenceState.Passed, result.Readiness.ArtifactsResolvable);
        Assert.Equal(ExperienceEvidenceState.Passed, result.Readiness.HostCompatible);
        Assert.Equal(ExperienceEvidenceState.Passed, result.Readiness.ArtifactsVerified);
        Assert.Equal(ExperienceEvidenceState.Unknown, result.Readiness.Enterable);
        Assert.False(result.Readiness.CanEnter);
    }

    [Fact]
    public void MissingOrExtraVerifiedArtifactsFailTheVerificationGate()
    {
        var (manifest, destination) = Fixture();
        var artifact = manifest.Artifacts.Single();
        var catalog = new[] { new ArtifactDescriptor(artifact, []) };

        var missing = ExperienceDestinationAssessmentResolver.Assess(manifest, destination,
            [], catalog, [], []);
        var extra = ExperienceDestinationAssessmentResolver.Assess(manifest, destination,
            [], catalog, [], [artifact, Artifact("unexpected", 'b')]);

        Assert.Equal(ExperienceEvidenceState.Failed, missing.Readiness.ArtifactsVerified);
        Assert.Equal(ExperienceEvidenceState.Failed, extra.Readiness.ArtifactsVerified);
    }
}
