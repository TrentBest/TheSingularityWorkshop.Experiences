using System.Text;
using TheSingularityWorkshop.Experiences.Contracts;
using TheSingularityWorkshop.Experiences.RepositoryIntegration;
using TheSingularityWorkshop.MicroBundleRepository.Core;
using TheSingularityWorkshop.MicroBundleRepository.Local;
using Xunit;

namespace TheSingularityWorkshop.Experiences.RepositoryIntegration.Tests;

public sealed class VerifiedExperienceArtifactClosureResolverTests
{
    [Fact]
    public async Task ReturnsExactVerifiedBytesInDependencyFirstOrder()
    {
        var root = NewRepositoryRoot();
        try
        {
            var repository = new FileSystemMicroBundleRepository(root);
            var dependencyBytes = Encoding.UTF8.GetBytes("dependency bytes");
            var experienceBytes = Encoding.UTF8.GetBytes("experience bytes");
            var dependency = await repository.PutAsync("workshop/runtime/core", "1.0.0", dependencyBytes);
            var experience = await repository.PutAsync("workshop/sample/experience", "2.0.0", experienceBytes);
            var dependencyIdentity = ToIdentity(dependency);
            var experienceIdentity = ToIdentity(experience);
            var resolution = new ExperienceResolution(
                true,
                [],
                [
                    new ArtifactDescriptor(dependencyIdentity, []),
                    new ArtifactDescriptor(experienceIdentity, [new ArtifactDependency(dependencyIdentity)])
                ],
                []);

            var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(resolution, repository);

            Assert.True(result.Success);
            Assert.Empty(result.Issues);
            Assert.Equal(
                new[] { ToIdentity(dependency).StableKey, ToIdentity(experience).StableKey },
                result.OrderedArtifacts.Select(item => item.Identity.StableKey));
            Assert.Equal(dependencyBytes, result.OrderedArtifacts[0].Content.ToArray());
            Assert.Equal(experienceBytes, result.OrderedArtifacts[1].Content.ToArray());
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task MissingExactRevisionFailsTheWholeClosure()
    {
        var root = NewRepositoryRoot();
        try
        {
            var repository = new FileSystemMicroBundleRepository(root);
            var existing = await repository.PutAsync(
                "workshop/first", "1.0.0", Encoding.UTF8.GetBytes("first"));
            var missing = new ArtifactIdentity("workshop/missing", "1.0.0", new string('b', 64));

            var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
                Resolution(ToIdentity(existing), missing), repository);

            Assert.False(result.Success);
            Assert.Empty(result.OrderedArtifacts);
            Assert.Contains(result.Issues, issue => issue.Code == "repository-binding.artifact-missing");
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task MissingBytesFailEvenWhenIdentityBindingWasPersisted()
    {
        var root = NewRepositoryRoot();
        try
        {
            var repository = new FileSystemMicroBundleRepository(root);
            var binding = await repository.PutAsync(
                "workshop/missing/bytes", "1.0.0", Encoding.UTF8.GetBytes("original bytes"));
            var artifact = ToIdentity(binding);
            File.Delete(ArtifactPath(root, binding));

            var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
                Resolution(artifact), repository);

            Assert.False(result.Success);
            Assert.Empty(result.OrderedArtifacts);
            Assert.Contains(result.Issues, issue =>
                issue.Code is "repository-binding.artifact-bytes-missing" or "repository-binding.artifact-read-failed" or "repository-binding.artifact-integrity-failed");
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task CorruptBytesFailClosed()
    {
        var root = NewRepositoryRoot();
        try
        {
            var repository = new FileSystemMicroBundleRepository(root);
            var binding = await repository.PutAsync(
                "workshop/corrupt/bytes", "1.0.0", Encoding.UTF8.GetBytes("original bytes"));
            var artifact = ToIdentity(binding);
            await File.WriteAllTextAsync(ArtifactPath(root, binding), "tampered bytes");

            var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
                Resolution(artifact), repository);

            Assert.False(result.Success);
            Assert.Empty(result.OrderedArtifacts);
            Assert.Contains(result.Issues, issue =>
                issue.Code is "repository-binding.artifact-read-failed" or "repository-binding.artifact-integrity-failed");
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task FailedMetadataResolutionCannotRetrieveArtifacts()
    {
        var resolution = new ExperienceResolution(
            false, [], [], [new ContractIssue("artifact.missing-dependency", "Missing dependency.")]);

        var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
            resolution, new NeverCalledRepository());

        Assert.False(result.Success);
        Assert.Empty(result.OrderedArtifacts);
        Assert.Contains(result.Issues, issue => issue.Code == "artifact.missing-dependency");
    }

    [Fact]
    public async Task DuplicateArtifactInResolvedClosureFailsClosed()
    {
        var root = NewRepositoryRoot();
        try
        {
            var repository = new FileSystemMicroBundleRepository(root);
            var binding = await repository.PutAsync(
                "workshop/duplicate", "1.0.0", Encoding.UTF8.GetBytes("duplicate"));
            var artifact = ToIdentity(binding);

            var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
                Resolution(artifact, artifact), repository);

            Assert.False(result.Success);
            Assert.Empty(result.OrderedArtifacts);
            Assert.Contains(result.Issues, issue => issue.Code == "repository-binding.duplicate-artifact");
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task IncompleteDependencyClosureFailsBeforeRepositoryResolution()
    {
        var dependency = new ArtifactIdentity("workshop/dependency", "1.0.0", new string('a', 64));
        var root = new ArtifactIdentity("workshop/root", "1.0.0", new string('b', 64));
        var incomplete = new ExperienceResolution(
            true, [],
            [new ArtifactDescriptor(root, [new ArtifactDependency(dependency)])],
            []);

        var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
            incomplete, new NeverCalledRepository());

        Assert.False(result.Success);
        Assert.Empty(result.OrderedArtifacts);
        Assert.Contains(result.Issues, issue => issue.Code == "repository-binding.incomplete-closure");
    }

    [Fact]
    public async Task DependencyAfterItsDependentFailsBeforeRepositoryResolution()
    {
        var dependency = new ArtifactIdentity("workshop/dependency", "1.0.0", new string('a', 64));
        var root = new ArtifactIdentity("workshop/root", "1.0.0", new string('b', 64));
        var reversed = new ExperienceResolution(
            true, [],
            [
                new ArtifactDescriptor(root, [new ArtifactDependency(dependency)]),
                new ArtifactDescriptor(dependency, [])
            ],
            []);

        var result = await VerifiedExperienceArtifactClosureResolver.ResolveAsync(
            reversed, new NeverCalledRepository());

        Assert.False(result.Success);
        Assert.Empty(result.OrderedArtifacts);
        Assert.Contains(result.Issues, issue => issue.Code == "repository-binding.dependency-order-invalid");
    }

    private static ExperienceResolution Resolution(params ArtifactIdentity[] artifacts) =>
        new(true, [], artifacts.Select(item => new ArtifactDescriptor(item, [])).ToArray(), []);

    private static ArtifactIdentity ToIdentity(
        TheSingularityWorkshop.MicroBundleRepository.Core.MicroBundleIdentityBinding binding) =>
        new(binding.Identity.Ontology, binding.Identity.Version, binding.Identity.ContentHash);

    private static string ArtifactPath(
        string root,
        TheSingularityWorkshop.MicroBundleRepository.Core.MicroBundleIdentityBinding binding) =>
        Path.Combine(root,
            binding.Address.BundleId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            binding.Address.Version,
            binding.Address.ContentHash + ".bundle");

    private static string NewRepositoryRoot() =>
        Path.Combine(Path.GetTempPath(), "WorkshopExperienceVerifiedClosure", Guid.NewGuid().ToString("N"));

    private sealed class NeverCalledRepository : IMicroBundleIdentityRepository
    {
        public ValueTask<MicroBundleIdentityBinding> PutAsync(
            string ontology, string version, ReadOnlyMemory<byte> content,
            CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Repository I/O must not occur for an invalid metadata resolution.");

        public ValueTask<MicroBundleIdentityBinding?> ResolveAsync(
            MicroBundleArtifactIdentity identity, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Repository I/O must not occur for an invalid metadata resolution.");

        public ValueTask<MicroBundleIdentityBinding?> ResolveAsync(
            ulong bundleId, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Repository I/O must not occur for an invalid metadata resolution.");

        public ValueTask<MicroBundleArtifact?> GetAsync(
            MicroBundleArtifactAddress address, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Repository I/O must not occur for an invalid metadata resolution.");

        public ValueTask PutAsync(
            MicroBundleArtifact artifact, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Repository I/O must not occur for an invalid metadata resolution.");
    }
}
