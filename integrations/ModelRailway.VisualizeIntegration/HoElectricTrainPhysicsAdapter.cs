using TheSingularityWorkshop.Physics.Mechanics;

namespace TheSingularityWorkshop.Experiences.ModelRailway.VisualizeIntegration;

/// <summary>
/// Experiences-side boundary for the Physics-owned HO electric train solver.
/// Experiences supplies authored route conditions and controller intent; this
/// adapter forwards them without assigning train position or velocity.
/// </summary>
public static class HoElectricTrainPhysicsAdapter
{
    /// <summary>
    /// Advances one deterministic Physics step. Distance and speed in the
    /// returned observation are authoritative; a route centreline may only map
    /// the resulting distance to a presentation pose.
    /// </summary>
    public static HoElectricTrainStepper.StepObservation Advance(
        HoElectricTrainStepper.LocomotiveDefinition locomotive,
        HoElectricTrainStepper.Consist consist,
        HoElectricTrainStepper.TrainState state,
        HoElectricTrainStepper.ControllerCommand command,
        double supplyVoltageVolts,
        double supplyCurrentLimitAmperes,
        double gradeRadians,
        double fixedDeltaSeconds)
    {
        return HoElectricTrainStepper.Advance(
            locomotive,
            consist,
            state,
            command,
            supplyVoltageVolts,
            supplyCurrentLimitAmperes,
            gradeRadians,
            fixedDeltaSeconds);
    }
}
