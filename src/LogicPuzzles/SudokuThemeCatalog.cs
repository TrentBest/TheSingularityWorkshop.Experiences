using System.Reflection;
using System.Text.Json;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>
/// A validated, presentation-neutral theme collection for a nine-symbol logic puzzle.
/// Theme metadata is authored in the Experiences catalogue and loaded by C#; hosts do not
/// maintain a parallel browser-side catalogue.
/// </summary>
public sealed class SudokuThemeCatalog
{
    private const string ResourceName =
        "TheSingularityWorkshop.Experiences.LogicPuzzles.seasonal-skins.json";

    private SudokuThemeCatalog(
        string schemaVersion,
        string defaultSelection,
        IReadOnlyList<SudokuThemeCategory> categories,
        IReadOnlyDictionary<string, SudokuThemeDefinition> themes)
    {
        SchemaVersion = schemaVersion;
        DefaultSelection = defaultSelection;
        Categories = categories;
        Themes = themes;
    }

    public string SchemaVersion { get; }
    public string DefaultSelection { get; }
    public IReadOnlyList<SudokuThemeCategory> Categories { get; }
    public IReadOnlyDictionary<string, SudokuThemeDefinition> Themes { get; }

    /// <summary>Loads and validates the canonical catalogue embedded from Experiences data.</summary>
    public static SudokuThemeCatalog LoadDefault()
    {
        var assembly = typeof(SudokuThemeCatalog).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException(
                $"The canonical Sudoku theme resource '{ResourceName}' was not embedded.");
        return Load(stream);
    }

    /// <summary>Loads and validates a theme catalogue stream.</summary>
    public static SudokuThemeCatalog Load(Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var document = JsonDocument.Parse(source);
        var root = document.RootElement;

        var schemaVersion = RequiredString(root, "schemaVersion");
        if (!string.Equals(schemaVersion, "logic-puzzle-theme-catalog/2", StringComparison.Ordinal))
            throw new InvalidDataException($"Unsupported Sudoku theme schema '{schemaVersion}'.");

        var defaultSelection = RequiredString(root, "defaultSelection");
        var themes = new Dictionary<string, SudokuThemeDefinition>(StringComparer.Ordinal);
        foreach (var item in RequiredArray(root, "skins").EnumerateArray())
        {
            var id = RequiredString(item, "id");
            var symbols = RequiredArray(item, "symbols").EnumerateArray()
                .Select(value => value.GetString() ?? throw new InvalidDataException(
                    $"Theme '{id}' contains a non-string symbol."))
                .ToArray();

            if (symbols.Length != 9 || symbols.Any(string.IsNullOrWhiteSpace) ||
                symbols.Distinct(StringComparer.Ordinal).Count() != 9)
                throw new InvalidDataException(
                    $"Theme '{id}' must define exactly nine distinct, non-empty symbols.");

            var theme = new SudokuThemeDefinition(
                id,
                RequiredString(item, "name"),
                OptionalString(item, "category"),
                OptionalString(item, "description"),
                OptionalString(item, "tradition"),
                OptionalString(item, "accent"),
                symbols,
                OptionalString(item, "holiday"),
                ParseDate(item, id));
            if (!themes.TryAdd(id, theme))
                throw new InvalidDataException($"Duplicate Sudoku theme id '{id}'.");
        }

        var categories = new List<SudokuThemeCategory>();
        var categoryIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in RequiredArray(root, "categories").EnumerateArray())
        {
            var id = RequiredString(item, "id");
            if (!categoryIds.Add(id))
                throw new InvalidDataException($"Duplicate Sudoku theme category id '{id}'.");

            var themeIds = RequiredArray(item, "ids").EnumerateArray()
                .Select(value => value.GetString() ?? throw new InvalidDataException(
                    $"Category '{id}' contains a non-string theme id."))
                .ToArray();
            foreach (var themeId in themeIds)
                if (!themes.ContainsKey(themeId))
                    throw new InvalidDataException(
                        $"Category '{id}' references missing theme '{themeId}'.");

            categories.Add(new SudokuThemeCategory(id, RequiredString(item, "name"), themeIds));
        }

        if (categories.Count == 0 || themes.Count == 0)
            throw new InvalidDataException("The Sudoku theme catalogue cannot be empty.");

