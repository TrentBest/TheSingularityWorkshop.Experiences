const finite = Number.isFinite;

function measureRoute(points) {
  if (!Array.isArray(points) || points.length < 3) {
    throw new TypeError("A closed railway route needs at least three points.");
  }
  const segments = [];
  let totalLength = 0;
  for (let index = 0; index < points.length; index++) {
    const a = points[index], b = points[(index + 1) % points.length];
    if (!a || !b || !finite(a.x) || !finite(a.z) || !finite(b.x) || !finite(b.z)) {
      throw new TypeError("Route points must have finite x and z coordinates.");
    }
    const dx = b.x - a.x, dy = (b.y ?? 0) - (a.y ?? 0), dz = b.z - a.z;
    const length = Math.hypot(dx, dy, dz);
    if (length <= 1e-6) throw new RangeError("A railway route cannot contain zero-length segments.");
    segments.push({ a, b, dx, dy, dz, length, start: totalLength });
    totalLength += length;
  }
  if (!finite(totalLength) || totalLength <= 0) throw new RangeError("Route length must be positive.");
  return { segments, totalLength };
}

function sampleRoute(route, distance) {
  const d = ((distance % route.totalLength) + route.totalLength) % route.totalLength;
  const segment = route.segments.find(item => d < item.start + item.length) ?? route.segments[0];
  const t = (d - segment.start) / segment.length;
  const tangent = { x: segment.dx / segment.length, y: segment.dy / segment.length, z: segment.dz / segment.length };
  const horizontalLength = Math.hypot(tangent.x, tangent.z);
  return {
    distanceMetres: d,
    position: { x: segment.a.x + segment.dx * t, y: (segment.a.y ?? 0) + segment.dy * t, z: segment.a.z + segment.dz * t },
    headingRadians: Math.atan2(tangent.x, tangent.z),
    pitchRadians: Math.atan2(tangent.y, horizontalLength),
    tangent,
  };
}

/**
 * Deterministic first-playable train controller.
 * Speed is model-space metres/second. Physics integration can replace the
 * kinematic step later without changing the player control contract.
 */
export function createTrainController({
  route,
  trainId = "starter-local-freight",
  maxSpeedMetresPerSecond = 0.12,
  accelerationMetresPerSecondSquared = 0.08,
  cars = [
    { carId: "locomotive-01", kind: "locomotive", distanceBehindMetres: 0 },
    { carId: "boxcar-01", kind: "freight-car", distanceBehindMetres: 0.16 },
    { carId: "caboose-01", kind: "freight-car", distanceBehindMetres: 0.32 },
  ],
} = {}) {
  const measured = measureRoute(route);
  if (typeof trainId !== "string" || !trainId.trim()) throw new TypeError("Train identity is required.");
  if (!finite(maxSpeedMetresPerSecond) || maxSpeedMetresPerSecond <= 0
    || !finite(accelerationMetresPerSecondSquared) || accelerationMetresPerSecondSquared <= 0) {
    throw new RangeError("Train speed and acceleration limits must be finite and positive.");
  }
  if (!Array.isArray(cars) || !cars.length) throw new TypeError("A train needs at least one vehicle.");
  const ids = new Set();
  for (const car of cars) {
    if (!car || typeof car.carId !== "string" || !car.carId.trim() || ids.has(car.carId)
      || !finite(car.distanceBehindMetres) || car.distanceBehindMetres < 0) {
      throw new TypeError("Train vehicles need unique IDs and non-negative spacing.");
    }
    ids.add(car.carId);
  }

  let distanceMetres = 0;
  let speedMetresPerSecond = 0;
  let throttle = 0;
  let direction = 1;
  let running = false;

  const snapshot = () => {
    const signedSpeed = speedMetresPerSecond * direction;
    return ({
    schema: "singularity.model-railway-train-state.v1",
    trainId,
    running,
    throttle,
    direction,
    speedMetresPerSecond: signedSpeed === 0 ? 0 : signedSpeed,
    routeLengthMetres: measured.totalLength,
    // Public head position lets the freight host detect deterministic industry-stop crossings.
    headDistanceMetres: distanceMetres,
    vehicles: cars.map(car => {
      const pose = sampleRoute(measured, distanceMetres - car.distanceBehindMetres * direction);
      if (direction < 0) pose.headingRadians = ((pose.headingRadians + Math.PI) % (Math.PI * 2));
      return { ...car, pose };
    }),
  });
  };

  return Object.freeze({
    start() { running = true; return snapshot(); },
    stop() { running = false; throttle = 0; speedMetresPerSecond = 0; return snapshot(); },
    setThrottle(value) {
      if (!finite(value)) throw new TypeError("Throttle must be a finite number.");
      throttle = Math.max(0, Math.min(1, value));
      if (throttle > 0) running = true;
      return snapshot();
    },
    setDirection(value) {
      if (value !== 1 && value !== -1) throw new RangeError("Direction must be 1 (forward) or -1 (reverse).");
      direction = value;
      return snapshot();
    },
    advance(deltaSeconds) {
      if (!finite(deltaSeconds) || deltaSeconds < 0 || deltaSeconds > 0.25) {
        throw new RangeError("Simulation step must be between 0 and 0.25 seconds.");
      }
      if (running) {
        const target = throttle * maxSpeedMetresPerSecond;
        const change = accelerationMetresPerSecondSquared * deltaSeconds;
        speedMetresPerSecond += Math.max(-change, Math.min(change, target - speedMetresPerSecond));
        distanceMetres += speedMetresPerSecond * direction * deltaSeconds;
        distanceMetres = ((distanceMetres % measured.totalLength) + measured.totalLength) % measured.totalLength;
      }
      return snapshot();
    },
    getState: snapshot,
  });
}
