/**
 * Builds a moving-train Visualize submission without mutating the authored base frame.
 * The train controller owns poses; this adapter only binds those poses to stable render identities.
 */
export function createTrainVisualFrame({ baseSubmission, manifest, state, freightState = null, parseSubmission = value => value } = {}) {
  if (!baseSubmission || !Array.isArray(baseSubmission.commands)) {
    throw new TypeError("A Visualize base submission with draw commands is required.");
  }
  if (!manifest || !Array.isArray(manifest.consist)) {
    throw new TypeError("A railway manifest with a consist is required.");
  }
  if (!state || !Array.isArray(state.vehicles)) {
    throw new TypeError("A train state with vehicle poses is required.");
  }

  const frame = structuredClone(baseSubmission);
  for (const vehicle of state.vehicles) {
    const item = manifest.consist.find(entry => entry.stockId === vehicle.carId);
    const entityId = item?.entityIdentity;
    if (!Number.isSafeInteger(entityId) || entityId <= 0) {
      throw new Error("The railway manifest is missing a stable render identity for " + vehicle.carId + ".");
    }
    const pose = vehicle.pose;
    if (!pose || !pose.position || !Number.isFinite(pose.position.x)
      || !Number.isFinite(pose.position.z) || (pose.position.y !== undefined && !Number.isFinite(pose.position.y))
      || !Number.isFinite(pose.headingRadians)) {
      throw new TypeError("The train controller returned an invalid pose for " + vehicle.carId + ".");
    }
    const angle = pose.headingRadians + Math.PI / 2;
    const c = Math.cos(angle), s = Math.sin(angle);
    const transform = [
      c,0,-s,0, 0,1,0,0, s,0,c,0,
      pose.position.x,pose.position.y ?? 0,pose.position.z,1
    ];
    let matchedCommands = 0;
    for (const command of frame.commands) {
      if (command.entityId === entityId) {
        command.worldTransform = transform;
        matchedCommands++;
      }
    }
    if (matchedCommands === 0) {
      throw new Error("The Visualize submission has no render commands for " + vehicle.carId +
        " (entity identity " + entityId + ").");
    }
  }

  const cargoCars = Array.isArray(freightState?.cars) ? freightState.cars : [];
  for (const visual of manifest.freightVisuals ?? []) {
    const vehicle = state.vehicles.find(item => item.carId === visual.carId);
    if (!vehicle) throw new Error("The freight visual has no matching train vehicle: " + visual.carId + ".");
    const car = cargoCars.find(item => item.carId === visual.carId);
    const loaded = (car?.loads ?? []).reduce((sum, item) => sum + (item.cargoType === "lumber" ? item.quantity : 0), 0);
    const visible = visual.bundleIndex < loaded;
    const pose = vehicle.pose;
    const angle = pose.headingRadians + Math.PI / 2;
    const c = Math.cos(angle), s = Math.sin(angle);
    const local = visible ? visual.localPosition : { x: 0, y: -10, z: 0 };
    const transform = [
      c,0,-s,0, 0,1,0,0, s,0,c,0,
      (pose.position.x + c*local.x + s*local.z),
      (pose.position.y ?? 0) + local.y,
      (pose.position.z - s*local.x + c*local.z),1
    ];
    let matchedCommands = 0;
    for (const command of frame.commands) {
      if (command.entityId === visual.entityIdentity) {
        command.worldTransform = transform;
        matchedCommands++;
      }
    }
    if (matchedCommands === 0) throw new Error("The Visualize submission has no cargo geometry for bundle " + visual.bundleIndex + ".");
  }
  return parseSubmission(frame);
}
