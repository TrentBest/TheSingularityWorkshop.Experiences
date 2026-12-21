using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class StoryBuilderExperienceProjectionResolverTests
{
    private static readonly Guid WorkspaceId = Guid.Parse("aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa");
    private static readonly Guid RootId = Guid.Parse("bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb");
    private static readonly Guid RootRevision = Guid.Parse("cccccccc-cccc-4ccc-8ccc-cccccccccccc");
    private static readonly Guid ChildId = Guid.Parse("dddddddd-dddd-4ddd-8ddd-dddddddddddd");
    private static readonly Guid ChildRevision = Guid.Parse("eeeeeeee-eeee-4eee-8eee-eeeeeeeeeeee");
    private static readonly Guid ContentReferenceId = Guid.Parse("ffffffff-ffff-4fff-8fff-ffffffffffff");
    private static readonly Guid StoryId = Guid.Parse("11111111-1111-4111-8111-111111111111");

    private static ArtifactIdentity Artifact(string id, char hash) => new(id, "1.0.0", new string(hash, 64));

    private static ExperienceManifest Manifest(ulong id, string key, string bundle, char hash) => new()
    {
        ExperienceId = id,
        ExperienceKey = key,
        Version = "1.0.0",
        Title = key,
        Artifacts = [Artifact(bundle, hash)],
        Requirements = []
    };

    private static StoryBuilderExperienceProjection Projection(
        Guid? childRevision = null) => new(
            StoryBuilderExperienceProjection.CurrentSchema,
            WorkspaceId,
            RootId,
            RootRevision,
            "interactive",
            "AnyApp",
            "desktop",
            [
                new StoryBuilderContentReference(
                    ContentReferenceId,
                    "story",
                    StoryId,
                    null,
                    0,
                    "authored-in-workspace")
            ],
            [
                new StoryBuilderChildReference(
                    ChildId,
                    childRevision ?? ChildRevision,
                    0,
                    "nested-experience")
            ]);

    private static StoryBuilderExperienceBinding[] Bindings() =>
    [
        new(RootId, RootRevision, Manifest(7001, "root", "root.rules", 'a')),
        new(ChildId, ChildRevision, Manifest(7002, "child", "child.rules", 'b'))
    ];

    [Fact]
    public void ResolvesExactRootAndChildAndRetainsTypedSourceProvenance()
    {
        var result = StoryBuilderExperienceProjectionResolver.Resolve(Projection(), Bindings());

        Assert.Equal(7001UL, result.CanonicalManifest.ExperienceId);
        Assert.Equal("root", result.CanonicalManifest.ExperienceKey);
        Assert.Equal(WorkspaceId, result.Provenance.WorkspaceId);
        Assert.Equal(RootId, result.Provenance.ExperienceId);
        Assert.Equal(RootRevision, result.Provenance.ExperienceRevisionId);
        Assert.Equal("interactive", result.Provenance.Medium);
        Assert.Equal("AnyApp", result.Provenance.Host);
        Assert.Equal(ContentReferenceId, Assert.Single(result.Provenance.ContentReferences).ReferenceId);
        Assert.Equal("story", result.Provenance.ContentReferences[0].Kind);
        Assert.Equal(StoryId, result.Provenance.ContentReferences[0].TargetId);
        Assert.Equal(7002UL, Assert.Single(result.Children).CanonicalManifest.ExperienceId);
        Assert.Equal(ChildRevision, result.Children[0].SourceReference.RevisionId);
    }

    [Fact]
    public void ParsesStoryBuilderExporterEnvelopeAndResolvesCanonicalDeclarations()
    {
        const string json = """
        {
          "schema": "storybuilder.experience-projection.v1",
          "projection": {
            "workspaceId": "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa",
            "experienceId": "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb",
            "experienceRevisionId": "cccccccc-cccc-4ccc-8ccc-cccccccccccc",
            "medium": "interactive",
            "host": "AnyApp",
            "outputProfile": "desktop",
            "content": [
              {
                "referenceId": "ffffffff-ffff-4fff-8fff-ffffffffffff",
                "kind": "story",
                "targetId": "11111111-1111-4111-8111-111111111111",
                "targetRevisionId": null,
                "sequence": 0,
                "attribution": "authored-in-workspace"
              }
            ],
            "children": [
              {
                "experienceId": "dddddddd-dddd-4ddd-8ddd-dddddddddddd",
                "revisionId": "eeeeeeee-eeee-4eee-8eee-eeeeeeeeeeee",
                "sequence": 0,
                "attribution": "nested-experience"
              }
            ]
          }
        }
        """;

        var projection = StoryBuilderExperienceProjectionArtifactParser.Parse(json);
        var result = StoryBuilderExperienceProjectionResolver.Resolve(projection, Bindings());

        Assert.Equal(RootId, projection.ExperienceId);
        Assert.Equal(RootRevision, projection.ExperienceRevisionId);
        Assert.Equal(7001UL, result.CanonicalManifest.ExperienceId);
        Assert.Equal(7002UL, Assert.Single(result.Children).CanonicalManifest.ExperienceId);
        Assert.Null(Assert.Single(result.Provenance.ContentReferences).TargetRevisionId);
    }

    [Fact]
    public void ArtifactParserRejectsUnknownEnvelopeProperties()
    {
        const string json = """
        {
          "schema": "storybuilder.experience-projection.v1",
          "projection": {},
          "runtimeManifest": {}
        }
        """;

        Assert.Throws<System.Text.Json.JsonException>(() =>
            StoryBuilderExperienceProjectionArtifactParser.Parse(json));
    }

    [Fact]
    public void MissingPinnedChildRevisionFailsClosed()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            StoryBuilderExperienceProjectionResolver.Resolve(
                Projection(Guid.Parse("99999999-9999-4999-8999-999999999999")),
                Bindings()));

        Assert.Contains("no canonical Experiences binding", exception.Message);
    }

    [Fact]
    public void MissingRootRevisionFailsClosed()
    {
        var projection = Projection() with
        {
            ExperienceRevisionId = Guid.Parse("99999999-9999-4999-8999-999999999999")
        };

        var exception = Assert.Throws<InvalidOperationException>(() =>
            StoryBuilderExperienceProjectionResolver.Resolve(projection, Bindings()));

        Assert.Contains("root Experience revision", exception.Message);
    }

    [Fact]
    public void AmbiguousExactRevisionBindingFailsClosed()
    {
        var bindings = Bindings().Append(Bindings()[1]).ToArray();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            StoryBuilderExperienceProjectionResolver.Resolve(Projection(), bindings));

        Assert.Contains("ambiguous canonical Experiences bindings", exception.Message);
    }

    [Fact]
    public void UnsupportedProjectionSchemaFailsClosed()
    {
        var projection = Projection() with { Schema = "storybuilder.experience-projection.v99" };

        Assert.Throws<InvalidOperationException>(() =>
            StoryBuilderExperienceProjectionResolver.Resolve(projection, Bindings()));
    }

    [Fact]
    public void ProjectionReferencesAreNotPromotedToArtifactRootsOrCapabilityGrants()
    {
        var result = StoryBuilderExperienceProjectionResolver.Resolve(Projection(), Bindings());

        Assert.Single(result.CanonicalManifest.Artifacts);
        Assert.Empty(result.CanonicalManifest.Requirements);
        Assert.Single(result.Provenance.ContentReferences);
    }

    [Fact]
    public void ResolutionIsIndependentOfBindingCatalogEnumerationOrder()
    {
        var projection = Projection();
        var forward = StoryBuilderExperienceProjectionResolver.Resolve(projection, Bindings());
        var reversed = StoryBuilderExperienceProjectionResolver.Resolve(projection, Bindings().Reverse());

        Assert.Equal(
            forward.CanonicalManifest.ToCanonicalJson(),
            reversed.CanonicalManifest.ToCanonicalJson());
        Assert.Equal(forward.Provenance.WorkspaceId, reversed.Provenance.WorkspaceId);
        Assert.Equal(forward.Provenance.ExperienceId, reversed.Provenance.ExperienceId);
        Assert.Equal(forward.Provenance.ExperienceRevisionId, reversed.Provenance.ExperienceRevisionId);
        Assert.Equal(forward.Provenance.ProjectionSchema, reversed.Provenance.ProjectionSchema);
        Assert.Equal(forward.Provenance.Medium, reversed.Provenance.Medium);
        Assert.Equal(forward.Provenance.Host, reversed.Provenance.Host);
        Assert.Equal(forward.Provenance.OutputProfile, reversed.Provenance.OutputProfile);
        Assert.Equal(forward.Provenance.ContentReferences, reversed.Provenance.ContentReferences);
        Assert.Equal(forward.Provenance.ChildReferences, reversed.Provenance.ChildReferences);
        Assert.Equal(
            forward.Children.Select(child => child.CanonicalManifest.ToCanonicalJson()),
            reversed.Children.Select(child => child.CanonicalManifest.ToCanonicalJson()));
    }
}
