using System.Text.RegularExpressions;
using TheSingularityWorkshop.Physics.Mechanics;

namespace TheSingularityWorkshop.Experiences.ModelRailway.PhysicsIntegration;

/// <summary>Primitive, immutable evidence for one Physics-integrated Model Railway step.</summary>
public sealed record ModelRailwayPhysicsObservation(
    string Schema, string ExperienceId, long LayoutRevision, string LayoutRevisionId,
    string SessionId, long ObservationRevision, DateTimeOffset ObservedAtUtc,
    string PhysicsSourceRevision, string PhysicsContractId, string PhysicsContractUrl,
    string LocomotiveId, IReadOnlyList<string> ConsistCarIds,
    string ParameterSetId, string ParameterProvenance, string ParameterMaturity,
    long StepIndex, double ElapsedTimeSeconds, double IntegratedRouteDistanceMetres,
    double SignedSpeedMetresPerSecond, double MotorAngularVelocityRadiansPerSecond,
    double ElectricalEnergyConsumedJoules, double SupplyVoltageVolts,
    double SupplyCurrentAmperes, double ElectricalPowerWatts,
    double MotorTorqueNewtonMetres, double WheelTorqueNewtonMetres,
    double RequestedTractiveForceNewtons, double ActualTractiveForceNewtons,
    double AdhesionLimitNewtons, double RollingResistanceNewtons,
    double GradeResistanceNewtons, double BrakeForceNewtons,
    double WheelSurfaceSpeedMetresPerSecond, double SlipRatio,
    bool IsWheelSlipping, bool IsDirectionChangePending,
    string ModelScope, string EvidenceState);

/// <summary>Calls Physics for one fixed step and projects a bounded, read-only observation.</summary>
public static partial class ModelRailwayPhysicsObservationFactory
{
    /// <summary>Stable Experience identity for every observation.</summary>
    public const string ExperienceIdentity = "experiences.model-railway";
    /// <summary>Versioned Physics consumer contract identity.</summary>
    public const string PhysicsContractIdentity = "physics.ho-electric-train.v1";
    /// <summary>Source documentation for the Physics contract.</summary>
    public const string PhysicsContractUri =
        "https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/HO_ELECTRIC_TRAIN_PHYSICS_V1.md";

