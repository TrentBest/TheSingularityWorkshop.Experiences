namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>
/// Minimal v1 transport shape copied from StoryBuilder's public projection envelope.
/// This is an adapter input, not an ExperienceManifest or runtime manifest.
/// </summary>
public sealed record StoryBuilderExperienceProjection(
    string Schema,
    Guid WorkspaceId,
    Guid ExperienceId,
    Guid ExperienceRevisionId,
    string Medium,
    string Host,
    string OutputProfile,
    IReadOnlyList<StoryBuilderContentReference> Content,
    IReadOnlyList<StoryBuilderChildReference> Children)
{
    public const string CurrentSchema = "storybuilder.experience-projection.v1";

    public void Validate()
    {
        if (!string.Equals(Schema, CurrentSchema, StringComparison.Ordinal))
            throw new InvalidOperationException($"Unsupported StoryBuilder projection schema: '{Schema}'.");
        if (WorkspaceId == Guid.Empty || ExperienceId == Guid.Empty || ExperienceRevisionId == Guid.Empty)
            throw new InvalidOperationException("StoryBuilder projection workspace, Experience, and revision identities are required.");
        if (string.IsNullOrWhiteSpace(Medium) || string.IsNullOrWhiteSpace(Host) || string.IsNullOrWhiteSpace(OutputProfile))
            throw new InvalidOperationException("StoryBuilder projection medium, host, and output profile are required.");
        if (Content is null || Children is null || Content.Any(item => item is null) || Children.Any(item => item is null))
            throw new InvalidOperationException("StoryBuilder projection content and child collections cannot be null or contain null entries.");

        var referenceIds = new HashSet<Guid>();
        foreach (var reference in Content)
        {
            if (reference.ReferenceId == Guid.Empty || !referenceIds.Add(reference.ReferenceId))
                throw new InvalidOperationException("StoryBuilder content reference IDs must be non-empty and unique.");
            if (!SupportedContentKinds.Contains(reference.Kind, StringComparer.Ordinal))
                throw new InvalidOperationException($"Unsupported StoryBuilder content reference kind: '{reference.Kind}'.");
            if (reference.TargetId == Guid.Empty || reference.TargetRevisionId == Guid.Empty)
                throw new InvalidOperationException("StoryBuilder content targets must have a non-empty identity and any supplied revision must be non-empty.");
            if (reference.Sequence < 0)
                throw new InvalidOperationException("StoryBuilder content sequence values cannot be negative.");
            if (string.IsNullOrWhiteSpace(reference.Attribution))
                throw new InvalidOperationException("StoryBuilder content-reference attribution is required.");
        }

        if (Content.Select(item => item.Sequence).Distinct().Count() != Content.Count)
            throw new InvalidOperationException("StoryBuilder content-reference sequence values must be unique.");

        var childIds = new HashSet<(Guid ExperienceId, Guid RevisionId)>();
        foreach (var child in Children)
        {
            if (child.ExperienceId == Guid.Empty || child.RevisionId == Guid.Empty ||
                child.ExperienceId == ExperienceId && child.RevisionId == ExperienceRevisionId)
                throw new InvalidOperationException("StoryBuilder child references must identify a non-empty, non-self exact revision.");
            if (!childIds.Add((child.ExperienceId, child.RevisionId)))
                throw new InvalidOperationException("StoryBuilder child references cannot duplicate an exact Experience revision.");
            if (child.Sequence < 0 || string.IsNullOrWhiteSpace(child.Attribution))
                throw new InvalidOperationException("StoryBuilder child sequence and attribution are invalid.");
        }

        if (Children.Select(item => item.Sequence).Distinct().Count() != Children.Count)
            throw new InvalidOperationException("StoryBuilder child sequence values must be unique.");
    }

    private static readonly string[] SupportedContentKinds =
        ["story", "scene", "campaign", "publicationEdition"];
}

/// <summary>A typed pointer into a canonical StoryBuilder-owned content record.</summary>
public sealed record StoryBuilderContentReference(
    Guid ReferenceId,
    string Kind,
    Guid TargetId,
    Guid? TargetRevisionId,
    int Sequence,
    string Attribution);

/// <summary>A pinned child Experience identity/revision link from StoryBuilder's projection.</summary>
public sealed record StoryBuilderChildReference(
    Guid ExperienceId,
    Guid RevisionId,
    int Sequence,
    string Attribution);

