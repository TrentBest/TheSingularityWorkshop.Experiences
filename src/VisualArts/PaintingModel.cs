using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.Experiences.VisualArts;

/// <summary>A stable authored 2D canvas, independent of its host presentation transform.</summary>
public sealed record PaintingCanvas
{
    /// <summary>Creates a validated canvas definition.</summary>
    public PaintingCanvas(string canvasId, int width, int height)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(canvasId);
        if (!string.Equals(canvasId, canvasId.Trim(), StringComparison.Ordinal) || canvasId.Any(char.IsControl))
            throw new ArgumentException("Canvas identity must be trimmed and contain no control characters.", nameof(canvasId));
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
        CanvasId = canvasId;
        Width = width;
        Height = height;
    }

    /// <summary>Gets the stable authored canvas identity.</summary>
    public string CanvasId { get; }
    /// <summary>Gets the canvas width in pixels.</summary>
    public int Width { get; }
    /// <summary>Gets the canvas height in pixels.</summary>
    public int Height { get; }
}

/// <summary>A deterministic brush parameter snapshot. Color channels are sRGB bytes.</summary>
public sealed record PaintingBrush
{
    /// <summary>Creates a validated brush parameter snapshot.</summary>
    public PaintingBrush(string toolId, double radiusPixels, byte red, byte green, byte blue, byte alpha,
        double opacity, double defaultPressure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        if (!string.Equals(toolId, toolId.Trim(), StringComparison.Ordinal) || toolId.Any(char.IsControl))
            throw new ArgumentException("Tool identity must be trimmed and contain no control characters.", nameof(toolId));
        if (!double.IsFinite(radiusPixels) || radiusPixels <= 0)
            throw new ArgumentOutOfRangeException(nameof(radiusPixels));
        if (!double.IsFinite(opacity) || opacity is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(opacity));
        if (!double.IsFinite(defaultPressure) || defaultPressure is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(defaultPressure));

        ToolId = toolId;
        RadiusPixels = radiusPixels;
        Red = red;
        Green = green;
        Blue = blue;
        Alpha = alpha;
        Opacity = opacity;
        DefaultPressure = defaultPressure;
    }

    /// <summary>Gets the stable brush tool identity.</summary>
    public string ToolId { get; }
    /// <summary>Gets the brush radius in canvas pixels.</summary>
    public double RadiusPixels { get; }
    /// <summary>Gets the sRGB red channel.</summary>
    public byte Red { get; }
    /// <summary>Gets the sRGB green channel.</summary>
    public byte Green { get; }
    /// <summary>Gets the sRGB blue channel.</summary>
    public byte Blue { get; }
    /// <summary>Gets the brush alpha channel.</summary>
    public byte Alpha { get; }
    /// <summary>Gets the brush opacity multiplier.</summary>
    public double Opacity { get; }
    /// <summary>Gets the deterministic pressure fallback.</summary>
    public double DefaultPressure { get; }

    /// <summary>Uses observed pressure when supplied; otherwise applies the declared deterministic fallback.</summary>
    /// <summary>Resolves a pressure observation or the declared fallback.</summary>
    public double ResolvePressure(double? observedPressure)
    {
        var pressure = observedPressure ?? DefaultPressure;
        if (!double.IsFinite(pressure) || pressure is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(observedPressure));
        return pressure;
    }
}

/// <summary>One authored sample in normalized canvas coordinates; sequence is canonical ordering.</summary>
public readonly record struct PaintingSample
{
    /// <summary>Creates a validated normalized sample with an explicit canonical sequence.</summary>
    public PaintingSample(long sequence, double x, double y, double pressure)
    {
        if (sequence < 0) throw new ArgumentOutOfRangeException(nameof(sequence));
        if (!double.IsFinite(x) || x is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(x));
        if (!double.IsFinite(y) || y is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(y));
        if (!double.IsFinite(pressure) || pressure is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(pressure));
        Sequence = sequence;
        X = x;
        Y = y;
        Pressure = pressure;
    }

    /// <summary>Gets the zero-based canonical sample order.</summary>
    public long Sequence { get; }
    /// <summary>Gets the normalized horizontal canvas coordinate.</summary>
    public double X { get; }
    /// <summary>Gets the normalized vertical canvas coordinate.</summary>
    public double Y { get; }
    /// <summary>Gets the normalized pressure-like value.</summary>
    public double Pressure { get; }
}

