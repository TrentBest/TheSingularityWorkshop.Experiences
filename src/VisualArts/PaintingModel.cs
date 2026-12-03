using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.Experiences.VisualArts;

/// <summary>A stable authored 2D canvas, independent of its host presentation transform.</summary>
public sealed record PaintingCanvas
{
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

    public string CanvasId { get; }
    public int Width { get; }
    public int Height { get; }
}

/// <summary>A deterministic brush parameter snapshot. Color channels are sRGB bytes.</summary>
public sealed record PaintingBrush
{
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

    public string ToolId { get; }
    public double RadiusPixels { get; }
    public byte Red { get; }
    public byte Green { get; }
    public byte Blue { get; }
    public byte Alpha { get; }
    public double Opacity { get; }
    public double DefaultPressure { get; }

    /// <summary>Uses observed pressure when supplied; otherwise applies the declared deterministic fallback.</summary>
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

    public long Sequence { get; }
    public double X { get; }
    public double Y { get; }
    public double Pressure { get; }
}

/// <summary>A completed editable stroke, retaining its original samples and brush settings.</summary>
public sealed record PaintingStroke
{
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

    public string StrokeId { get; }
    public string CanvasId { get; }
    public PaintingBrush Brush { get; }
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

    public PaintingStrokeBuilder(string strokeId, string canvasId, PaintingBrush brush)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(strokeId);
        ArgumentException.ThrowIfNullOrWhiteSpace(canvasId);
        ArgumentNullException.ThrowIfNull(brush);
        _strokeId = strokeId;
        _canvasId = canvasId;
        _brush = brush;
    }

    public void AddSample(double normalizedX, double normalizedY, double? observedPressure = null)
    {
        EnsureActive();
        _samples.Add(new PaintingSample(_samples.Count, normalizedX, normalizedY, _brush.ResolvePressure(observedPressure)));
    }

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
