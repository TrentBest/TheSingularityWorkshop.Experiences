using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class ExperienceDestinationContractsTests
{
    private static ArtifactIdentity Artifact(string id, char hash = 'a') =>
        new(id, "1.0.0", new string(hash, 64));

    private static ExperienceManifest Manifest(
        string version = "0.1.0",
        IReadOnlyList<ArtifactIdentity>? artifacts = null) =>
        new()
        {
            ExperienceId = 4201,
            ExperienceKey = "minesweeper",
            Version = version,
            Title = "Minesweeper",
            Artifacts = artifacts ?? [Artifact("minesweeper.experience")],
            Requirements =
            [
                new("workshop.input.pointer", new(new(1, 0, 0), new(2, 0, 0)))
            ]
        };

    [Fact]
    public void DestinationProjectsManifestIdentityWithoutInventingAnotherIdentity()
    {
        var manifest = Manifest();

        var destination = ExperienceDestinationDescriptor.FromManifest(
            manifest,
            "A deterministic mine-clearing puzzle.",
            "Playable browser preview",
            [ExperienceRelationshipKind.Embedding, ExperienceRelationshipKind.Connection],
            ["https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/experiences/Minesweeper"]);

        destination.ValidateAgainst(manifest);

        Assert.Equal(4201UL, destination.Revision.ExperienceId);
        Assert.Equal("minesweeper", destination.Revision.ExperienceKey);
        Assert.Equal("0.1.0", destination.Revision.Version);
        Assert.Equal(manifest.Artifacts.Single().StableKey, destination.Revision.ArtifactRoots.Single().StableKey);
        Assert.Equal(2, destination.SupportedRelationships.Count);
    }

    [Fact]
    public void DestinationRejectsStaleRevisionOrArtifactRoots()
    {
        var manifest = Manifest();
        var staleVersion = ExperienceDestinationDescriptor.FromManifest(
            Manifest(version: "0.0.9"), "Purpose", "Preview");
        var staleArtifact = ExperienceDestinationDescriptor.FromManifest(
            Manifest(artifacts: [Artifact("minesweeper.experience", 'b')]), "Purpose", "Preview");

        Assert.Throws<InvalidOperationException>(() => staleVersion.ValidateAgainst(manifest));
        Assert.Throws<InvalidOperationException>(() => staleArtifact.ValidateAgainst(manifest));
    }

    [Fact]
    public void ReadinessDoesNotInferLaterGatesAndFailsClosed()
    {
        var authoredOnly = new ExperienceDestinationReadiness(
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Unknown,
            ExperienceEvidenceState.Unknown,
            ExperienceEvidenceState.Unknown,
            ExperienceEvidenceState.Unknown,
            []);

        authoredOnly.Validate();
        Assert.False(authoredOnly.CanEnter);

        var skippedGate = authoredOnly with { ArtifactsVerified = ExperienceEvidenceState.Passed };
        Assert.Throws<InvalidOperationException>(skippedGate.Validate);
    }

    [Fact]
    public void DestinationCanEnterOnlyWhenEveryGatePassesWithoutIssues()
    {
        var ready = new ExperienceDestinationReadiness(
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Passed,
            ExperienceEvidenceState.Passed,
            []);

        ready.Validate();

        Assert.True(ready.CanEnter);
        Assert.False((ready with { Issues = [new("artifact.stale", "The pinned artifact is stale.")] }).CanEnter);
    }

    [Fact]
    public void ContinuationRelationshipRequiresExplicitStateHandoffContract()
    {
        var source = ExperienceRevisionReference.FromManifest(Manifest("1.0.0"));
        var target = ExperienceRevisionReference.FromManifest(Manifest("2.0.0") with
        {
            ExperienceId = 4202,
            ExperienceKey = "minesweeper-sequel"
        });

        var missingHandoff = new ExperienceRelationship(
            source, target, ExperienceRelationshipKind.Continuation,
            "workshop.experience.continuation", new(new(1, 0, 0)));

        Assert.Throws<InvalidOperationException>(missingHandoff.Validate);

        var valid = missingHandoff with { StateHandoffContractId = "workshop.state.minesweeper.v1" };
        valid.Validate();
    }

    [Fact]
    public void TransitionRequestAndDecisionPreserveExactDestinationAndDiagnostics()
    {
        var destination = ExperienceRevisionReference.FromManifest(Manifest());
        var request = new ExperienceTransitionRequest(
            "request-001", destination, ExperienceRelationshipKind.Embedding);

        request.Validate();

        var rejected = new ExperienceTransitionDecision(
            false, destination, "host.capability.missing",
            "The current host does not provide the required pointer capability.");
        rejected.Validate();

        Assert.Equal(destination, rejected.Destination);
        Assert.Throws<InvalidOperationException>(() =>
            (rejected with { RejectionMessage = null }).Validate());
    }

    [Fact]
    public void TransitionRequestRejectsSelfTransitionToTheSameRevision()
    {
        var source = ExperienceRevisionReference.FromManifest(Manifest());
        var request = new ExperienceTransitionRequest(
            "request-002", source, ExperienceRelationshipKind.Connection, source);

        Assert.Throws<InvalidOperationException>(request.Validate);
    }
}