/// <summary>
/// An explicit catalog binding from one StoryBuilder-owned identity/revision pair to the canonical
/// Experiences-owned manifest for that exact authored revision.
/// </summary>
public sealed record StoryBuilderExperienceBinding(
    Guid ExperienceId,
    Guid RevisionId,
    ExperienceManifest Manifest);

/// <summary>Source provenance retained beside, never merged into, the canonical Experience manifest.</summary>
public sealed record StoryBuilderProjectionProvenance(
    Guid WorkspaceId,
    Guid ExperienceId,
    Guid ExperienceRevisionId,
    string ProjectionSchema,
    string Medium,
    string Host,
    string OutputProfile,
    IReadOnlyList<StoryBuilderContentReference> ContentReferences,
    IReadOnlyList<StoryBuilderChildReference> ChildReferences);

/// <summary>A child canonical declaration resolved from one exact StoryBuilder child revision.</summary>
public sealed record ResolvedStoryBuilderChildExperience(
    StoryBuilderChildReference SourceReference,
    ExperienceManifest CanonicalManifest);

/// <summary>
/// Successful adapter output. The canonical manifest remains Experiences-owned; StoryBuilder
/// references and revision lineage remain explicit provenance rather than artifact roots or copied canon.
/// </summary>
public sealed record StoryBuilderExperienceProjectionResolution(
    ExperienceManifest CanonicalManifest,
    StoryBuilderProjectionProvenance Provenance,
    IReadOnlyList<ResolvedStoryBuilderChildExperience> Children);

/// <summary>
/// Deterministically maps StoryBuilder's authored projection to canonical Experiences declarations.
/// It performs no repository I/O, artifact retrieval, capability selection, host authorization, or activation.
/// </summary>
public static class StoryBuilderExperienceProjectionResolver
{
    public static StoryBuilderExperienceProjectionResolution Resolve(
        StoryBuilderExperienceProjection projection,
        IEnumerable<StoryBuilderExperienceBinding> bindings)
    {
        ArgumentNullException.ThrowIfNull(projection);
        ArgumentNullException.ThrowIfNull(bindings);
        projection.Validate();

        var bindingList = bindings.ToArray();
        if (bindingList.Any(binding => binding is null))
            throw new InvalidOperationException("The StoryBuilder Experience binding catalog cannot contain null entries.");

        foreach (var binding in bindingList)
        {
            if (binding.ExperienceId == Guid.Empty || binding.RevisionId == Guid.Empty || binding.Manifest is null)
                throw new InvalidOperationException("Every StoryBuilder Experience binding requires exact source identity and a canonical manifest.");
            binding.Manifest.Validate();
        }

        var root = ResolveExact(
            bindingList,
            projection.ExperienceId,
            projection.ExperienceRevisionId,
            "root");

        var children = projection.Children
            .OrderBy(item => item.Sequence)
            .Select(child => new ResolvedStoryBuilderChildExperience(
                child,
                ResolveExact(bindingList, child.ExperienceId, child.RevisionId, "child")))
            .ToArray();

        var provenance = new StoryBuilderProjectionProvenance(
            projection.WorkspaceId,
            projection.ExperienceId,
            projection.ExperienceRevisionId,
            projection.Schema,
            projection.Medium,
            projection.Host,
            projection.OutputProfile,
            projection.Content.OrderBy(item => item.Sequence).ToArray(),
            projection.Children.OrderBy(item => item.Sequence).ToArray());

        return new StoryBuilderExperienceProjectionResolution(root, provenance, children);
    }

    private static ExperienceManifest ResolveExact(
        IReadOnlyList<StoryBuilderExperienceBinding> bindings,
        Guid experienceId,
        Guid revisionId,
        string role)
    {
        var matches = bindings
            .Where(binding => binding.ExperienceId == experienceId && binding.RevisionId == revisionId)
            .ToArray();

        if (matches.Length == 0)
            throw new InvalidOperationException($"StoryBuilder {role} Experience revision '{experienceId:D}/{revisionId:D}' has no canonical Experiences binding.");
        if (matches.Length > 1)
            throw new InvalidOperationException($"StoryBuilder {role} Experience revision '{experienceId:D}/{revisionId:D}' has ambiguous canonical Experiences bindings.");

        return matches[0].Manifest;
    }
}
