using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class ExperienceRelationshipResolverTests
{
    private static ExperienceRevisionReference Revision(ulong id, string key, string version = "1.0.0") =>
        new(id, key, version, [new ArtifactIdentity($"{key}.experience", "1.0.0", new string('a', 64))]);

    private static ExperienceDestinationDescriptor Destination(
        ExperienceRevisionReference revision,
        params ExperienceRelationshipKind[] supported) =>
        new(
            ExperienceDestinationDescriptor.CurrentContractVersion,
            revision,
            revision.ExperienceKey,
            "A test destination.",
            "Contract test fixture",
            [],
            supported,
            []);

    private static ExperienceRelationship Relationship(
        ExperienceRevisionReference source,
        ExperienceRevisionReference target,
        ExperienceRelationshipKind kind = ExperienceRelationshipKind.Embedding,
        string contractId = "workshop.experience.embedding",
        string? handoff = null) =>
        new(source, target, kind, contractId, new(new(1, 0, 0), new(2, 0, 0)), handoff);

    [Fact]
    public void ResolvesOnlyAnExactDeclaredRelationshipAndSupportedDestinationKind()
    {
        var source = Revision(1, "observatory");
        var target = Revision(2, "sudoku");
        var declaration = Relationship(source, target);

        var result = ExperienceRelationshipResolver.Resolve(
            source,
            Destination(target, ExperienceRelationshipKind.Embedding),
            ExperienceRelationshipKind.Embedding,
            new(1, 2, 0),
            [declaration]);

        Assert.True(result.Success);
        Assert.Same(declaration, result.Relationship);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void RejectsMissingUnsupportedAndSelfRelationships()
    {
        var source = Revision(1, "observatory");
        var target = Revision(2, "sudoku");

        var missing = ExperienceRelationshipResolver.Resolve(
            source, Destination(target, ExperienceRelationshipKind.Embedding),
            ExperienceRelationshipKind.Embedding, new(1, 0, 0), []);

        var unsupported = ExperienceRelationshipResolver.Resolve(
            source, Destination(target, ExperienceRelationshipKind.Connection),
            ExperienceRelationshipKind.Embedding, new(1, 0, 0), []);

        var self = ExperienceRelationshipResolver.Resolve(
            source, Destination(source, ExperienceRelationshipKind.Embedding),
            ExperienceRelationshipKind.Embedding, new(1, 0, 0), []);

        Assert.Equal("relationship.not-declared", Assert.Single(missing.Issues).Code);
        Assert.Equal("relationship.destination-unsupported", Assert.Single(unsupported.Issues).Code);
        Assert.Equal("relationship.self-edge", Assert.Single(self.Issues).Code);
    }

    [Fact]
    public void RejectsAmbiguousMatchingDeclarationsInsteadOfChoosingArbitrarily()
    {
        var source = Revision(1, "observatory");
        var target = Revision(2, "sudoku");
        var first = Relationship(source, target, contractId: "contract.a");
        var second = Relationship(source, target, contractId: "contract.b");

        var result = ExperienceRelationshipResolver.Resolve(
            source, Destination(target, ExperienceRelationshipKind.Embedding),
            ExperienceRelationshipKind.Embedding, new(1, 1, 0), [second, first]);

        Assert.False(result.Success);
        Assert.Null(result.Relationship);
        Assert.Equal("relationship.ambiguous", Assert.Single(result.Issues).Code);
    }

    [Fact]
    public void InvalidUnrelatedRelationshipDeclarationFailsTheCatalogClosed()
    {
        var source = Revision(1, "observatory");
        var target = Revision(2, "sudoku");
        var invalid = Relationship(source, target) with { StateHandoffContractId = "illegal-for-embedding" };

        var result = ExperienceRelationshipResolver.Resolve(
            source, Destination(target, ExperienceRelationshipKind.Embedding),
            ExperienceRelationshipKind.Embedding, new(1, 0, 0), [invalid]);

        Assert.False(result.Success);
        Assert.Contains(result.Issues, issue => issue.Code == "relationship.invalid-declaration");
    }

    [Fact]
    public void HostCompatibilitySelectsHighestCompatibleVersionDeterministically()
    {
        var requirement = new SemanticInteractionRequirement(
            "workshop.input.pointer",
            new(new(1, 0, 0), new(3, 0, 0)));
        var capabilities = new[]
        {
            new ProvidedSemanticCapability("workshop.input.pointer", new(1, 4, 0)),
            new ProvidedSemanticCapability("workshop.input.pointer", new(2, 1, 0)),
            new ProvidedSemanticCapability("workshop.input.pointer", new(1, 4, 0))
        };

        var result = ExperienceHostCompatibilityResolver.Resolve([requirement], capabilities);

        Assert.True(result.Compatible);
        Assert.Equal(new(2, 1, 0), Assert.Single(result.Selections).ContractVersion);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void HostCompatibilityFailsRequiredMissingButAllowsOptionalMissing()
    {
        var required = new SemanticInteractionRequirement(
            "workshop.physics.rigid-body", new(new(1, 0, 0)));
        var optional = required with { Required = false };

        var rejected = ExperienceHostCompatibilityResolver.Resolve([required], []);
        var accepted = ExperienceHostCompatibilityResolver.Resolve([optional], []);

        Assert.False(rejected.Compatible);
        Assert.Equal("host.capability.missing", Assert.Single(rejected.Issues).Code);
        Assert.True(accepted.Compatible);
        Assert.Empty(accepted.Selections);
    }

    [Fact]
    public void HostCompatibilityRejectsInvalidCapabilityDeclarationsAndDuplicateRequirements()
    {
        var requirement = new SemanticInteractionRequirement(
            "workshop.input.pointer", new(new(1, 0, 0)));
        var invalidHost = ExperienceHostCompatibilityResolver.Resolve(
            [requirement],
            [new ProvidedSemanticCapability("workshop.input.pointer", new(-1, 0, 0))]);
        var duplicates = ExperienceHostCompatibilityResolver.Resolve(
            [requirement, requirement],
            [new ProvidedSemanticCapability("workshop.input.pointer", new(1, 0, 0))]);

        Assert.Contains(invalidHost.Issues, issue => issue.Code == "host.capability.invalid");
        Assert.Contains(duplicates.Issues, issue => issue.Code == "host.requirement.duplicate");
    }
}
