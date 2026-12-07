using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class ArtifactIdentityValidationTests
{
    private const string Hash = "ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789";

    [Fact]
    public void AcceptsCanonicalHierarchicalOntologyAndPortableVersion()
    {
        var identity = new ArtifactIdentity("workshop/minesweeper/rules", "1.0.0", Hash);

        Assert.True(identity.IsValid);
        Assert.Equal(Hash.ToLowerInvariant(), identity.StableKey[^64..]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("/workshop/rules")]
    [InlineData("workshop/rules/")]
    [InlineData("workshop//rules")]
    [InlineData("workshop/./rules")]
    [InlineData("workshop/../rules")]
    [InlineData("workshop\\rules")]
    [InlineData("workshop?rules")]
    [InlineData("workshop#rules")]
    [InlineData("workshop%2Frules")]
    [InlineData("workshop rules")]
    public void RejectsNonCanonicalOrAmbiguousOntology(string ontology)
    {
        Assert.False(new ArtifactIdentity(ontology, "1.0.0", Hash).IsValid);
    }

    [Fact]
    public void RejectsNonNormalizedUnicodeOntology()
    {
        var decomposed = "workshop.Cafe\u0301";

        Assert.False(new ArtifactIdentity(decomposed, "1.0.0", Hash).IsValid);
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("1. 0.0")]
    [InlineData("1/0")]
    [InlineData("1\\0")]
    [InlineData("1:0.0")]
    [InlineData("1.0.0?")]
    [InlineData("1.0.0%2F")]
    [InlineData("1.0.0|other")]
    [InlineData("1.0.0*")]
    public void RejectsNonPortableVersionSegments(string version)
    {
        Assert.False(new ArtifactIdentity("workshop/rules", version, Hash).IsValid);
    }

    [Fact]
    public void ExperienceManifestRejectsNonCanonicalArtifactIdentity()
    {
        var manifest = new ExperienceManifest
        {
            ExperienceId = 1,
            ExperienceKey = "validation-test",
            Version = "1.0.0",
            Title = "Validation test",
            Artifacts = [new ArtifactIdentity("workshop/../rules", "1.0.0", Hash)],
            Requirements = []
        };

        Assert.Throws<InvalidOperationException>(manifest.Validate);
    }
}
