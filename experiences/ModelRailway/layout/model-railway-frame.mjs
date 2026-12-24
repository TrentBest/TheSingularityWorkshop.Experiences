/**
 * Builds a moving-train Visualize submission without mutating the authored base frame.
 * The train controller owns poses; this adapter only binds those poses to stable render identities.
 */
export function createTrainVisualFrame({ baseSubmission, manifest, state, parseSubmission = value => value } = {}) {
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
  return parseSubmission(frame);
}
