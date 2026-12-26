namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>
/// Reads one repository-relative source file at an exact Git commit. Implementations must not
/// silently fall back to the current branch or another revision.
/// </summary>
public interface IAuthoredContentRevisionReader
{
    ValueTask<string?> ReadAsync(
        string sourcePath,
        string sourceRevision,
        CancellationToken cancellationToken = default);
}

/// <summary>Explicit metadata admission for one authored source document.</summary>
public sealed record AuthoredContentSourceEntry(
    string ContentId,
    string Title,
    string ContentKind,
    string OwningDomain,
    string? ExperienceKey,
    string SourcePath,
    string SourceRevision,
    string Maturity,
    AuthoredContentVisibility Visibility = AuthoredContentVisibility.Public);

/// <summary>
/// Loads a small, explicitly curated corpus into the bounded discovery catalog. The host supplies
/// the revision-aware reader; this adapter neither crawls the repository nor performs network I/O.
/// A missing exact-revision source file fails the whole load rather than producing a partial corpus.
/// </summary>
public sealed class CuratedAuthoredContentSource
{
    private readonly AuthoredContentSourceEntry[] _entries;

    public CuratedAuthoredContentSource(IEnumerable<AuthoredContentSourceEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        _entries = entries.ToArray();
        if (_entries.Length is 0 or > AuthoredContentDiscoveryCatalog.MaximumCorpusDocuments)
            throw new ArgumentException(
                $"A curated source must contain 1–{AuthoredContentDiscoveryCatalog.MaximumCorpusDocuments} entries.",
                nameof(entries));

        foreach (var entry in _entries)
        {
            ArgumentNullException.ThrowIfNull(entry);
            new AuthoredContentDocument
            {
                ContentId = entry.ContentId,
                Title = entry.Title,
                ContentKind = entry.ContentKind,
                OwningDomain = entry.OwningDomain,
                ExperienceKey = entry.ExperienceKey,
                SourcePath = entry.SourcePath,
                SourceRevision = entry.SourceRevision,
                Excerpt = "metadata validation",
                Content = "metadata validation",
                Maturity = entry.Maturity,
                Visibility = entry.Visibility
            }.Validate();
        }

        var duplicate = _entries.GroupBy(entry => entry.ContentId, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new ArgumentException($"Duplicate curated content ID '{duplicate.Key}'.", nameof(entries));
    }

    /// <summary>
    /// Curates the first Exploratorium corpus. The caller pins every file to the same exact
    /// repository commit so the resulting catalog is a coherent source snapshot.
    /// </summary>
    public static CuratedAuthoredContentSource CreateExploratorium(string sourceRevision) =>
        new([
            new(
                "exploratorium.directory",
                "Singularity Exploratorium — Exhibit Directory",
                "exhibit-directory",
                "SingularityExploratorium",
                "singularity-exploratorium",
                "experiences/EXPERIENCE_DIRECTORY.md",
                sourceRevision,
                "authored-design"),
            new(
                "exploratorium.institution",
                "Singularity Exploratorium",
                "experience-design",
                "SingularityExploratorium",
                "singularity-exploratorium",
                "experiences/SingularityExploratorium/README.md",
                sourceRevision,
                "authored-design"),
            new(
                "exploratorium.domino-studio",
                "Domino Studio",
                "exhibit-design",
                "DominoStudio",
                "domino-studio",
                "experiences/DominoStudio/README.md",
                sourceRevision,
                "authored-design"),
            new(
                "exploratorium.marble-run",
                "Marble Run",
                "exhibit-design",
                "MarbleRun",
                "marble-run",
                "experiences/MarbleRun/README.md",
                sourceRevision,
                "authored-design")
        ]);

    public async ValueTask<AuthoredContentDiscoveryCatalog> LoadAsync(
        IAuthoredContentRevisionReader reader,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var documents = new List<AuthoredContentDocument>(_entries.Length);
        foreach (var entry in _entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = await reader.ReadAsync(
                entry.SourcePath,
                entry.SourceRevision,
                cancellationToken).ConfigureAwait(false);

            if (content is null)
                throw new AuthoredContentSourceRevisionUnavailableException(
                    entry.SourcePath,
                    entry.SourceRevision);

            documents.Add(new AuthoredContentDocument
            {
                ContentId = entry.ContentId,
                Title = entry.Title,
                ContentKind = entry.ContentKind,
                OwningDomain = entry.OwningDomain,
                ExperienceKey = entry.ExperienceKey,
                SourcePath = entry.SourcePath,
                SourceRevision = entry.SourceRevision,
                Excerpt = CreateExcerpt(content),
                Content = content,
                Maturity = entry.Maturity,
                Visibility = entry.Visibility
            });
        }

        return new AuthoredContentDiscoveryCatalog(documents);
    }

    private static string CreateExcerpt(string content)
    {
        var normalized = string.Join(' ',
            content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        if (normalized.Length <= 1200)
            return normalized;

        var excerpt = normalized[..1200];
        var lastSpace = excerpt.LastIndexOf(' ');
        return (lastSpace > 600 ? excerpt[..lastSpace] : excerpt).Trim();
    }
}

/// <summary>Signals that a curated source file is unavailable at its declared exact commit.</summary>
public sealed class AuthoredContentSourceRevisionUnavailableException : InvalidOperationException
{
    public AuthoredContentSourceRevisionUnavailableException(string sourcePath, string sourceRevision)
        : base($"Authored content '{sourcePath}' is unavailable at exact source revision '{sourceRevision}'.")
    {
        SourcePath = sourcePath;
        SourceRevision = sourceRevision;
    }

    public string SourcePath { get; }
    public string SourceRevision { get; }
}
