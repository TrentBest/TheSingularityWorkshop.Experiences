using TheSingularityWorkshop.Experiences.Contracts;
using TheSingularityWorkshop.MicroBundleRepository.Core;

namespace TheSingularityWorkshop.Experiences.RepositoryIntegration;

/// <summary>A portable Experience artifact paired with bytes verified against its immutable SHA-256.</summary>
public sealed class VerifiedExperienceArtifact
{
    private readonly byte[] _content;

    internal VerifiedExperienceArtifact(ArtifactIdentity identity, ReadOnlyMemory<byte> content)
    {
        Identity = identity ?? throw new ArgumentNullException(nameof(identity));
        _content = content.ToArray();
    }

    public ArtifactIdentity Identity { get; }
    public ReadOnlyMemory<byte> Content => _content;
}

/// <summary>A complete dependency-first set of repository-resolved and byte-verified Experience artifacts.</summary>
public sealed record VerifiedExperienceArtifactClosure(
    bool Success,
    IReadOnlyList<VerifiedExperienceArtifact> OrderedArtifacts,
    IReadOnlyList<ContractIssue> Issues);

/// <summary>
/// Resolves a host-neutral Experience metadata closure through MicroBundleRepository and returns verified bytes.
/// Repository-local numeric addresses remain private to this adapter; no runtime/domain IDs are created.
/// </summary>
public static class VerifiedExperienceArtifactClosureResolver
{
    public static async ValueTask<VerifiedExperienceArtifactClosure> ResolveAsync(
        ExperienceResolution resolution,
        IMicroBundleIdentityRepository repository,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(resolution);
        ArgumentNullException.ThrowIfNull(repository);

        if (!resolution.Success)
            return FailureMany(resolution.Issues.Count > 0
                ? resolution.Issues
                : [new("repository-binding.source-resolution-failed",
                    "The Experience metadata resolution failed; repository retrieval was not attempted.")]);

        if (resolution.OrderedArtifacts is null || resolution.OrderedArtifacts.Count == 0)
            return Failure(new("repository-binding.empty-closure",
                "A successful Experience resolution must contain at least one artifact."));

        // Validate closure completeness and dependency-first order before any repository I/O.
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < resolution.OrderedArtifacts.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var descriptor = resolution.OrderedArtifacts[index];
            if (descriptor is null || descriptor.Identity is null || !descriptor.Identity.IsValid)
                return Failure(new("repository-binding.invalid-artifact",
                    "The Experience metadata closure contains an invalid artifact identity."));

            if (!positions.TryAdd(descriptor.Identity.StableKey, index))
                return Failure(new("repository-binding.duplicate-artifact",
                    $"The Experience metadata closure contains duplicate artifact '{descriptor.Identity.BundleId}@{descriptor.Identity.Version}'."));
        }

        for (var index = 0; index < resolution.OrderedArtifacts.Count; index++)
        {
            var descriptor = resolution.OrderedArtifacts[index];
            if (descriptor.Dependencies is null)
                return Failure(new("repository-binding.invalid-dependencies",
                    $"Artifact '{descriptor.Identity.BundleId}@{descriptor.Identity.Version}' has a null dependency list."));

            foreach (var dependency in descriptor.Dependencies)
            {
                if (dependency is null || dependency.Artifact is null || !dependency.Artifact.IsValid)
                    return Failure(new("repository-binding.invalid-dependency",
                        $"Artifact '{descriptor.Identity.BundleId}@{descriptor.Identity.Version}' contains an invalid dependency."));

                if (!positions.TryGetValue(dependency.Artifact.StableKey, out var dependencyIndex))
                    return Failure(new("repository-binding.incomplete-closure",
                        $"Dependency '{dependency.Artifact.BundleId}@{dependency.Artifact.Version}' is absent from the resolved closure."));

                if (dependencyIndex >= index)
                    return Failure(new("repository-binding.dependency-order-invalid",
                        $"Dependency '{dependency.Artifact.BundleId}@{dependency.Artifact.Version}' does not precede dependent artifact '{descriptor.Identity.BundleId}@{descriptor.Identity.Version}'."));
            }
        }

