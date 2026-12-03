using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.Experiences.VisualArts;

/// <summary>Editable painting state. Semantic strokes are authoritative; raster output is a derived cache.</summary>
public sealed class PaintingDocument
{
    /// <summary>Gets the current serialized painting document schema version.</summary>
    public const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    private readonly List<PaintingStroke> _strokes = [];
    private readonly Stack<PaintingStroke> _redo = [];

    /// <summary>Creates an empty editable document for one authored canvas.</summary>
    public PaintingDocument(PaintingCanvas canvas)
    {
        Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
    }

    /// <summary>Gets the stable canvas definition.</summary>
    public PaintingCanvas Canvas { get; }
    /// <summary>Gets the current ordered editable strokes.</summary>
    public IReadOnlyList<PaintingStroke> Strokes => _strokes.AsReadOnly();
    /// <summary>Gets whether an authored stroke can be undone.</summary>
    public bool CanUndo => _strokes.Count > 0;
    /// <summary>Gets whether an undone stroke can be restored.</summary>
    public bool CanRedo => _redo.Count > 0;

    /// <summary>Adds a completed stroke and clears the redo branch.</summary>
    public void AddStroke(PaintingStroke stroke)
    {
        ArgumentNullException.ThrowIfNull(stroke);
        if (!string.Equals(stroke.CanvasId, Canvas.CanvasId, StringComparison.Ordinal))
            throw new ArgumentException("Stroke belongs to a different canvas.", nameof(stroke));
        if (_strokes.Any(existing => string.Equals(existing.StrokeId, stroke.StrokeId, StringComparison.Ordinal)) ||
            _redo.Any(existing => string.Equals(existing.StrokeId, stroke.StrokeId, StringComparison.Ordinal)))
            throw new ArgumentException("Stroke identity must be unique within the document history.", nameof(stroke));

        _strokes.Add(stroke);
        _redo.Clear();
    }

    /// <summary>Undoes the latest stroke; returns false when the document is empty.</summary>
    public bool Undo()
    {
        if (_strokes.Count == 0) return false;
        var index = _strokes.Count - 1;
        _redo.Push(_strokes[index]);
        _strokes.RemoveAt(index);
        return true;
    }

    /// <summary>Restores the latest undone stroke; returns false when no redo is available.</summary>
    public bool Redo()
    {
        if (_redo.Count == 0) return false;
        _strokes.Add(_redo.Pop());
        return true;
    }

    /// <summary>Serializes authored canvas and ordered semantic strokes, excluding host/GPU state.</summary>
    /// <summary>Serializes the authored document to deterministic compact JSON.</summary>
    public string ToCanonicalJson()
    {
        var data = new PaintingDocumentData(CurrentSchemaVersion, Canvas, _strokes.ToArray());
        return JsonSerializer.Serialize(data, JsonOptions);
    }

    /// <summary>Parses a document and rejects unsupported schemas or invalid stroke ownership.</summary>
    /// <summary>Parses and validates a serialized painting document.</summary>
    /// <param name="json">Serialized document JSON.</param>
    /// <returns>The validated editable document.</returns>
    public static PaintingDocument Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var data = JsonSerializer.Deserialize<PaintingDocumentData>(json, JsonOptions)
            ?? throw new JsonException("The painting document was empty.");
        if (data.Canvas is null || data.Strokes is null)
            throw new JsonException("A painting document must contain a canvas and a stroke list.");
        if (data.SchemaVersion != CurrentSchemaVersion)
            throw new InvalidOperationException($"Unsupported painting document schema version: {data.SchemaVersion}.");
        var document = new PaintingDocument(data.Canvas);
        foreach (var stroke in data.Strokes)
            document.AddStroke(stroke);
        return document;
    }

    private sealed class PaintingDocumentData
    {
        [JsonConstructor]
        public PaintingDocumentData(int schemaVersion, PaintingCanvas canvas, IReadOnlyList<PaintingStroke> strokes)
        {
            SchemaVersion = schemaVersion;
            Canvas = canvas;
            Strokes = strokes;
        }

        public int SchemaVersion { get; }
        public PaintingCanvas Canvas { get; }
        public IReadOnlyList<PaintingStroke> Strokes { get; }
    }
}