    /// <summary>Advances one Physics fixed step and stamps it with exact host-supplied provenance.</summary>
    public static ModelRailwayPhysicsObservation Advance(
        string layoutRevisionId, long layoutRevision, string sessionId, long observationRevision,
        DateTimeOffset observedAtUtc, string physicsSourceRevision,
        HoElectricTrainStepper.LocomotiveDefinition locomotive,
        HoElectricTrainStepper.Consist consist,
        HoElectricTrainStepper.TrainState previousState,
        HoElectricTrainStepper.ControllerCommand command,
        double supplyVoltageVolts, double supplyCurrentLimitAmperes,
        double localGradeRadians, double deltaTimeSeconds,
        ModelRailwayPhysicsObservation? previousObservation = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(layoutRevisionId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(layoutRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(sessionId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(observationRevision);
        if (observedAtUtc.Offset != TimeSpan.Zero)
            throw new ArgumentException("Observation timestamp must be supplied in UTC.", nameof(observedAtUtc));
        ArgumentException.ThrowIfNullOrWhiteSpace(physicsSourceRevision);
        if (!ShaPattern().IsMatch(physicsSourceRevision))
            throw new ArgumentException("Physics source revision must be a full 40-character commit SHA.", nameof(physicsSourceRevision));
        ArgumentNullException.ThrowIfNull(locomotive);
        ArgumentNullException.ThrowIfNull(consist);

        if (previousObservation is not null)
        {
            if (!StringComparer.Ordinal.Equals(previousObservation.SessionId, sessionId))
                throw new ArgumentException("Previous observation belongs to a different runtime session.", nameof(previousObservation));
            if (!StringComparer.Ordinal.Equals(previousObservation.Schema, "singularity.model-railway-physics-observation.v1")
                || !StringComparer.Ordinal.Equals(previousObservation.ExperienceId, ExperienceIdentity)
                || !StringComparer.Ordinal.Equals(previousObservation.PhysicsContractId, PhysicsContractIdentity))
                throw new ArgumentException("Previous observation does not belong to this versioned Experience/Physics contract.", nameof(previousObservation));
            if (!StringComparer.Ordinal.Equals(previousObservation.PhysicsSourceRevision, physicsSourceRevision))
                throw new ArgumentException("Physics source revision cannot change within a runtime session.", nameof(physicsSourceRevision));
            if (observationRevision <= previousObservation.ObservationRevision)
                throw new ArgumentOutOfRangeException(nameof(observationRevision), "Observation revision must increase monotonically within a session.");
            if (observedAtUtc <= previousObservation.ObservedAtUtc)
                throw new ArgumentOutOfRangeException(nameof(observedAtUtc), "Observation timestamp must increase monotonically within a session.");
            if (layoutRevision < previousObservation.LayoutRevision)
                throw new ArgumentOutOfRangeException(nameof(layoutRevision), "Layout revision cannot regress within a session.");
            if (layoutRevision == previousObservation.LayoutRevision
                && !StringComparer.Ordinal.Equals(layoutRevisionId, previousObservation.LayoutRevisionId))
                throw new ArgumentException("Layout revision identity cannot change without a numeric revision change.", nameof(layoutRevisionId));

            // The next step must continue from the exact state represented by the
            // prior immutable observation. A caller cannot fork or rewrite motion
            // while keeping the same session/observation chain.
            if (previousObservation.StepIndex == long.MaxValue
                || previousState.StepIndex != previousObservation.StepIndex + 1)
                throw new ArgumentOutOfRangeException(nameof(previousState), "Physics step index must advance exactly once from the previous observation.");
            if (previousState.ElapsedTimeSeconds != previousObservation.ElapsedTimeSeconds
                || previousState.DistanceMetres != previousObservation.IntegratedRouteDistanceMetres
                || previousState.SpeedMetresPerSecond != previousObservation.SignedSpeedMetresPerSecond
                || previousState.MotorAngularVelocityRadiansPerSecond != previousObservation.MotorAngularVelocityRadiansPerSecond
                || previousState.ElectricalEnergyConsumedJoules != previousObservation.ElectricalEnergyConsumedJoules)
                throw new ArgumentException("Physics state must exactly continue the previous immutable observation.", nameof(previousState));
        }

        var step = HoElectricTrainStepper.Advance(locomotive, consist, previousState, command,
            supplyVoltageVolts, supplyCurrentLimitAmperes, localGradeRadians, deltaTimeSeconds);

        return new ModelRailwayPhysicsObservation(
            "singularity.model-railway-physics-observation.v1", ExperienceIdentity,
            layoutRevision, layoutRevisionId, sessionId, observationRevision, observedAtUtc,
            physicsSourceRevision, PhysicsContractIdentity, PhysicsContractUri,
            locomotive.Id, Array.AsReadOnly(consist.Cars.Select(car => car.Id).ToArray()),
            step.ParameterSetId, step.ParameterProvenance, step.ParameterMaturity.ToString(),
            step.State.StepIndex, step.State.ElapsedTimeSeconds, step.State.DistanceMetres,
            step.State.SpeedMetresPerSecond, step.State.MotorAngularVelocityRadiansPerSecond,
            step.State.ElectricalEnergyConsumedJoules, step.SupplyVoltageVolts,
            step.SupplyCurrentAmperes, step.ElectricalPowerWatts, step.MotorTorqueNewtonMetres,
            step.WheelTorqueNewtonMetres, step.RequestedTractiveForceNewtons,
            step.ActualTractiveForceNewtons, step.AdhesionLimitNewtons,
            step.RollingResistanceNewtons, step.GradeResistanceNewtons, step.BrakeForceNewtons,
            step.WheelSurfaceSpeedMetresPerSecond, step.SlipRatio, step.IsWheelSlipping,
            step.IsDirectionChangePending,
            "Longitudinal reduced-order HO electric model; one equivalent driven-wheel set and aggregated passive-car mass/resistance. No articulated bogies, per-car coupler dynamics, derailment, collision response, or deformation.",
            step.ParameterMaturity == HoElectricTrainStepper.ParameterMaturity.Illustrative
                ? "physics-calculated; illustrative parameter set; not manufacturer-calibrated"
                : "physics-calculated; parameter maturity supplied by Physics");
    }

    [GeneratedRegex("^[0-9a-fA-F]{40}$", RegexOptions.CultureInvariant)]
    private static partial Regex ShaPattern();
}