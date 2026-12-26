using System.Security.Cryptography;
using System.Text;

namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>Visibility authored by the content owner. Hosts must authorize callers before widening scope.</summary>
public enum AuthoredContentVisibility
{
    Public = 0,
    Restricted = 1,
    Private = 2
}

/// <summary>
/// One explicitly admitted, source-pinned content document. Excerpts are discovery text; Content is
/// returned only by exact-revision retrieval.
/// </summary>
public sealed record AuthoredContentDocument
{
    public string ContentId { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string ContentKind { get; init; } = string.Empty;
    public string OwningDomain { get; init; } = string.Empty;
    public string? ExperienceKey { get; init; }
    public string SourcePath { get; init; } = string.Empty;
    public string SourceRevision { get; init; } = string.Empty;
    public string Excerpt { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string Maturity { get; init; } = string.Empty;
    public AuthoredContentVisibility Visibility { get; init; } = AuthoredContentVisibility.Public;
    public IReadOnlyList<string> SupersedesContentIds { get; init; } = [];
    public IReadOnlyList<string> RelatedContentIds { get; init; } = [];

    public void Validate()
    {
        Require(ContentId, nameof(ContentId), 160);
        Require(Title, nameof(Title), 240);
        Require(ContentKind, nameof(ContentKind), 80);
        Require(OwningDomain, nameof(OwningDomain), 160);
        Require(SourcePath, nameof(SourcePath), 512);
        Require(Maturity, nameof(Maturity), 80);
        if (ExperienceKey is not null)
            Require(ExperienceKey, nameof(ExperienceKey), 160);
        if (Excerpt is null || string.IsNullOrWhiteSpace(Excerpt) || Excerpt.Length > 1200)
            throw new ArgumentException("Excerpt must contain 1–1200 characters.");
        if (Content is null || string.IsNullOrWhiteSpace(Content) || Encoding.UTF8.GetByteCount(Content) > 1_000_000)
            throw new ArgumentException("Content must contain 1–1,000,000 UTF-8 bytes.");
        if (!IsRevision(SourceRevision))
            throw new ArgumentException("Source revision must be a 40- or 64-character hexadecimal commit identity.");
        if (!Enum.IsDefined(Visibility))
            throw new ArgumentException("Content visibility is invalid.");
        if (SourcePath.StartsWith("/", StringComparison.Ordinal) ||
            SourcePath.Contains('\\') ||
            SourcePath.Split('/').Any(part => part is "" or "." or ".."))
            throw new ArgumentException("Source path must be a normalized repository-relative path.");
        if (SupersedesContentIds is null || RelatedContentIds is null ||
            SupersedesContentIds.Any(string.IsNullOrWhiteSpace) ||
            RelatedContentIds.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Content relationships must contain non-empty IDs.");
    }

    private static void Require(string value, string name, int maximum)
    {
        if (value is null || string.IsNullOrWhiteSpace(value) || value.Length > maximum ||
            !string.Equals(value, value.Trim(), StringComparison.Ordinal) || value.Any(char.IsControl))
            throw new ArgumentException($"{name} must be non-empty, trimmed, and no longer than {maximum} characters.");
    }

    private static bool IsRevision(string value) =>
        value is not null && (value.Length is 40 or 64) && value.All(Uri.IsHexDigit);
}

public sealed record AuthoredContentSearchRequest(
    string? Query = null,
    int PageSize = 10,
    string? ContinuationToken = null,
    AuthoredContentVisibility MaximumVisibility = AuthoredContentVisibility.Public)
{
    // Make the safe default explicit even for call sites that use target-typed new().
    public AuthoredContentSearchRequest()
        : this(null, 10, null, AuthoredContentVisibility.Public)
    {
    }
}

public sealed record AuthoredContentSearchHit(
    string ContentId,
    string Title,
    string ContentKind,
    string OwningDomain,
    string? ExperienceKey,
    string SourcePath,
    string SourceRevision,
    string ContentSha256,
    string Excerpt,
    string Maturity,
    AuthoredContentVisibility Visibility,
    IReadOnlyList<string> SupersedesContentIds,
    IReadOnlyList<string> RelatedContentIds);

public sealed record AuthoredContentSearchPage(
    IReadOnlyList<AuthoredContentSearchHit> Items,
    string? ContinuationToken,
    string SnapshotRevision);

public enum AuthoredContentRetrievalStatus
{
    Found,
    NotFound,
    RevisionUnavailable,
    VisibilityDenied
}

public sealed record AuthoredContentRetrievalResult(
    AuthoredContentRetrievalStatus Status,
    string ContentId,
    string RequestedRevision,
    string? SourcePath = null,
    string? Content = null,
    string? ContentSha256 = null);

/// <summary>
/// Read-only bounded discovery over one immutable source snapshot. This is a source contract, not a
/// filesystem crawler, publication registry, authorization service, or semantic search engine.
/// Callers construct it only from documents explicitly admitted to discovery.
/// </summary>
public sealed class AuthoredContentDiscoveryCatalog
{
    public const int MaximumPageSize = 50;
    public const int MaximumCorpusDocuments = 10_000;
    private readonly AuthoredContentDocument[] _documents;
    private readonly string _snapshotRevision;

    public AuthoredContentDiscoveryCatalog(IEnumerable<AuthoredContentDocument> documents)
    {
        ArgumentNullException.ThrowIfNull(documents);
        var suppliedDocuments = documents.ToArray();
        if (suppliedDocuments.Length > MaximumCorpusDocuments)
            throw new ArgumentException($"A source snapshot cannot exceed {MaximumCorpusDocuments} documents.", nameof(documents));
        _documents = suppliedDocuments.Select(document => document is null ? null! : document with
        {
            SupersedesContentIds = document.SupersedesContentIds?.ToArray() ?? null!,
            RelatedContentIds = document.RelatedContentIds?.ToArray() ?? null!
        }).ToArray();
        foreach (var document in _documents)
        {
            if (document is null)
                throw new ArgumentException("The discovery corpus cannot contain null documents.", nameof(documents));
            document.Validate();
        }

        var duplicate = _documents.GroupBy(item => item.ContentId, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new ArgumentException($"Duplicate content ID '{duplicate.Key}' in one source snapshot.", nameof(documents));

        var identity = new StringBuilder();
        foreach (var item in _documents.OrderBy(item => item.ContentId, StringComparer.Ordinal))
        {
            AppendPart(identity, item.ContentId);
            AppendPart(identity, item.Title);
            AppendPart(identity, item.ContentKind);
            AppendPart(identity, item.OwningDomain);
            AppendPart(identity, item.ExperienceKey);
            AppendPart(identity, item.SourcePath);
            AppendPart(identity, item.SourceRevision);
            AppendPart(identity, item.Excerpt);
            AppendPart(identity, Digest(item.Content));
            AppendPart(identity, item.Maturity);
            AppendPart(identity, item.Visibility.ToString());
            AppendList(identity, item.SupersedesContentIds);
            AppendList(identity, item.RelatedContentIds);
        }
        _snapshotRevision = Digest(identity.ToString());
    }

    public AuthoredContentSearchPage Search(
        AuthoredContentSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (request.PageSize is < 1 or > MaximumPageSize)
            throw new ArgumentOutOfRangeException(nameof(request), $"Page size must be between 1 and {MaximumPageSize}.");
        if (request.Query?.Length > 256)
            throw new ArgumentException("Query cannot exceed 256 characters.", nameof(request));
        if (!Enum.IsDefined(request.MaximumVisibility))
            throw new ArgumentOutOfRangeException(nameof(request), "Visibility scope is invalid.");

        var query = (request.Query ?? string.Empty).Trim();
        var queryHash = Digest($"{_snapshotRevision}\0{query.ToUpperInvariant()}\0{request.MaximumVisibility}\0{request.PageSize}");
        var offset = request.ContinuationToken is null
            ? 0
            : DecodeContinuation(request.ContinuationToken, queryHash);

        var matches = new List<AuthoredContentDocument>();
        foreach (var document in _documents)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if ((int)document.Visibility > (int)request.MaximumVisibility)
                continue;
            if (Matches(document, query))
                matches.Add(document);
        }

        var ordered = matches.OrderBy(item => item.ContentId, StringComparer.Ordinal).ToArray();
        if (offset > ordered.Length)
            throw new ArgumentException("Continuation token offset is outside this result set.", nameof(request));

        var page = ordered.Skip(offset).Take(request.PageSize).ToArray();
        var nextOffset = offset + page.Length;
        var continuation = nextOffset < ordered.Length
            ? EncodeContinuation(nextOffset, queryHash)
            : null;

        return new AuthoredContentSearchPage(
            page.Select(ToHit).ToArray(),
            continuation,
            _snapshotRevision);
    }

    /// <summary>Retrieves complete content only when both stable ID and exact source revision match.</summary>
    public AuthoredContentRetrievalResult Retrieve(
        string contentId,
        string sourceRevision,
        AuthoredContentVisibility maximumVisibility = AuthoredContentVisibility.Public,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(contentId))
            throw new ArgumentException("Content ID is required.", nameof(contentId));
        if (string.IsNullOrWhiteSpace(sourceRevision))
            throw new ArgumentException("Exact source revision is required.", nameof(sourceRevision));
        if (!Enum.IsDefined(maximumVisibility))
            throw new ArgumentOutOfRangeException(nameof(maximumVisibility));

        var document = _documents.FirstOrDefault(item =>
            string.Equals(item.ContentId, contentId, StringComparison.Ordinal));
        if (document is null)
            return new(AuthoredContentRetrievalStatus.NotFound, contentId, sourceRevision);
        if ((int)document.Visibility > (int)maximumVisibility)
            return new(AuthoredContentRetrievalStatus.VisibilityDenied, contentId, sourceRevision);
        if (!string.Equals(document.SourceRevision, sourceRevision, StringComparison.OrdinalIgnoreCase))
            return new(AuthoredContentRetrievalStatus.RevisionUnavailable, contentId, sourceRevision);

        return new(
            AuthoredContentRetrievalStatus.Found,
            document.ContentId,
            sourceRevision,
            document.SourcePath,
            document.Content,
            Digest(document.Content));
    }

    private static bool Matches(AuthoredContentDocument document, string query)
    {
        if (query.Length == 0)
            return true;
        var terms = query.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var searchable = string.Join('\n', document.ContentId, document.Title, document.ContentKind,
            document.OwningDomain, document.ExperienceKey ?? string.Empty, document.Excerpt, document.Content);
        return terms.All(term => searchable.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    private static AuthoredContentSearchHit ToHit(AuthoredContentDocument item) =>
        new(item.ContentId, item.Title, item.ContentKind, item.OwningDomain, item.ExperienceKey,
            item.SourcePath, item.SourceRevision, Digest(item.Content), item.Excerpt, item.Maturity, item.Visibility,
            item.SupersedesContentIds.ToArray(), item.RelatedContentIds.ToArray());

    private int DecodeContinuation(string token, string queryHash)
    {
        try
        {
            var decoded = Encoding.UTF8.GetString(Base64UrlDecode(token));
            var parts = decoded.Split('|');
            if (parts.Length != 3 ||
                !string.Equals(parts[0], _snapshotRevision, StringComparison.Ordinal) ||
                !string.Equals(parts[2], queryHash, StringComparison.Ordinal) ||
                !int.TryParse(parts[1], out var offset) || offset < 0)
                throw new ArgumentException("Continuation token does not belong to this query and source snapshot.");
            return offset;
        }
        catch (FormatException exception)
        {
            throw new ArgumentException("Continuation token is malformed.", nameof(token), exception);
        }
    }

    private string EncodeContinuation(int offset, string queryHash) =>
        Base64UrlEncode(Encoding.UTF8.GetBytes($"{_snapshotRevision}|{offset}|{queryHash}"));

    private static byte[] Base64UrlDecode(string value) =>
        Convert.FromBase64String(value.Replace('-', '+').Replace('_', '/') +
            new string('=', (4 - value.Length % 4) % 4));

    private static string Base64UrlEncode(byte[] value) =>
        Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static void AppendPart(StringBuilder builder, string? value)
    {
        var part = value ?? string.Empty;
        builder.Append(part.Length).Append(':').Append(part);
    }

    private static void AppendList(StringBuilder builder, IReadOnlyList<string> values)
    {
        builder.Append(values.Count).Append(':');
        foreach (var value in values.OrderBy(item => item, StringComparer.Ordinal))
            AppendPart(builder, value);
    }

    private static string Digest(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
}
