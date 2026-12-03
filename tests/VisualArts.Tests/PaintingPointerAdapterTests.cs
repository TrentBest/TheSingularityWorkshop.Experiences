using TheSingularityWorkshop.Experiences.VisualArts;
using Xunit;

namespace TheSingularityWorkshop.Experiences.VisualArts.Tests;

public sealed class PaintingPointerAdapterTests
{
    private static PaintingBrush Brush(double defaultPressure = 0.3) =>
        new("brush.round.basic", 4, 20, 40, 60, 255, 0.8, defaultPressure);

    [Fact]
    public void PointerPointsBecomeNormalizedSemanticSamplesAndCommitOnCompletion()
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.pointer", 100, 50));
        var session = new PaintingPointerAdapter().BeginStroke(document, "stroke.pointer.1", Brush());

        session.AddPoint(0, 0);
        session.AddPoint(99, 49, 0.9);
        var stroke = session.Complete();

        Assert.Single(document.Strokes);
        Assert.Same(stroke, document.Strokes[0]);
        Assert.Equal(0, stroke.Samples[0].X);
        Assert.Equal(0, stroke.Samples[0].Y);
        Assert.Equal(0.3, stroke.Samples[0].Pressure);
        Assert.Equal(1, stroke.Samples[1].X);
        Assert.Equal(1, stroke.Samples[1].Y);
        Assert.Equal(0.9, stroke.Samples[1].Pressure);
    }

    [Fact]
    public void CancelledPointerSessionDoesNotMutateTheDocument()
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.pointer", 20, 20));
        var session = new PaintingPointerAdapter().BeginStroke(document, "stroke.cancelled", Brush());
        session.AddPoint(10, 10);

        session.Cancel();

        Assert.Empty(document.Strokes);
        Assert.Throws<InvalidOperationException>(() => session.Complete());
        Assert.Throws<InvalidOperationException>(() => session.AddPoint(11, 11));
    }

    [Theory]
    [InlineData(-0.1, 0)]
    [InlineData(20.1, 0)]
    [InlineData(0, -0.1)]
    [InlineData(0, 20.1)]
    [InlineData(double.NaN, 0)]
    public void RejectsPointerCoordinatesOutsideCanvas(double x, double y)
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.pointer", 21, 21));
        var session = new PaintingPointerAdapter().BeginStroke(document, "stroke.bounds", Brush());

        Assert.Throws<ArgumentOutOfRangeException>(() => session.AddPoint(x, y));
        session.Cancel();
    }

    [Fact]
    public void SinglePixelCanvasHasAWellDefinedNormalizedCoordinate()
    {
        var document = new PaintingDocument(new PaintingCanvas("canvas.single", 1, 1));
        var session = new PaintingPointerAdapter().BeginStroke(document, "stroke.single", Brush());

        session.AddPoint(0, 0);
        var stroke = session.Complete();

        Assert.Equal(0, stroke.Samples[0].X);
        Assert.Equal(0, stroke.Samples[0].Y);
    }
}
