namespace TheSingularityWorkshop.Experiences.VisualArts;

/// <summary>An immutable CPU reference raster in RGBA8 sRGB format.</summary>
/// <remarks>The byte buffer is presentation output, not the authoritative editable painting document.</remarks>
public sealed class PaintingRasterImage
{
    private readonly byte[] _pixels;

    internal PaintingRasterImage(int width, int height, byte[] pixels)
    {
        Width = width;
        Height = height;
        _pixels = (byte[])pixels.Clone();
    }

    /// <summary>Gets the raster width in pixels.</summary>
    public int Width { get; }
    /// <summary>Gets the raster height in pixels.</summary>
    public int Height { get; }
    /// <summary>Returns a defensive copy of the RGBA8 sRGB pixel buffer.</summary>
    public byte[] CopyPixels() => (byte[])_pixels.Clone();

    /// <summary>Gets one RGBA8 pixel by integer raster coordinate.</summary>
    public (byte Red, byte Green, byte Blue, byte Alpha) PixelAt(int x, int y)
    {
        if ((uint)x >= (uint)Width) throw new ArgumentOutOfRangeException(nameof(x));
        if ((uint)y >= (uint)Height) throw new ArgumentOutOfRangeException(nameof(y));
        var offset = checked((y * Width + x) * 4);
        return (_pixels[offset], _pixels[offset + 1], _pixels[offset + 2], _pixels[offset + 3]);
    }
}

/// <summary>Deterministic CPU reference brush kernel for the first Painter's Studio slice.</summary>
/// <remarks>
/// This is an intentionally simple artistic approximation: circular stamps connected by
/// deterministic linear interpolation, with source-over alpha compositing in sRGB byte space.
/// It is not a bristle, wet-pigment, fluid, or physically based paint simulation.
/// </remarks>
public static class PaintingRasterizer
{
    /// <summary>Rasterizes ordered semantic strokes using the documented CPU reference brush kernel.</summary>
    /// <param name="canvas">The authored canvas definition.</param>
    /// <param name="strokes">Ordered strokes targeting that canvas.</param>
    /// <returns>A new immutable RGBA8 sRGB presentation image.</returns>
    public static PaintingRasterImage Rasterize(PaintingCanvas canvas, IEnumerable<PaintingStroke> strokes)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(strokes);
        var pixels = new byte[checked(canvas.Width * canvas.Height * 4)];

        foreach (var stroke in strokes)
        {
            ArgumentNullException.ThrowIfNull(stroke);
            if (!string.Equals(stroke.CanvasId, canvas.CanvasId, StringComparison.Ordinal))
                throw new ArgumentException("Every stroke must target the rasterized canvas.", nameof(strokes));

            var brush = stroke.Brush;
            var samples = stroke.Samples;
            var first = samples[0];
            Stamp(canvas, pixels, brush, first.X * (canvas.Width - 1), first.Y * (canvas.Height - 1), first.Pressure);

            for (var index = 1; index < samples.Count; index++)
            {
                var previous = samples[index - 1];
                var current = samples[index];
                var x0 = previous.X * (canvas.Width - 1);
                var y0 = previous.Y * (canvas.Height - 1);
                var x1 = current.X * (canvas.Width - 1);
                var y1 = current.Y * (canvas.Height - 1);
                var distanceInPixels = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
                var steps = Math.Max(1, (int)Math.Ceiling(distanceInPixels));

                for (var step = 1; step <= steps; step++)
                {
                    var amount = (double)step / steps;
                    var x = x0 + ((x1 - x0) * amount);
                    var y = y0 + ((y1 - y0) * amount);
                    var pressure = previous.Pressure + ((current.Pressure - previous.Pressure) * amount);
                    Stamp(canvas, pixels, brush, x, y, pressure);
                }
            }
        }

        return new PaintingRasterImage(canvas.Width, canvas.Height, pixels);
    }

    private static void Stamp(PaintingCanvas canvas, byte[] pixels, PaintingBrush brush,
        double centerX, double centerY, double pressure)
    {
        if (pressure <= 0 || brush.Opacity <= 0 || brush.Alpha == 0) return;

        var radius = Math.Max(0.5, brush.RadiusPixels * pressure);
        var radiusSquared = radius * radius;
        var minimumX = Math.Max(0, (int)Math.Floor(centerX - radius));
        var maximumX = Math.Min(canvas.Width - 1, (int)Math.Ceiling(centerX + radius));
        var minimumY = Math.Max(0, (int)Math.Floor(centerY - radius));
        var maximumY = Math.Min(canvas.Height - 1, (int)Math.Ceiling(centerY + radius));
        var sourceAlpha = (byte)Math.Clamp(
            (int)Math.Round(brush.Alpha * brush.Opacity * pressure, MidpointRounding.AwayFromZero), 0, 255);
        if (sourceAlpha == 0) return;

        for (var y = minimumY; y <= maximumY; y++)
        for (var x = minimumX; x <= maximumX; x++)
        {
            var dx = (x + 0.5) - centerX;
            var dy = (y + 0.5) - centerY;
            if ((dx * dx) + (dy * dy) > radiusSquared) continue;

            var offset = checked((y * canvas.Width + x) * 4);
            BlendSourceOver(pixels, offset, brush.Red, brush.Green, brush.Blue, sourceAlpha);
        }
    }

    private static void BlendSourceOver(byte[] destination, int offset,
        byte red, byte green, byte blue, byte sourceAlpha)
    {
        var destinationAlpha = destination[offset + 3];
        var inverseSourceAlpha = 255 - sourceAlpha;
        var alphaNumerator = (sourceAlpha * 255) + (destinationAlpha * inverseSourceAlpha);
        if (alphaNumerator == 0) return;

        destination[offset] = BlendChannel(red, destination[offset], destinationAlpha,
            sourceAlpha, inverseSourceAlpha, alphaNumerator);
        destination[offset + 1] = BlendChannel(green, destination[offset + 1], destinationAlpha,
            sourceAlpha, inverseSourceAlpha, alphaNumerator);
        destination[offset + 2] = BlendChannel(blue, destination[offset + 2], destinationAlpha,
            sourceAlpha, inverseSourceAlpha, alphaNumerator);
        destination[offset + 3] = (byte)((alphaNumerator + 127) / 255);
    }

    private static byte BlendChannel(byte source, byte destination, int destinationAlpha,
        int sourceAlpha, int inverseSourceAlpha, int alphaNumerator)
    {
        var numerator = (source * sourceAlpha * 255) +
            (destination * destinationAlpha * inverseSourceAlpha);
        return (byte)((numerator + (alphaNumerator / 2)) / alphaNumerator);
    }
}
