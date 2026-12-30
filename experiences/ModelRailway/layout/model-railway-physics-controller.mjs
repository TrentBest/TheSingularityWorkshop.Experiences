const finite = Number.isFinite;
const DEFAULT_STEP_SECONDS = 1 / 60;
const MAX_FRAME_SECONDS = 0.25;

let runtimeApiPromise = null;

async function loadPhysicsApi() {
  if (runtimeApiPromise) return runtimeApiPromise;
  runtimeApiPromise = (async () => {
  const moduleUrl = new URL("../physics-runtime/_framework/dotnet.js", import.meta.url);
  const { dotnet } = await import(moduleUrl.href);
  const { getAssemblyExports, getConfig, runMain } = await dotnet.create();
  const config = getConfig();
  const exports = await getAssemblyExports(config.mainAssemblyName);
  await runMain();
  const api = exports.ModelRailwayPhysicsRuntime;
  const rendererApi = exports.ModelRailwayRendererRuntime;
  if (!api || typeof api.Advance !== "function" || typeof api.Reset !== "function" || typeof api.GetState !== "function" || typeof api.GetObservation !== "function" || typeof api.DrapeTerrainRoute !== "function") {
    throw new Error("The .NET WebAssembly build did not expose ModelRailwayPhysicsRuntime.");
  }
  if (!rendererApi || typeof rendererApi.RebuildFrame !== "function") {
    throw new Error("The .NET WebAssembly build did not expose ModelRailwayRendererRuntime.RebuildFrame.");
  }
  return {
    Advance: (...args) => api.Advance(...args),
    Reset: () => api.Reset(),
    GetState: () => api.GetState(),
    GetObservation: () => api.GetObservation(),
    DrapeTerrainRoute: (...args) => api.DrapeTerrainRoute(...args),
    RebuildFrame: (...args) => rendererApi.RebuildFrame(...args)
  };
  })();
  return runtimeApiPromise;
}

/**
 * Uses the Physics-owned TerrainHeightField2D sampler to drape a projected
 * geographic route reference trace. The returned elevation remains subject
 * to the source heightfield's declared vertical-datum confidence.
 */
export async function drapeTerrainRouteWithPhysics({
  heightField,
  routeSegment,
  surfaceOffset = 0.5,
  physicsApi
} = {}) {
  if (!heightField || typeof heightField !== "object"
    || !routeSegment || typeof routeSegment !== "object") {
    throw new TypeError("A Physics heightfield and projected route segment are required.");
  }
  if (!finite(surfaceOffset)) throw new TypeError("Terrain route surface offset must be finite.");
  const api = physicsApi ?? await loadPhysicsApi();
  if (typeof api.DrapeTerrainRoute !== "function") {
    throw new Error("The .NET WebAssembly build did not expose Physics terrain route draping.");
  }
  const result = api.DrapeTerrainRoute(
    JSON.stringify(heightField),
    JSON.stringify(routeSegment),
    surfaceOffset
  );
  return JSON.parse(result);
}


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
    segments.push({ a, dx, dy, dz, length, start: totalLength });
    totalLength += length;
  }
  if (!finite(totalLength) || totalLength <= 0) throw new RangeError("Route length must be positive.");
  return { segments, totalLength };
}

function sampleRoute(route, distance) {
  const wrapped = ((distance % route.totalLength) + route.totalLength) % route.totalLength;
  const segment = route.segments.find(item => wrapped < item.start + item.length) ?? route.segments[0];
  const t = (wrapped - segment.start) / segment.length;
  const tangent = {
    x: segment.dx / segment.length,
    y: segment.dy / segment.length,
    z: segment.dz / segment.length
  };
  return {
    distanceMetres: wrapped,
    position: {
      x: segment.a.x + segment.dx * t,
      y: (segment.a.y ?? 0) + segment.dy * t,
      z: segment.a.z + segment.dz * t
    },
    headingRadians: Math.atan2(tangent.x, tangent.z),
    pitchRadians: Math.atan2(tangent.y, Math.hypot(tangent.x, tangent.z)),
    tangent
  };
}

/**
 * Adapts the Physics-owned .NET WebAssembly stepper to the existing player-control
 * contract. Physics owns integrated distance/speed; this adapter only samples the
 * accepted route centreline to create render poses.
 */
