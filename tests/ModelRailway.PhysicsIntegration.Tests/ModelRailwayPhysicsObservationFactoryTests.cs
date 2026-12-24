using TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration;
using TheSingularityWorkshop.Physics.Mechanics;
using TrainState = TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.TrainState;
using LocomotiveDefinition = TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.LocomotiveDefinition;
using Consist = TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.Consist;
using CarDefinition = TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.CarDefinition;
using ControllerCommand = TheSingularityWorkshop.Physics.Mechanics.HoElectricTrainStepper.ControllerCommand;
using Xunit;

namespace TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration.Tests;

public sealed class ModelRailwayPhysicsObservationFactoryTests
{
    private const string PhysicsSha = "11ddbb9cb73957a5997af7b74ed9c1435119585b";

    [Fact]
    public void AdvanceCallsPhysicsAndReturnsRevisionBoundReadOnlyEvidence()
    {
        var result = Advance();
        Assert.Equal("singularity.model-railway-physics-observation.v1", result.Schema);
        Assert.Equal("experiences.model-railway", result.ExperienceId);
        Assert.Equal(7, result.LayoutRevision);
        Assert.Equal("starter-ho-oval:7", result.LayoutRevisionId);
        Assert.Equal("creator-session-001", result.SessionId);
        Assert.Equal(1, result.ObservationRevision);
        Assert.Equal(PhysicsSha, result.PhysicsSourceRevision);
        Assert.Equal("physics.ho-electric-train.v1", result.PhysicsContractId);
        Assert.Equal("starter-diesel-01", result.LocomotiveId);
        Assert.Equal(new[] { "starter-boxcar-01", "starter-caboose-01" }, result.ConsistCarIds);
        Assert.Equal(1, result.StepIndex);
        Assert.True(result.IntegratedRouteDistanceMetres > 0);
        Assert.True(result.SignedSpeedMetresPerSecond > 0);
        Assert.True(result.ElectricalPowerWatts > 0);
        Assert.True(result.ElectricalEnergyConsumedJoules > 0);
        Assert.Equal("Illustrative", result.ParameterMaturity);
        Assert.Contains("not manufacturer-calibrated", result.EvidenceState);
        Assert.Contains("No articulated bogies", result.ModelScope);
    }

    [Fact]
    public void PhysicsDistanceIsNotWrappedOrReplacedByTrackGeometry()
    {
        var first = Advance();
        var second = Advance(
            previousState: StateAfter(first),
            observationRevision: 2,
            observedAtUtc: first.ObservedAtUtc.AddMilliseconds(100),
            previousObservation: first);
        Assert.True(second.IntegratedRouteDistanceMetres > first.IntegratedRouteDistanceMetres);
        Assert.Equal(2, second.StepIndex);
    }

    [Fact]
    public void AdvanceRejectsStaleSessionObservationAndLayoutRevisions()
    {
        var first = Advance();
        Assert.Throws<ArgumentOutOfRangeException>(() => Advance(observationRevision: 1, previousObservation: first));
        Assert.Throws<ArgumentOutOfRangeException>(() => Advance(layoutRevision: 6, observationRevision: 2,
            observedAtUtc: first.ObservedAtUtc.AddMilliseconds(100), previousState: StateAfter(first), previousObservation: first));
        Assert.Throws<ArgumentException>(() => Advance(sessionId: "another-session", observationRevision: 2,
            observedAtUtc: first.ObservedAtUtc.AddMilliseconds(100), previousState: StateAfter(first), previousObservation: first));
    }

    [Fact]
    public void AdvanceRejectsNonExactPhysicsSourceIdentityAndNonUtcTimestamp()
    {
        Assert.Throws<ArgumentException>(() => Advance(physicsSourceRevision: "development"));
        Assert.Throws<ArgumentException>(() => Advance(observedAtUtc: new DateTimeOffset(2026, 12, 24, 2, 0, 0, TimeSpan.FromHours(-8))));
    }

