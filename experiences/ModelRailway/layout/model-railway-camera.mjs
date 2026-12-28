const finite = Number.isFinite;

function normalize3(value) {
  const length = Math.hypot(value[0], value[1], value[2]);
  if (!finite(length) || length <= 1e-9) throw new RangeError("Camera direction must be non-zero and finite.");
  return value.map(component => component / length);
}

function cross3(a, b) {
  return [
    a[1] * b[2] - a[2] * b[1],
    a[2] * b[0] - a[0] * b[2],
    a[0] * b[1] - a[1] * b[0],
  ];
}

function dot3(a, b) {
  return a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
}

function cameraSample({ position, forward, aspect, observerRevision, verticalFovRadians = Math.PI / 3.6 }) {
  if (!Array.isArray(position) || position.length !== 3 || !position.every(finite)
    || !finite(aspect) || aspect <= 0
    || !Number.isSafeInteger(observerRevision) || observerRevision <= 0
    || !finite(verticalFovRadians) || verticalFovRadians <= 0 || verticalFovRadians >= Math.PI) {
    throw new TypeError("Camera position, aspect, revision, and field of view must be valid.");
  }
  const direction = normalize3(forward);
  const worldUp = [0, 1, 0];
  const right = normalize3(cross3(direction, worldUp));
  const up = normalize3(cross3(right, direction));
  const back = direction.map(value => -value);
  const view = [
    right[0], up[0], back[0], 0,
    right[1], up[1], back[1], 0,
    right[2], up[2], back[2], 0,
    -dot3(right, position), -dot3(up, position), -dot3(back, position), 1,
  ];
  const near = 0.01, far = 2000;
  const f = 1 / Math.tan(verticalFovRadians / 2);
  const projection = [
    f / aspect, 0, 0, 0,
    0, f, 0, 0,
    0, 0, far / (near - far), -1,
    0, 0, (near * far) / (near - far), 0,
  ];
  return { observerRevision, position: [...position], view, projection };
}

/** Create a human-controlled first-person camera in the current railway world frame. */
export function createFirstPersonCameraSample({
  position,
  yawRadians = 0,
  pitchRadians = 0,
  aspect,
  observerRevision,
} = {}) {
  if (!finite(yawRadians) || !finite(pitchRadians)
    || pitchRadians < -Math.PI / 2 || pitchRadians > Math.PI / 2) {
    throw new RangeError("First-person yaw and pitch must be finite and pitch must be within +/-90 degrees.");
  }
  const horizontal = Math.cos(pitchRadians);
  const forward = [
    Math.sin(yawRadians) * horizontal,
    Math.sin(pitchRadians),
    -Math.cos(yawRadians) * horizontal,
  ];
  return cameraSample({ position, forward, aspect, observerRevision });
}

/**
 * Derives human-scale first-person navigation from the actual warehouse and display manifest.
 * Table and terrain-display footprints become walk-around obstacles in the full warehouse bounds.
 */
export function createWarehouseFirstPersonNavigation({
  warehouse,
  geographicTerrainDisplay,
  eyeHeightMetres = 1.65,
  obstacleClearanceMetres = 0.18,
  approachOffsetMetres = 0.55,
  boundaryClearanceMetres = 0.25
} = {}) {
  if (!warehouse || !finite(warehouse.widthMetres) || warehouse.widthMetres <= 0
    || !finite(warehouse.depthMetres) || warehouse.depthMetres <= 0
    || !Array.isArray(warehouse.installations) || warehouse.installations.length < 3
    || !geographicTerrainDisplay?.displayPositionMetres
    || !geographicTerrainDisplay?.panelSizeMetres
    || ![eyeHeightMetres, obstacleClearanceMetres, approachOffsetMetres, boundaryClearanceMetres].every(finite)
    || eyeHeightMetres <= 0 || obstacleClearanceMetres < 0
    || approachOffsetMetres <= 0 || boundaryClearanceMetres <= 0) {
    throw new TypeError("Warehouse dimensions, three table installations, and terrain display placement are required for FPS navigation.");
  }

  const obstacles = warehouse.installations.map(installation => {
    const origin = installation.originMetres;
    if (!origin || ![origin.x, origin.z, installation.widthMetres, installation.depthMetres].every(finite)
      || installation.widthMetres <= 0 || installation.depthMetres <= 0) {
      throw new TypeError("Every warehouse table requires a finite origin and physical footprint.");
    }
    return {
      minX: origin.x - obstacleClearanceMetres,
      maxX: origin.x + installation.widthMetres + obstacleClearanceMetres,
      minZ: origin.z - obstacleClearanceMetres,
      maxZ: origin.z + installation.depthMetres + obstacleClearanceMetres
    };
  });

  const display = geographicTerrainDisplay.displayPositionMetres;
  const panel = geographicTerrainDisplay.panelSizeMetres;
  if (![display.x, display.z, panel.width, panel.depth].every(finite)
    || panel.width <= 0 || panel.depth <= 0) {
    throw new TypeError("Terrain display position and panel footprint must be finite and positive.");
  }
  obstacles.push({
    minX: display.x - (panel.width / 2) - obstacleClearanceMetres,
    maxX: display.x + (panel.width / 2) + obstacleClearanceMetres,
    minZ: display.z - (panel.depth / 2) - obstacleClearanceMetres,
    maxZ: display.z + (panel.depth / 2) + obstacleClearanceMetres
  });

  const bounds = {
    minX: boundaryClearanceMetres,
    maxX: warehouse.widthMetres - boundaryClearanceMetres,
    minZ: boundaryClearanceMetres,
    maxZ: warehouse.depthMetres - boundaryClearanceMetres,
    obstacles
  };
  if (bounds.minX >= bounds.maxX || bounds.minZ >= bounds.maxZ) {
    throw new RangeError("Warehouse is too small for first-person navigation bounds.");
  }
  const camera = {
    position: [
      display.x,
      eyeHeightMetres,
      Math.max(bounds.minZ, display.z - (panel.depth / 2) - approachOffsetMetres)
    ],
    yawRadians: Math.PI,
    pitchRadians: -0.12
  };
  if (camera.position[0] < bounds.minX || camera.position[0] > bounds.maxX
    || camera.position[2] > bounds.maxZ
    || obstacles.some(rect => camera.position[0] >= rect.minX && camera.position[0] <= rect.maxX
      && camera.position[2] >= rect.minZ && camera.position[2] <= rect.maxZ)) {
    throw new RangeError("The warehouse FPS start position is outside bounds or inside a scene obstacle.");
  }
  return { camera, bounds };
}