        // The repository-local identity map is scoped to this operation and never escapes.
        var bindingsByKey = new Dictionary<string, MicroBundleIdentityBinding>(StringComparer.Ordinal);
        var handles = new HashSet<ulong>();
        foreach (var descriptor in resolution.OrderedArtifacts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var artifact = descriptor.Identity;

            MicroBundleIdentityBinding? binding;
            try
            {
                binding = await repository.ResolveAsync(
                    new MicroBundleArtifactIdentity(artifact.BundleId, artifact.Version, artifact.Sha256),
                    cancellationToken);
            }
            catch (OperationCanceledException) { throw; }
            catch (InvalidDataException exception)
            {
                return Failure(new("repository-binding.artifact-integrity-failed",
                    $"Repository could not verify the stored revision for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }
            catch (IOException exception)
            {
                return Failure(new("repository-binding.identity-resolution-failed",
                    $"Repository identity resolution failed for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }
            catch (ArgumentException exception)
            {
                return Failure(new("repository-binding.artifact-integrity-failed",
                    $"Repository rejected the stored identity binding or its artifact bytes for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }

            if (binding is null)
                return Failure(new("repository-binding.artifact-missing",
                    $"Repository has no exact persisted revision for '{artifact.BundleId}@{artifact.Version}'."));

            if (binding.Identity is null ||
                !StringComparer.Ordinal.Equals(binding.Identity.Ontology, artifact.BundleId) ||
                !StringComparer.Ordinal.Equals(binding.Identity.Version, artifact.Version) ||
                !StringComparer.OrdinalIgnoreCase.Equals(binding.Identity.ContentHash, artifact.Sha256) ||
                binding.Address.BundleId == 0 ||
                !StringComparer.Ordinal.Equals(binding.Address.Version, artifact.Version) ||
                !StringComparer.OrdinalIgnoreCase.Equals(binding.Address.ContentHash, artifact.Sha256))
                return Failure(new("repository-binding.identity-mismatch",
                    $"Repository returned a binding that does not match the exact portable identity '{artifact.BundleId}@{artifact.Version}'."));

            if (!handles.Add(binding.Address.BundleId))
                return Failure(new("repository-binding.aliased-handle",
                    $"Repository-local address '{binding.Address.BundleId}' is aliased by multiple portable artifacts."));

            bindingsByKey.Add(artifact.StableKey, binding);
        }

        // Retrieve Repository-verified artifact values. Do not expose a partial closure on failure.
        var verified = new List<VerifiedExperienceArtifact>(resolution.OrderedArtifacts.Count);
        foreach (var descriptor in resolution.OrderedArtifacts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var artifact = descriptor.Identity;
            var binding = bindingsByKey[artifact.StableKey];

            MicroBundleArtifact? stored;
            try
            {
                stored = await repository.GetAsync(binding.Address, cancellationToken);
            }
            catch (OperationCanceledException) { throw; }
            catch (InvalidDataException exception)
            {
                return Failure(new("repository-binding.artifact-integrity-failed",
                    $"Repository could not verify retrieved bytes for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }
            catch (IOException exception)
            {
                return Failure(new("repository-binding.artifact-read-failed",
                    $"Repository could not retrieve '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }
            catch (ArgumentException exception)
            {
                return Failure(new("repository-binding.artifact-integrity-failed",
                    $"Repository rejected the returned artifact bytes or address for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }

            if (stored is null)
                return Failure(new("repository-binding.artifact-bytes-missing",
                    $"The persisted address for '{artifact.BundleId}@{artifact.Version}' has no artifact bytes."));

            if (stored.Address != binding.Address)
                return Failure(new("repository-binding.address-mismatch",
                    $"Repository returned bytes at a different address for '{artifact.BundleId}@{artifact.Version}'."));

            // MicroBundleArtifact is the Repository-owned verified-byte value: its constructor
            // rejects content whose SHA-256 does not match the immutable address. Do not duplicate
            // Repository's hashing/storage implementation in Experiences.
            verified.Add(new VerifiedExperienceArtifact(artifact, stored.Content));
        }

        return new(true, verified.AsReadOnly(), Array.Empty<ContractIssue>());
    }

    private static VerifiedExperienceArtifactClosure Failure(ContractIssue issue) => FailureMany(new[] { issue });

    private static VerifiedExperienceArtifactClosure FailureMany(IReadOnlyList<ContractIssue> issues) =>
        new(false, Array.Empty<VerifiedExperienceArtifact>(), issues);
}
