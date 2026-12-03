using TheSingularityWorkshop.Experiences.VisualArts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.VisualArts.Tests;

public sealed class PaintingDocumentTests
{
    private static PaintingBrush Brush(double defaultPressure = 0.4) =>
        new("brush.round.basic", 8, 24, 80, 160, 255, 0.75, defaultPressure);

    private static PaintingStroke Stroke(string id, string canvasId = "canvas.main")
    {
        var capture = new PaintingStrokeBuilder(id, canvasId, Brush());
        capture.AddSample(0.1, 0.2);
        capture.AddSample(0.8, 0.9, 0.9);
        return capture.Complete();
    }

    [Fact]
    public void CapturesNormalizedSamplesInDeterministicOrderAndUsesDeclaredPressureFallback()
    {
        var capture = new PaintingStrokeBuilder("stroke.1", "canvas.main", Brush(0.35));
        capture.AddSample(0.25, 0.5);
        capture.AddSample(0.75, 0.5, 0.8);

        var stroke = capture.Complete();

        Assert.Equal(2, stroke.Samples.Count);
        Assert.Equal(0, stroke.Samples[0].Sequence);
        Assert.Equal(1, stroke.Samples[1].Sequence);
        Assert.Equal(0.35, stroke.Samples[0].Pressure);
        Assert.Equal(0.8, stroke.Samples[1].Pressure);
    }

    [Theory]
    [InlineData(-0.01, 0.5)]
    [InlineData(1.01, 0.5)]
    [InlineData(0.5, double.NaN)]
    public void RejectsSamplesOutsideNormalizedCanvas(double x, double y)
    {
        var capture = new PaintingStrokeBuilder("stroke.invalid", "canvas.main", Brush());
        Assert.Throws<ArgumentOutOfRangeException>(() => capture.AddSample(x, y));
    }

    [Fact]
    public void CancelledCaptureCannotBecomeAnAuthoredStroke()
    {
        var capture = new PaintingStrokeBuilder("stroke.cancelled", "canvas.main", Brush());
        capture.AddSample(0.5, 0.5);
        capture.Cancel();

        Assert.Throws<InvalidOperationException>(() => capture.Complete());
        Assert.Throws<InvalidOperationException>(() => capture.AddSample(0.6, 0.6));
    }

    [Fact]
    public void DocumentSupportsUndoRedoAndNewEditsClearRedoHistory()
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.main", 1024, 1024));
        var first = Stroke("stroke.1");
        var second = Stroke("stroke.2");

        document.AddStroke(first);
        document.AddStroke(second);
        Assert.True(document.Undo());
        Assert.Single(document.Strokes);
        Assert.True(document.CanRedo);

        Assert.True(document.Redo());
        Assert.Equal(2, document.Strokes.Count);
        Assert.True(document.Undo());
        document.AddStroke(Stroke("stroke.3"));

        Assert.False(document.CanRedo);
        Assert.Equal(new[] { "stroke.1", "stroke.3" }, document.Strokes.Select(stroke => stroke.StrokeId));
    }

    [Fact]
    public void SaveAndReopenPreservesCanvasBrushAndSemanticSamples()
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.main", 1920, 1080));
        document.AddStroke(Stroke("stroke.1"));

        var json = document.ToCanonicalJson();
        var reopened = PaintingDocument.Parse(json);

        Assert.Equal(json, reopened.ToCanonicalJson());
        Assert.Equal(1920, reopened.Canvas.Width);
        Assert.Equal(1080, reopened.Canvas.Height);
        Assert.Equal("brush.round.basic", reopened.Strokes[0].Brush.ToolId);
        Assert.Equal(document.Strokes[0].Samples, reopened.Strokes[0].Samples);
    }

    [Fact]
    public void RejectsStrokeFromAnotherCanvasAndDuplicateStrokeIdentity()
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.main", 256, 256));
        document.AddStroke(Stroke("stroke.1"));

        Assert.Throws<ArgumentException>(() => document.AddStroke(Stroke("stroke.other", "canvas.other")));
        Assert.Throws<ArgumentException>(() => document.AddStroke(Stroke("stroke.1")));
    }

    [Fact]
    public void BrushRejectsNonFiniteOrOutOfRangeParameters()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaintingBrush("brush", double.NaN, 0, 0, 0, 255, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PaintingBrush("brush", 1, 0, 0, 0, 255, 1.1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Brush().ResolvePressure(double.PositiveInfinity));
    }
}