/** Move a grounded first-person camera; vertical position is intentionally unchanged. */
export function advanceFirstPersonCamera(camera, input, deltaSeconds, {
  walkSpeedMetresPerSecond = 0.42,
  minX = 0.05,
  maxX = 2.38,
  minZ = 0.05,
  maxZ = 1.17,
  lookSensitivity = 0.0022,
  obstacles = [],
} = {}) {
  if (!camera || !Array.isArray(camera.position) || camera.position.length !== 3
    || !camera.position.every(finite)
    || !finite(camera.yawRadians) || !finite(camera.pitchRadians)
    || !input || !finite(deltaSeconds) || deltaSeconds < 0 || deltaSeconds > 0.25
    || !finite(walkSpeedMetresPerSecond) || walkSpeedMetresPerSecond <= 0
    || ![minX, maxX, minZ, maxZ, lookSensitivity].every(finite)
    || minX >= maxX || minZ >= maxZ || lookSensitivity <= 0
    || !Array.isArray(obstacles)
    || obstacles.some(rect => !rect
      || ![rect.minX, rect.maxX, rect.minZ, rect.maxZ].every(finite)
      || rect.minX >= rect.maxX || rect.minZ >= rect.maxZ)) {
    throw new TypeError("First-person movement inputs or bounds are invalid.");
  }
  const lookX = input.lookX ?? 0;
  const lookY = input.lookY ?? 0;
  if (!finite(lookX) || !finite(lookY)) throw new TypeError("Mouse-look deltas must be finite.");
  const forwardInput = (input.forward ? 1 : 0) - (input.backward ? 1 : 0);
  const rightInput = (input.right ? 1 : 0) - (input.left ? 1 : 0);
  const magnitude = Math.hypot(forwardInput, rightInput) || 1;
  const yaw = camera.yawRadians;
  const distance = walkSpeedMetresPerSecond * deltaSeconds;
  const proposedX = Math.max(minX, Math.min(maxX, camera.position[0] + (
    (Math.sin(yaw) * forwardInput + Math.cos(yaw) * rightInput) / magnitude
  ) * distance));
  const proposedZ = Math.max(minZ, Math.min(maxZ, camera.position[2] + (
    (-Math.cos(yaw) * forwardInput + Math.sin(yaw) * rightInput) / magnitude
  ) * distance));
  const isBlocked = (x, z) => obstacles.some(rect =>
    x >= rect.minX && x <= rect.maxX && z >= rect.minZ && z <= rect.maxZ
  );
  const resolvedX = isBlocked(proposedX, camera.position[2])
    ? camera.position[0]
    : proposedX;
  const resolvedZ = isBlocked(resolvedX, proposedZ)
    ? camera.position[2]
    : proposedZ;
  const pitch = Math.max(
    -1.35,
    Math.min(1.35, camera.pitchRadians - lookY * lookSensitivity),
  );
  return {
    position: [
      resolvedX,
      camera.position[1],
      resolvedZ,
    ],
    yawRadians: yaw - lookX * lookSensitivity,
    pitchRadians: pitch,
  };
}

/** Attach a miniature-scale cab viewpoint to the locomotive's current Physics pose. */
export function createCabCameraSample({
  vehiclePose,
  aspect,
  observerRevision,
  eyeHeightMetres = 0.045,
  forwardOffsetMetres = 0.035,
  pitchRadians = 0.015,
} = {}) {
  if (!vehiclePose?.position || ![vehiclePose.position.x, vehiclePose.position.y ?? 0,
    vehiclePose.position.z, vehiclePose.headingRadians, eyeHeightMetres,
    forwardOffsetMetres, pitchRadians].every(finite)
    || eyeHeightMetres < 0 || forwardOffsetMetres < 0) {
    throw new TypeError("A valid locomotive pose and non-negative cab offsets are required.");
  }
  const heading = vehiclePose.headingRadians;
  const forward = [Math.sin(heading), Math.sin(pitchRadians), Math.cos(heading)];
  const position = [
    vehiclePose.position.x + Math.sin(heading) * forwardOffsetMetres,
    (vehiclePose.position.y ?? 0) + eyeHeightMetres,
    vehiclePose.position.z + Math.cos(heading) * forwardOffsetMetres,
  ];
  return cameraSample({ position, forward, aspect, observerRevision });
}
