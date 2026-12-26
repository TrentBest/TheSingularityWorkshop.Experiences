using TheSingularityWorkshop.Experiences.Contracts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.Contracts.Tests;

public sealed class CuratedAuthoredContentSourceTests
{
    private const string Revision = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private const string OtherRevision = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";

    [Fact]
    public async Task ExploratoriumCorpusLoadsOnlyCuratedFilesAtOneExactRevision()
    {
        var source = CuratedAuthoredContentSource.CreateExploratorium(Revision);
        var reader = new FixtureReader(new Dictionary<(string Path, string Revision), string>
        {
            [("experiences/EXPERIENCE_DIRECTORY.md", Revision)] =
                "# Exhibit Directory\n\nDiscover hands-on exhibits and playful experiments.",
            [("experiences/SingularityExploratorium/README.md", Revision)] =
                "# Singularity Exploratorium\n\nWonder first. Touch something. Ask why.",
            [("experiences/DominoStudio/README.md", Revision)] =
                "# Domino Studio\n\nDominoes explore discrete causality and toppling.",
            [("experiences/MarbleRun/README.md", Revision)] =
                "# Marble Run\n\nExplore gravity, ramps, tracks, and collisions."
        });

        var catalog = await source.LoadAsync(reader);
        var page = catalog.Search(new AuthoredContentSearchRequest("gravity"));

        var hit = Assert.Single(page.Items);
        Assert.Equal("exploratorium.marble-run", hit.ContentId);
        Assert.Equal(Revision, hit.SourceRevision);
        Assert.Equal(4, reader.Requests.Count);
        Assert.All(reader.Requests, request => Assert.Equal(Revision, request.Revision));
        Assert.Contains(reader.Requests, request =>
            request.Path == "experiences/EXPERIENCE_DIRECTORY.md");

        var retrieved = catalog.Retrieve(hit.ContentId, hit.SourceRevision);
        Assert.Equal(AuthoredContentRetrievalStatus.Found, retrieved.Status);
        Assert.Equal(
            "# Marble Run\n\nExplore gravity, ramps, tracks, and collisions.",
            retrieved.Content);
    }

    [Fact]
    public async Task MissingExactRevisionFailsWholeLoadWithoutFallback()
    {
        var source = CuratedAuthoredContentSource.CreateExploratorium(Revision);
        var reader = new FixtureReader(new Dictionary<(string Path, string Revision), string>
        {
            [("experiences/EXPERIENCE_DIRECTORY.md", OtherRevision)] =
                "A newer version must not be substituted."
        });

        var exception = await Assert.ThrowsAsync<AuthoredContentSourceRevisionUnavailableException>(
            async () => await source.LoadAsync(reader));

        Assert.Equal("experiences/EXPERIENCE_DIRECTORY.md", exception.SourcePath);
        Assert.Equal(Revision, exception.SourceRevision);
        Assert.Single(reader.Requests);
        Assert.Equal(Revision, reader.Requests[0].Revision);
    }

    [Fact]
    public async Task LoadObservesCancellationBeforeReadingNextSource()
    {
        var source = CuratedAuthoredContentSource.CreateExploratorium(Revision);
        var reader = new FixtureReader(new Dictionary<(string Path, string Revision), string>());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            async () => await source.LoadAsync(reader, cancellation.Token));
        Assert.Empty(reader.Requests);
    }

    [Fact]
    public void CuratedSourceRejectsInvalidRevisionAndDuplicateIdentity()
    {
        Assert.Throws<ArgumentException>(() =>
            CuratedAuthoredContentSource.CreateExploratorium("not-a-commit"));

        var entry = new AuthoredContentSourceEntry(
            "duplicate", "Title", "design", "Experiences", null,
            "experiences/one.md", Revision, "authored-design");
        Assert.Throws<ArgumentException>(() =>
            new CuratedAuthoredContentSource([entry, entry]));
    }

    private sealed class FixtureReader(
        IReadOnlyDictionary<(string Path, string Revision), string> files) : IAuthoredContentRevisionReader
    {
        public List<(string Path, string Revision)> Requests { get; } = [];

        public ValueTask<string?> ReadAsync(
            string sourcePath,
            string sourceRevision,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Requests.Add((sourcePath, sourceRevision));
            return ValueTask.FromResult(files.GetValueOrDefault((sourcePath, sourceRevision)));
        }
    }
}