/// <summary>A completed editable stroke, retaining its original samples and brush settings.</summary>
public sealed record PaintingStroke
{
    /// <summary>Creates an immutable completed stroke and validates its sample ordering.</summary>
    public PaintingStroke(string strokeId, string canvasId, PaintingBrush brush, IReadOnlyList<PaintingSample> samples)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(strokeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(canvasId);
        ArgumentNullException.ThrowIfNull(brush);
        ArgumentNullException.ThrowIfNull(samples);
        if (!string.Equals(strokeId, strokeId.Trim(), StringComparison.Ordinal) || strokeId.Any(char.IsControl))
            throw new ArgumentException("Stroke identity must be trimmed and contain no control characters.", nameof(strokeId));
        if (samples.Count == 0) throw new ArgumentException("A completed stroke must contain at least one sample.", nameof(samples));

        var copy = samples.ToArray();
        for (var index = 0; index < copy.Length; index++)
        {
            if (copy[index].Sequence != index)
                throw new ArgumentException("Stroke sample sequences must be contiguous and start at zero.", nameof(samples));
        }

        StrokeId = strokeId;
        CanvasId = canvasId;
        Brush = brush;
        Samples = new ReadOnlyCollection<PaintingSample>(copy);
    }

    /// <summary>Gets the stable authored stroke identity.</summary>
    public string StrokeId { get; }
    /// <summary>Gets the identity of the canvas receiving this stroke.</summary>
    public string CanvasId { get; }
    /// <summary>Gets the immutable brush parameter snapshot.</summary>
    public PaintingBrush Brush { get; }
    /// <summary>Gets the immutable, ordered sample sequence.</summary>
    public IReadOnlyList<PaintingSample> Samples { get; }
}

/// <summary>Captures one stroke locally and emits semantic data only when completed.</summary>
public sealed class PaintingStrokeBuilder
{
    private readonly string _strokeId;
    private readonly string _canvasId;
    private readonly PaintingBrush _brush;
    private readonly List<PaintingSample> _samples = [];
    private bool _finished;

    /// <summary>Begins a local stroke capture with a stable identity and brush snapshot.</summary>
    public PaintingStrokeBuilder(string strokeId, string canvasId, PaintingBrush brush)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(strokeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(canvasId);
        ArgumentNullException.ThrowIfNull(brush);
        _strokeId = strokeId;
        _canvasId = canvasId;
        _brush = brush;
    }

    /// <summary>Adds a normalized sample and assigns its canonical sequence index.</summary>
    public void AddSample(double normalizedX, double normalizedY, double? observedPressure = null)
    {
        EnsureActive();
        _samples.Add(new PaintingSample(_samples.Count, normalizedX, normalizedY, _brush.ResolvePressure(observedPressure)));
    }

    /// <summary>Completes capture and returns the immutable semantic stroke.</summary>
    public PaintingStroke Complete()
    {
        EnsureActive();
        _finished = true;
        return new PaintingStroke(_strokeId, _canvasId, _brush, _samples);
    }

    /// <summary>Cancels the in-progress stroke; cancelled samples never enter an authored document.</summary>
    public void Cancel()
    {
        EnsureActive();
        _finished = true;
        _samples.Clear();
    }

    private void EnsureActive()
    {
        if (_finished) throw new InvalidOperationException("The stroke capture has already completed or been cancelled.");
    }
}
