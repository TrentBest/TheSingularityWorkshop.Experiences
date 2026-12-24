using System.Numerics;
using Xunit;
using TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;
using TheSingularityWorkshop.Renderer;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration.Tests;

public sealed class ModelRailwayObserverDetailSelectorTests
{
    [Theory]
    [InlineData(1.0, "near", RendererRepresentation.Near, 10)]
    [InlineData(2.14, "near", RendererRepresentation.Near, 10)]
    [InlineData(2.3, "mid", RendererRepresentation.Distant, 4)]
    [InlineData(2.75, "mid", RendererRepresentation.Distant, 4)]
    [InlineData(3.0, "far", RendererRepresentation.Aggregate, 1)]
    [InlineData(20.0, "far", RendererRepresentation.Aggregate, 1)]
    public void Select_UsesRendererObserverDistancePolicy(
        double distance,
        string expectedTier,
        RendererRepresentation expectedRepresentation,
        double expectedCadence)
    {
        var result = ModelRailwayObserverDetailSelector.Select(
            Vector3.Zero, new Vector3((float)distance, 0, 0));

        Assert.Equal(distance, result.DistanceMetres, precision: 5);
        Assert.Equal(expectedTier, result.DetailTier);
        Assert.Equal(expectedRepresentation, result.RendererRepresentation);
        Assert.Equal(expectedCadence, result.UpdatesPerSecond);
    }

    [Fact]
    public void Select_RejectsNonFiniteObserverPosition()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ModelRailwayObserverDetailSelector.Select(
                new Vector3(float.NaN, 0, 0), Vector3.Zero));
    }

    [Fact]
    public void Select_RejectsNonFiniteSubjectPosition()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ModelRailwayObserverDetailSelector.Select(
                Vector3.Zero, new Vector3(0, float.PositiveInfinity, 0)));
    }
}
