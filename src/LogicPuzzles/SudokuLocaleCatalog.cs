using System.Collections.ObjectModel;
using System.Text.Json;

namespace TheSingularityWorkshop.Experiences.LogicPuzzles;

/// <summary>
/// Immutable, renderer-independent language catalogue for the Sudoku experience.
/// Locale strings describe interface language; numeral alphabets remain independent theme data.
/// </summary>
public sealed class SudokuLocaleCatalog
{
    private const string ResourceName =
        "TheSingularityWorkshop.Experiences.LogicPuzzles.sudoku-locales.json";

    private readonly IReadOnlyDictionary<string, SudokuLocaleDefinition> _byId;

    private SudokuLocaleCatalog(
        string defaultLocaleId,
        IReadOnlyList<SudokuLocaleDefinition> locales,
        IReadOnlyDictionary<string, SudokuLocaleDefinition> byId)
    {
        DefaultLocaleId = defaultLocaleId;
        Locales = locales;
        _byId = byId;
    }

    public string DefaultLocaleId { get; }
    public IReadOnlyList<SudokuLocaleDefinition> Locales { get; }

    /// <summary>Loads the canonical locale catalogue embedded from Experiences data.</summary>
    public static SudokuLocaleCatalog LoadDefault()
    {
        var assembly = typeof(SudokuLocaleCatalog).Assembly;
        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException(
                $"The canonical Sudoku locale resource '{ResourceName}' was not embedded.");
        return Load(stream);
    }

    /// <summary>Loads and validates a locale catalogue stream.</summary>
    public static SudokuLocaleCatalog Load(Stream source)
    {
        ArgumentNullException.ThrowIfNull(source);
        using var document = JsonDocument.Parse(source);
        var root = document.RootElement;
        var schemaVersion = RequiredString(root, "schemaVersion");
        if (!string.Equals(schemaVersion, "sudoku-locales/1", StringComparison.Ordinal))
            throw new InvalidDataException($"Unsupported Sudoku locale schema '{schemaVersion}'.");

        var defaultLocaleId = RequiredString(root, "defaultLocale");
        if (!root.TryGetProperty("locales", out var localeArray) ||
            localeArray.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("Sudoku locale property 'locales' must be an array.");

        var locales = new List<SudokuLocaleDefinition>();
        var byId = new Dictionary<string, SudokuLocaleDefinition>(StringComparer.Ordinal);
        foreach (var item in localeArray.EnumerateArray())
        {
            var id = RequiredString(item, "id");
            var nativeName = RequiredString(item, "nativeName");
            if (!item.TryGetProperty("strings", out var stringsElement) ||
                stringsElement.ValueKind != JsonValueKind.Object)
                throw new InvalidDataException($"Locale '{id}' must define a strings object.");

            var strings = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in stringsElement.EnumerateObject())
            {
                if (string.IsNullOrWhiteSpace(property.Name) ||
                    property.Value.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(property.Value.GetString()))
                    throw new InvalidDataException(
                        $"Locale '{id}' contains an invalid translation for '{property.Name}'.");
                if (!strings.TryAdd(property.Name, property.Value.GetString()!))
                    throw new InvalidDataException(
                        $"Locale '{id}' contains duplicate translation key '{property.Name}'.");
            }

            var definition = new SudokuLocaleDefinition(
                id,
                nativeName,
                new ReadOnlyDictionary<string, string>(strings));
            if (!byId.TryAdd(id, definition))
                throw new InvalidDataException($"Duplicate Sudoku locale id '{id}'.");
            locales.Add(definition);
        }

        if (locales.Count == 0 || !byId.ContainsKey(defaultLocaleId))
            throw new InvalidDataException("The Sudoku locale catalogue requires a valid default locale.");

        return new SudokuLocaleCatalog(
            defaultLocaleId,
            locales.AsReadOnly(),
            new ReadOnlyDictionary<string, SudokuLocaleDefinition>(byId));
    }

    /// <summary>Returns a localized label, falling back to the default language and then the key.</summary>
    public string Translate(string localeId, string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        if (_byId.TryGetValue(localeId, out var locale) &&
            locale.Strings.TryGetValue(key, out var translated))
            return translated;

        return _byId[DefaultLocaleId].Strings.TryGetValue(key, out var fallback)
            ? fallback
            : key;
    }

    private static string RequiredString(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.String &&
        !string.IsNullOrWhiteSpace(value.GetString())
            ? value.GetString()!
            : throw new InvalidDataException(
                $"Sudoku locale catalogue property '{name}' must be a non-empty string.");
}

/// <summary>A language choice and its immutable translation dictionary.</summary>
public sealed record SudokuLocaleDefinition(
    string Id,
    string NativeName,
    IReadOnlyDictionary<string, string> Strings);
