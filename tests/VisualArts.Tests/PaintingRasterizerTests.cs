using TheSingularityWorkshop.Experiences.VisualArts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.VisualArts.Tests;

public sealed class PaintingRasterizerTests
{
    [Fact]
    public void RasterizesAStrokeIntoTransparentRgbaCanvas()
    {
        var canvas = new PaintingCanvas("canvas.main", 32, 16);
        var brush = new PaintingBrush("brush.round.basic", 3, 220, 30, 10, 255, 1, 1);
        var capture = new PaintingStrokeBuilder("stroke.1", canvas.CanvasId, brush);
        capture.AddSample(0.5, 0.5, 1);
        var stroke = capture.Complete();

        var image = PaintingRasterizer.Rasterize(canvas, [stroke]);

        Assert.Equal(32, image.Width);
        Assert.Equal(16, image.Height);
        Assert.Equal((byte)220, image.PixelAt(16, 8).Red);
        Assert.Equal((byte)30, image.PixelAt(16, 8).Green);
        Assert.Equal((byte)10, image.PixelAt(16, 8).Blue);
        Assert.Equal((byte)255, image.PixelAt(16, 8).Alpha);
        Assert.Equal((byte)0, image.PixelAt(0, 0).Alpha);
    }

    [Fact]
    public void InterpolatesBetweenSparseSamplesWithoutLeavingPixelGaps()
    {
        var canvas = new PaintingCanvas("canvas.main", 64, 8);
        var brush = new PaintingBrush("brush.line", 1, 255, 255, 255, 255, 1, 1);
        var capture = new PaintingStrokeBuilder("stroke.line", canvas.CanvasId, brush);
        capture.AddSample(0.05, 0.5, 1);
        capture.AddSample(0.95, 0.5, 1);

        var image = PaintingRasterizer.Rasterize(canvas, [capture.Complete()]);

        for (var x = 3; x < 61; x++)
            Assert.True(image.PixelAt(x, 4).Alpha > 0, $"Expected continuous paint at x={x}.");
    }

    [Fact]
    public void RasterizationIsRepeatableAndReturnsDefensivePixelBuffers()
    {
        var canvas = new PaintingCanvas("canvas.main", 24, 24);
        var capture = new PaintingStrokeBuilder("stroke.1", canvas.CanvasId,
            new PaintingBrush("brush", 4, 10, 90, 180, 255, 0.6, 0.5));
        capture.AddSample(0.2, 0.2);
        capture.AddSample(0.8, 0.8, 0.9);
        var strokes = new[] { capture.Complete() };

        var first = PaintingRasterizer.Rasterize(canvas, strokes);
        var second = PaintingRasterizer.Rasterize(canvas, strokes);
        var pixels = first.CopyPixels();
        pixels[0] = 255;

        Assert.Equal(second.CopyPixels(), first.CopyPixels());
        Assert.NotEqual((byte)255, first.CopyPixels()[0]);
    }

    [Fact]
    public void RejectsStrokesTargetingAnotherCanvas()
    {
        var canvas = new PaintingCanvas("canvas.main", 16, 16);
        var capture = new PaintingStrokeBuilder("stroke.1", "canvas.other",
            new PaintingBrush("brush", 2, 0, 0, 0, 255, 1, 1));
        capture.AddSample(0.5, 0.5);

        Assert.Throws<ArgumentException>(() => PaintingRasterizer.Rasterize(canvas, [capture.Complete()]));
    }
}