    [Fact]
    public void AdvanceRejectsForkedOrSkippedPhysicsState()
    {
        var first = Advance();
        var nextTime = first.ObservedAtUtc.AddMilliseconds(100);

        Assert.Throws<ArgumentOutOfRangeException>(() => Advance(
            previousState: StateAfter(first) with { StepIndex = first.StepIndex + 1 },
            observationRevision: 2, observedAtUtc: nextTime, previousObservation: first));
        Assert.Throws<ArgumentOutOfRangeException>(() => Advance(
            previousState: StateAfter(first) with { StepIndex = first.StepIndex + 2 },
            observationRevision: 2, observedAtUtc: nextTime, previousObservation: first));
        Assert.Throws<ArgumentException>(() => Advance(
            previousState: StateAfter(first) with { DistanceMetres = first.IntegratedRouteDistanceMetres + 1 },
            observationRevision: 2, observedAtUtc: nextTime, previousObservation: first));
    }

    [Fact]
    public void AdvanceRejectsSessionProvenanceAndTimestampDrift()
    {
        var first = Advance();
        var nextState = StateAfter(first);
        var nextTime = first.ObservedAtUtc.AddMilliseconds(100);

        Assert.Throws<ArgumentException>(() => Advance(
            previousState: nextState, observationRevision: 2, observedAtUtc: nextTime,
            physicsSourceRevision: "22ddbb9cb73957a5997af7b74ed9c1435119585b", previousObservation: first));
        Assert.Throws<ArgumentException>(() => Advance(
            previousState: nextState, layoutRevisionId: "different-layout-id", observationRevision: 2,
            observedAtUtc: nextTime, previousObservation: first));
        Assert.Throws<ArgumentOutOfRangeException>(() => Advance(
            previousState: nextState, observationRevision: 2,
            observedAtUtc: first.ObservedAtUtc, previousObservation: first));
    }

    [Fact]
    public void SnapshotConsistIdentitiesCannotBeMutatedByTheCaller()
    {
        var result = Advance();
        var list = (IList<string>)result.ConsistCarIds;
        Assert.Throws<NotSupportedException>(() => list[0] = "changed");
        Assert.Equal("starter-boxcar-01", result.ConsistCarIds[0]);
    }

    private static TrainState StateAfter(ModelRailwayPhysicsObservation observation) =>
        new(observation.StepIndex, observation.ElapsedTimeSeconds,
            observation.IntegratedRouteDistanceMetres, observation.SignedSpeedMetresPerSecond,
            observation.MotorAngularVelocityRadiansPerSecond, observation.ElectricalEnergyConsumedJoules);

    private static ModelRailwayPhysicsObservation Advance(
        TrainState? previousState = null, string layoutRevisionId = "starter-ho-oval:7",
        long layoutRevision = 7, string sessionId = "creator-session-001",
        long observationRevision = 1, DateTimeOffset? observedAtUtc = null,
        string physicsSourceRevision = PhysicsSha,
        ModelRailwayPhysicsObservation? previousObservation = null)
    {
        var locomotive = new LocomotiveDefinition(
            "starter-diesel-01", 0.35, 0.005, 20, 0.01, 0.01, 10, 0.8, 0.5, 0.3, 0.02, 0.000001);
        var consist = new Consist([
            new CarDefinition("starter-boxcar-01", 0.1, 0.02),
            new CarDefinition("starter-caboose-01", 0.1, 0.02)
        ]);
        return ModelRailwayPhysicsObservationFactory.Advance(
            layoutRevisionId, layoutRevision, sessionId, observationRevision,
            observedAtUtc ?? DateTimeOffset.Parse("2026-12-24T02:00:00Z"),
            physicsSourceRevision, locomotive, consist,
            previousState ?? new TrainState(0, 0, 0, 0, 0, 0),
            new ControllerCommand(1, 0, 1), 12, 0.5, 0, 0.1, previousObservation);
    }
}