export async function createPhysicsTrainController({
  route,
  trainId = "starter-local-freight",
  cars = [
    { carId: "starter-diesel-01", kind: "locomotive", distanceBehindMetres: 0 },
    { carId: "starter-boxcar-01", kind: "freight-car", distanceBehindMetres: 0.16 },
    { carId: "starter-caboose-01", kind: "freight-car", distanceBehindMetres: 0.32 }
  ],
  physicsApi,
  fixedStepSeconds = DEFAULT_STEP_SECONDS,
  supplyVoltageVolts = 12,
  supplyCurrentLimitAmperes = 0.5,
  gradeRadians = 0
} = {}) {
  const measured = measureRoute(route);
  if (typeof trainId !== "string" || !trainId.trim()) throw new TypeError("Train identity is required.");
  if (!Array.isArray(cars) || cars.length === 0) throw new TypeError("A train needs at least one vehicle.");
  const ids = new Set();
  for (const car of cars) {
    if (!car || typeof car.carId !== "string" || !car.carId.trim() || ids.has(car.carId)
      || !finite(car.distanceBehindMetres) || car.distanceBehindMetres < 0) {
      throw new TypeError("Train vehicles need unique IDs and non-negative spacing.");
    }
    ids.add(car.carId);
  }
  if (!finite(fixedStepSeconds) || fixedStepSeconds <= 0 || fixedStepSeconds > MAX_FRAME_SECONDS
    || !finite(supplyVoltageVolts) || supplyVoltageVolts < 0
    || !finite(supplyCurrentLimitAmperes) || supplyCurrentLimitAmperes < 0
    || !finite(gradeRadians) || Math.abs(gradeRadians) > Math.PI / 4) {
    throw new RangeError("Physics supply, grade, and fixed-step inputs are outside the supported range.");
  }

  const api = physicsApi ?? await loadPhysicsApi();
  api.Reset();
  let observation = { state: JSON.parse(api.GetState()) };
  let immutableObservation = null;
  let accumulator = 0;
  let throttle = 0;
  let brakeForceNewtons = 0;
  let direction = 1;
  let running = false;

  function snapshot() {
    const physical = observation.state;
    const speed = physical.speedMetresPerSecond;
    const motionDirection = speed < -1e-8 ? -1 : speed > 1e-8 ? 1 : direction;
    return {
      schema: "singularity.model-railway-train-state.v2",
      trainId,
      running: running || Math.abs(speed) > 1e-6,
      throttle,
      direction,
      speedMetresPerSecond: speed,
      distanceMetres: physical.distanceMetres,
      routeLengthMetres: measured.totalLength,
      physics: {
        stepIndex: physical.stepIndex,
        elapsedTimeSeconds: physical.elapsedTimeSeconds,
        motorAngularVelocityRadiansPerSecond: physical.motorAngularVelocityRadiansPerSecond,
        electricalEnergyConsumedJoules: physical.electricalEnergyConsumedJoules,
        requestedTractiveForceNewtons: observation.requestedTractiveForceNewtons ?? 0,
        actualTractiveForceNewtons: observation.actualTractiveForceNewtons ?? 0,
        adhesionLimitNewtons: observation.adhesionLimitNewtons ?? 0,
        slipRatio: observation.slipRatio ?? 0,
        isWheelSlipping: observation.isWheelSlipping ?? false,
        isDirectionChangePending: observation.isDirectionChangePending ?? false,
        parameterSetId: observation.parameterSetId ?? "illustrative-ho-electric-v1",
        parameterMaturity: observation.parameterMaturity ?? "Illustrative"
      },
      vehicles: cars.map(car => {
        const pose = sampleRoute(measured, physical.distanceMetres - car.distanceBehindMetres * motionDirection);
        if (motionDirection < 0) pose.headingRadians = Math.atan2(-pose.tangent.x, -pose.tangent.z);
        return { ...car, pose };
      })
    };
  }

  return Object.freeze({
    start() {
      running = true;
      brakeForceNewtons = 0;
      return snapshot();
    },
    stop() {
      throttle = 0;
      brakeForceNewtons = 0.15;
      running = false;
      return snapshot();
    },
    setThrottle(value) {
      if (!finite(value)) throw new TypeError("Throttle must be a finite number.");
      throttle = Math.max(0, Math.min(1, value));
      if (throttle > 0) {
        running = true;
        brakeForceNewtons = 0;
      }
      return snapshot();
    },
    setDirection(value) {
      if (value !== 1 && value !== -1) throw new RangeError("Direction must be 1 (forward) or -1 (reverse).");
      direction = value;
      const speed = observation.state.speedMetresPerSecond;
      brakeForceNewtons = Math.abs(speed) > 1e-6 && Math.sign(speed) !== direction ? 0.15 : 0;
      if (Math.abs(speed) > 1e-6 || throttle > 0) running = true;
      return snapshot();
    },
    advance(deltaSeconds) {
      if (!finite(deltaSeconds) || deltaSeconds < 0 || deltaSeconds > MAX_FRAME_SECONDS) {
        throw new RangeError("Simulation frame delta must be between 0 and 0.25 seconds.");
      }
      accumulator += deltaSeconds;
      let steps = 0;
      while (accumulator + 1e-12 >= fixedStepSeconds && steps < 16) {
        const envelope = JSON.parse(api.Advance(
          throttle,
          brakeForceNewtons,
          direction,
          supplyVoltageVolts,
          supplyCurrentLimitAmperes,
          gradeRadians,
          fixedStepSeconds
        ));
        if (envelope?.schema !== "singularity.model-railway-browser-physics-envelope.v1"
          || !envelope.observation || envelope.observation.schema !== "singularity.model-railway-physics-observation.v1"
          || !envelope.state || typeof envelope.observation.sessionId !== "string" || envelope.observation.sessionId.length !== 32) {
          throw new Error("The browser Physics host returned an invalid immutable observation envelope.");
        }
        immutableObservation = envelope.observation;
        observation = { ...envelope.observation, state: envelope.state };
        accumulator -= fixedStepSeconds;
        steps++;
      }
      if (Math.abs(observation.state.speedMetresPerSecond) <= 1e-6 && throttle === 0) {
        brakeForceNewtons = 0;
        if (!running) running = false;
      }
      return snapshot();
    },
    getState: snapshot,
    getObservation: () => immutableObservation ? structuredClone(immutableObservation) : null,
    rebuildFrame(authoredScene, observer) {
      if (typeof api.RebuildFrame !== "function") throw new Error("The Renderer WebAssembly observer API is unavailable.");
      if (!observer || !Number.isSafeInteger(observer.observerRevision) || observer.observerRevision <= 0) throw new TypeError("A positive observer revision is required.");
      return JSON.parse(api.RebuildFrame(JSON.stringify(authoredScene), JSON.stringify(observer)));
    }
  });
}