        if (!string.Equals(defaultSelection, "nearest-upcoming-holiday", StringComparison.Ordinal) &&
            !themes.ContainsKey(defaultSelection))
            throw new InvalidDataException(
                $"The default Sudoku theme selection '{defaultSelection}' is not a supported policy or theme id.");

        if (string.Equals(defaultSelection, "nearest-upcoming-holiday", StringComparison.Ordinal) &&
            !themes.Values.Any(theme => theme.Holiday is not null && theme.Date is not null) &&
            !themes.ContainsKey("evergreen"))
            throw new InvalidDataException(
                "The nearest-holiday selection policy requires a dated holiday or an evergreen fallback.");

        return new SudokuThemeCatalog(
            schemaVersion,
            defaultSelection,
            categories.AsReadOnly(),
            new System.Collections.ObjectModel.ReadOnlyDictionary<string, SudokuThemeDefinition>(themes));
    }

    private static SudokuThemeDate? ParseDate(JsonElement item, string themeId)
    {
        if (!item.TryGetProperty("date", out var value) || value.ValueKind == JsonValueKind.Null)
            return null;

        if (value.ValueKind == JsonValueKind.Array)
        {
            var parts = value.EnumerateArray().ToArray();
            if (parts.Length != 2 || !parts[0].TryGetInt32(out var zeroBasedMonth) ||
                !parts[1].TryGetInt32(out var day) || zeroBasedMonth is < 0 or > 11 ||
                day is < 1 or > 31)
                throw new InvalidDataException($"Theme '{themeId}' has an invalid fixed calendar date.");

            var month = zeroBasedMonth + 1;
            if (day > DateTime.DaysInMonth(2000, month))
                throw new InvalidDataException($"Theme '{themeId}' has an impossible fixed calendar date.");

            return new SudokuThemeDate(SudokuThemeDateKind.Fixed, month, day);
        }

        if (value.ValueKind == JsonValueKind.String)
        {
            var kind = value.GetString() switch
            {
                "spring-equinox" => SudokuThemeDateKind.SpringEquinox,
                "summer-solstice" => SudokuThemeDateKind.SummerSolstice,
                "autumn-equinox" => SudokuThemeDateKind.AutumnEquinox,
                "winter-solstice" => SudokuThemeDateKind.WinterSolstice,
                "thanksgiving" => SudokuThemeDateKind.UsThanksgiving,
                _ => throw new InvalidDataException(
                    $"Theme '{themeId}' has an unsupported calendar date rule.")
            };
            return new SudokuThemeDate(kind);
        }

        throw new InvalidDataException($"Theme '{themeId}' has an invalid calendar date rule.");
    }

    private static JsonElement RequiredArray(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"Sudoku theme catalogue property '{name}' must be an array.");
        return value;
    }

    private static string RequiredString(JsonElement parent, string name) =>
        OptionalString(parent, name) is { Length: > 0 } value
            ? value
            : throw new InvalidDataException(
                $"Sudoku theme catalogue property '{name}' must be a non-empty string.");

    private static string? OptionalString(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}

/// <summary>A browseable category in the canonical Sudoku theme catalogue.</summary>
public sealed record SudokuThemeCategory(
    string Id,
    string Name,
    IReadOnlyList<string> ThemeIds);

/// <summary>
/// Theme metadata and its nine display symbols. Numeric Sudoku symbols remain the
/// domain identity; this record only maps those identities to presentation glyphs.
/// </summary>
public sealed record SudokuThemeDefinition(
    string Id,
    string Name,
    string? Category,
    string? Description,
    string? Tradition,
    string? Accent,
    IReadOnlyList<string> Symbols,
    string? Holiday,
    SudokuThemeDate? Date);

/// <summary>Supported date rules in the canonical seasonal theme catalogue.</summary>
public enum SudokuThemeDateKind
{
    Fixed,
    SpringEquinox,
    SummerSolstice,
    AutumnEquinox,
    WinterSolstice,
    UsThanksgiving
}

/// <summary>
/// A calendar rule for a seasonal theme. Fixed dates use one-based month numbers.
/// February 29 is valid and recurs on the next leap year.
/// </summary>
public sealed record SudokuThemeDate(
    SudokuThemeDateKind Kind,
    int Month = 0,
    int Day = 0);
