using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class ExperienceRelationshipResolverTests
{
    private static ArtifactIdentity Artifact(string id, char hash = 'a') =>
        new(id, "1.0.0", new string(hash, 64));

    private static ExperienceManifest Manifest(ulong id, string key, string version = "1.0.0") => new()
    {
        ExperienceId = id, ExperienceKey = key, Version = version, Title = key,
        Artifacts = [Artifact(key)]
    };

    [Fact]
    public void ResolvesOnlyTheExactDeclaredRevisionAndContract()
    {
        var source = ExperienceRevisionReference.FromManifest(Manifest(1, "source"));
        var targetManifest = Manifest(2, "target");
        var target = ExperienceDestinationDescriptor.FromManifest(targetManifest, "Purpose", "Playable",
            [ExperienceRelationshipKind.Embedding]);
        var declaration = new ExperienceRelationship(source, target.Revision,
            ExperienceRelationshipKind.Embedding, "workshop.embed", new(new(1, 0, 0), new(2, 0, 0)));
        var result = ExperienceRelationshipResolver.Resolve(source, target,
            ExperienceRelationshipKind.Embedding, new(1, 0, 0), [declaration]);

        Assert.True(result.Success);
        Assert.Same(declaration, result.Relationship);
    }

    [Fact]
    public void MissingUnsupportedAndAmbiguousRelationshipsFailClosed()
    {
        var source = ExperienceRevisionReference.FromManifest(Manifest(1, "source"));
        var target = ExperienceDestinationDescriptor.FromManifest(Manifest(2, "target"),
            "Purpose", "Playable", [ExperienceRelationshipKind.Embedding]);
        var declaration = new ExperienceRelationship(source, target.Revision,
            ExperienceRelationshipKind.Embedding, "workshop.embed", new(new(1, 0, 0), new(2, 0, 0)));

        Assert.False(ExperienceRelationshipResolver.Resolve(source, target,
            ExperienceRelationshipKind.Connection, new(1, 0, 0), [declaration]).Success);
        Assert.False(ExperienceRelationshipResolver.Resolve(source, target,
            ExperienceRelationshipKind.Embedding, new(2, 0, 0), [declaration]).Success);
        Assert.False(ExperienceRelationshipResolver.Resolve(source, target,
            ExperienceRelationshipKind.Embedding, new(1, 0, 0), [declaration, declaration with { ContractId = "workshop.embed.alt" }]).Success);
    }

    [Fact]
    public void HostCompatibilitySelectsHighestCompatibleVersionAndHonorsOptionality()
    {
        var requirement = new SemanticInteractionRequirement("workshop.input.pointer",
            new(new(1, 0, 0), new(3, 0, 0)));
        var result = ExperienceHostCompatibilityResolver.Resolve([requirement],
        [
            new("workshop.input.pointer", new(1, 0, 0)),
            new("workshop.input.pointer", new(2, 0, 0))
        ]);

        Assert.True(result.Compatible);
        Assert.Equal(new(2, 0, 0), Assert.Single(result.Selections).ContractVersion);

        var optional = ExperienceHostCompatibilityResolver.Resolve(
            [requirement with { Required = false }], []);
        Assert.True(optional.Compatible);
        Assert.Empty(optional.Selections);
    }

    [Fact]
    public void DuplicateOptionalRequirementsAreRejectedEvenWhenNoHostCapabilityIsPresent()
    {
        var requirement = new SemanticInteractionRequirement("workshop.input.gaze",
            new(new(1, 0, 0)), Required: false);
        var result = ExperienceHostCompatibilityResolver.Resolve(
            [requirement, requirement], []);

        Assert.False(result.Compatible);
        Assert.Contains(result.Issues, issue => issue.Code == "host.requirement.duplicate");
    }
}
