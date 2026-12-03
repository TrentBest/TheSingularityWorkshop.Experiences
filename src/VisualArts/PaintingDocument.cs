using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.Experiences.VisualArts;

/// <summary>Editable painting state. Semantic strokes are authoritative; raster output is a derived cache.</summary>
public sealed class PaintingDocument
{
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

    public PaintingDocument(PaintingCanvas canvas)
    {
        Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
    }

    public PaintingCanvas Canvas { get; }
    public IReadOnlyList<PaintingStroke> Strokes => _strokes.AsReadOnly();
    public bool CanUndo => _strokes.Count > 0;
    public bool CanRedo => _redo.Count > 0;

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

    public bool Undo()
    {
        if (_strokes.Count == 0) return false;
        var index = _strokes.Count - 1;
        _redo.Push(_strokes[index]);
        _strokes.RemoveAt(index);
        return true;
    }

    public bool Redo()
    {
        if (_redo.Count == 0) return false;
        _strokes.Add(_redo.Pop());
        return true;
    }

    /// <summary>Serializes authored canvas and ordered semantic strokes, excluding host/GPU state.</summary>
    public string ToCanonicalJson()
    {
        var data = new PaintingDocumentData(CurrentSchemaVersion, Canvas, _strokes.ToArray());
        return JsonSerializer.Serialize(data, JsonOptions);
    }

    /// <summary>Parses a document and rejects unsupported schemas or invalid stroke ownership.</summary>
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

    public sealed record PaintingDocumentData(int SchemaVersion, PaintingCanvas Canvas, IReadOnlyList<PaintingStroke> Strokes);
}
