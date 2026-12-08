using System.Security.Cryptography;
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
            return Failure(resolution.Issues.Count > 0
                ? resolution.Issues
                : [new("repository-binding.source-resolution-failed",
                    "The Experience metadata resolution failed; repository retrieval was not attempted.")]);

        if (resolution.OrderedArtifacts is null || resolution.OrderedArtifacts.Count == 0)
            return Failure(new("repository-binding.empty-closure",
                "A successful Experience resolution must contain at least one artifact."));

        // Resolve every portable identity first. The map is local to this operation and never escapes.
        var bindingsByKey = new Dictionary<string, MicroBundleIdentityBinding>(StringComparer.Ordinal);
        var handles = new HashSet<ulong>();
        foreach (var descriptor in resolution.OrderedArtifacts)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (descriptor is null || descriptor.Identity is null || !descriptor.Identity.IsValid)
                return Failure(new("repository-binding.invalid-artifact",
                    "The Experience metadata closure contains an invalid artifact identity."));

            var artifact = descriptor.Identity;
            if (!bindingsByKey.TryAdd(artifact.StableKey, null!))
                return Failure(new("repository-binding.duplicate-artifact",
                    $"The Experience metadata closure contains duplicate artifact '{artifact.BundleId}@{artifact.Version}'."));

            MicroBundleIdentityBinding? binding;
            try
            {
                binding = await repository.ResolveAsync(
                    new MicroBundleArtifactIdentity(artifact.BundleId, artifact.Version, artifact.Sha256),
                    cancellationToken);
            }
            catch (OperationCanceledException) { throw; }
            catch (IOException exception)
            {
                return Failure(new("repository-binding.identity-resolution-failed",
                    $"Repository identity resolution failed for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }
            catch (ArgumentException exception)
            {
                return Failure(new("repository-binding.identity-invalid",
                    $"Repository rejected '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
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

            bindingsByKey[artifact.StableKey] = binding;
        }

        // Retrieve and independently hash every artifact. Do not expose a partial closure on failure.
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
            catch (IOException exception)
            {
                return Failure(new("repository-binding.artifact-read-failed",
                    $"Repository could not retrieve '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }
            catch (ArgumentException exception)
            {
                return Failure(new("repository-binding.artifact-address-invalid",
                    $"Repository rejected the stored address for '{artifact.BundleId}@{artifact.Version}': {exception.Message}"));
            }

            if (stored is null)
                return Failure(new("repository-binding.artifact-bytes-missing",
                    $"The persisted address for '{artifact.BundleId}@{artifact.Version}' has no artifact bytes."));

            if (stored.Address != binding.Address)
                return Failure(new("repository-binding.address-mismatch",
                    $"Repository returned bytes at a different address for '{artifact.BundleId}@{artifact.Version}'."));

            var actualHash = Convert.ToHexString(SHA256.HashData(stored.Content.Span));
            if (!StringComparer.OrdinalIgnoreCase.Equals(actualHash, artifact.Sha256))
                return Failure(new("repository-binding.hash-mismatch",
                    $"Retrieved bytes for '{artifact.BundleId}@{artifact.Version}' do not match the manifest SHA-256."));

            verified.Add(new VerifiedExperienceArtifact(artifact, stored.Content));
        }

        return new(true, verified.AsReadOnly(), Array.Empty<ContractIssue>());
    }

    private static VerifiedExperienceArtifactClosure Failure(ContractIssue issue) => Failure([issue]);

    private static VerifiedExperienceArtifactClosure Failure(IReadOnlyList<ContractIssue> issues) =>
        new(false, Array.Empty<VerifiedExperienceArtifact>(), issues);
}
