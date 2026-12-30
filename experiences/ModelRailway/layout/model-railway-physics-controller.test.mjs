import test from "node:test";
import assert from "node:assert/strict";
import { createPhysicsTrainController, drapeTerrainRouteWithPhysics } from "./model-railway-physics-controller.mjs";

const route = [
  { x: 0, z: 0 }, { x: 2, z: 0 }, { x: 2, z: 1 }, { x: 0, z: 1 }
];

function createFakePhysicsApi() {
  let state = {
    stepIndex: 0,
    elapsedTimeSeconds: 0,
    distanceMetres: 0,
    speedMetresPerSecond: 0,
    motorAngularVelocityRadiansPerSecond: 0,
    electricalEnergyConsumedJoules: 0
  };
  const commands = [];
  let sessionNumber = 0;
  let sessionId = "";
  let observationRevision = 0;
  let lastObservation = null;
  const sourceRevision = "0123456789abcdef0123456789abcdef01234567";
  return {
    commands,
    Reset() {
      state = { stepIndex: 0, elapsedTimeSeconds: 0, distanceMetres: 0,
        speedMetresPerSecond: 0, motorAngularVelocityRadiansPerSecond: 0,
        electricalEnergyConsumedJoules: 0 };
      sessionNumber++;
      sessionId = String(sessionNumber).padStart(32, "0");
      observationRevision = 0;
      lastObservation = null;
      return JSON.stringify(state);
    },
    GetState() { return JSON.stringify(state); },
    GetObservation() { return JSON.stringify(lastObservation); },
    Advance(throttle, brake, direction, supplyVoltage, supplyCurrentLimit, grade, delta) {
      commands.push({ throttle, brake, direction, supplyVoltage, supplyCurrentLimit, grade, delta });
      const priorSpeed = state.speedMetresPerSecond;
      const reversing = direction !== 0 && priorSpeed !== 0 && Math.sign(priorSpeed) !== direction;
      let speed = priorSpeed;
      if (reversing || brake > 0) {
        speed = Math.sign(speed) * Math.max(0, Math.abs(speed) - brake * delta);
      } else {
        speed += direction * throttle * 0.2 * delta;
      }
      const distance = state.distanceMetres + speed * delta;
      state = {
        stepIndex: state.stepIndex + 1,
        elapsedTimeSeconds: state.elapsedTimeSeconds + delta,
        distanceMetres: distance,
        speedMetresPerSecond: speed,
        motorAngularVelocityRadiansPerSecond: speed / 0.004,
        electricalEnergyConsumedJoules: state.electricalEnergyConsumedJoules + throttle * 0.1 * delta
      };
      lastObservation = {
        schema: "singularity.model-railway-physics-observation.v1",
        experienceId: "experiences.model-railway",
        layoutRevision: 1,
        layoutRevisionId: "starter-ho-oval:1",
        sessionId,
        observationRevision: ++observationRevision,
        observedAtUtc: new Date(1_800_000_000_000 + observationRevision).toISOString(),
        physicsSourceRevision: sourceRevision,
        physicsContractId: "physics.ho-electric-train.v1",
        physicsContractUrl: "https://example.invalid/physics-contract",
        integratedRouteDistanceMetres: state.distanceMetres,
        signedSpeedMetresPerSecond: state.speedMetresPerSecond,
        requestedTractiveForceNewtons: 0.1,
        actualTractiveForceNewtons: 0.1,
        adhesionLimitNewtons: 0.2,
        slipRatio: 0,
        isWheelSlipping: false,
        isDirectionChangePending: reversing,
        parameterSetId: "test-physics-profile",
        parameterMaturity: "Illustrative"
      };
      return JSON.stringify({
        schema: "singularity.model-railway-browser-physics-envelope.v1",
        state,
        observation: lastObservation
      });
    }
  };
}

test("fixed-step commands are sent to the Physics API and its distance drives render poses", async () => {
  const physicsApi = createFakePhysicsApi();
  const controller = await createPhysicsTrainController({
    route, physicsApi, supplyVoltageVolts: 9, supplyCurrentLimitAmperes: 0.35
  });
  controller.start();
  controller.setThrottle(0.5);
  const state = controller.advance(0.05);
  assert.equal(state.physics.stepIndex, 3);
  assert.ok(state.distanceMetres > 0);
  assert.ok(state.vehicles[0].pose.position.x > 0);
  assert.equal(physicsApi.commands.length, 3);
  assert.ok(physicsApi.commands.every(command =>
    command.throttle === 0.5 && command.direction === 1
    && command.supplyVoltage === 9 && command.supplyCurrentLimit === 0.35
  ));
  assert.equal(state.physics.parameterSetId, "test-physics-profile");
  const observation = controller.getObservation();
  assert.equal(observation.schema, "singularity.model-railway-physics-observation.v1");
  assert.equal(observation.observationRevision, 3);
  assert.equal(observation.physicsSourceRevision, "0123456789abcdef0123456789abcdef01234567");
  assert.equal(observation.integratedRouteDistanceMetres, state.distanceMetres);
});

test("reverse requests brake first and never overwrite the Physics velocity", async () => {
  const physicsApi = createFakePhysicsApi();
  const controller = await createPhysicsTrainController({ route, physicsApi });
  controller.start();
  controller.setThrottle(1);
  const forward = controller.advance(0.1);
  assert.ok(forward.speedMetresPerSecond > 0);
  controller.setDirection(-1);
  const braking = controller.advance(0.02);
  assert.ok(braking.speedMetresPerSecond > 0);
  assert.equal(physicsApi.commands.at(-1).direction, -1);
  assert.equal(physicsApi.commands.at(-1).brake, 0.15);
  assert.ok(braking.distanceMetres > forward.distanceMetres);
});

test("stop applies physical braking instead of assigning zero speed", async () => {
  const physicsApi = createFakePhysicsApi();
  const controller = await createPhysicsTrainController({ route, physicsApi });
  controller.start();
  controller.setThrottle(1);
  controller.advance(0.1);
  const before = controller.getState();
  controller.stop();
  const after = controller.advance(0.02);
  assert.ok(after.speedMetresPerSecond < before.speedMetresPerSecond);
  assert.ok(after.speedMetresPerSecond > 0);
  assert.equal(physicsApi.commands.at(-1).brake, 0.15);
});

test("the Physics distance remains unwrapped while the route sampler wraps presentation", async () => {
  const physicsApi = createFakePhysicsApi();
  const controller = await createPhysicsTrainController({ route, physicsApi });
  controller.start();
  controller.setThrottle(1);
  let state = controller.getState();
  for (let index = 0; index < 200; index++) state = controller.advance(0.25);
  assert.ok(state.distanceMetres > state.routeLengthMetres);
  assert.ok(state.vehicles[0].pose.distanceMetres < state.routeLengthMetres);
});

test("rejects unsupported frame deltas and invalid direction commands", async () => {
  const controller = await createPhysicsTrainController({ route, physicsApi: createFakePhysicsApi() });
  assert.throws(() => controller.advance(0.3), /between 0 and 0.25/);
  assert.throws(() => controller.setDirection(0), /Direction must be 1/);
});

test("Renderer observer rebuilds use the authored scene and do not mutate Physics state", async () => {
  const physicsApi = createFakePhysicsApi();
  let received = null;
  physicsApi.RebuildFrame = (sceneJson, observerJson) => {
    received = { scene: JSON.parse(sceneJson), observer: JSON.parse(observerJson) };
    return JSON.stringify({
      schema: "singularity.model-railway-observer-frame.v1",
      browserSubmissionJson: "{}",
      sourceId: "experiences.model-railway.layout",
      sourceRevision: 1,
      observerId: "model-railway-overhead-camera",
      observerRevision: received.observer.observerRevision,
      decisions: []
    });
  };
  const controller = await createPhysicsTrainController({ route, physicsApi });
  const authoredScene = { schema: "singularity.model-railway-render-input.v1", parts: [{ partKey: "rail" }] };
  const observer = { observerRevision: 2, position: [1, 2, 3], view: Array(16).fill(0), projection: Array(16).fill(0) };
  const result = controller.rebuildFrame(authoredScene, observer);
  assert.equal(result.schema, "singularity.model-railway-observer-frame.v1");
  assert.deepEqual(received.scene, authoredScene);
  assert.deepEqual(received.observer, observer);
  assert.equal(controller.getState().distanceMetres, 0);
});

test("Physics terrain draping receives the source heightfield and projected route", async () => {
  const heightField = { schema: "physics.terrain-heightfield-source-sample.v1", tileId: "donner-summit-3dep-dem" };
  const routeSegment = { schema: "fsm-rest.model-railway-projected-route-segment.v1", coordinateReferenceSystem: "EPSG:26910" };
  const expected = {
    schema: "experiences.model-railway-terrain-draped-route.v1",
    coordinateReferenceSystem: "EPSG:26910",
    verticalDatumVerified: false,
    sampledVertexCount: 142
  };
  let invocation;
  const physicsApi = {
    DrapeTerrainRoute(...args) {
      invocation = args;
      return JSON.stringify(expected);
    }
  };

  const result = await drapeTerrainRouteWithPhysics({
    heightField,
    routeSegment,
    physicsApi
  });

  assert.deepEqual(result, expected);
  assert.deepEqual(JSON.parse(invocation[0]), heightField);
  assert.deepEqual(JSON.parse(invocation[1]), routeSegment);
  assert.equal(invocation[2], 0.5);
});

test("Physics terrain draping rejects missing source data and non-finite offsets", async () => {
  const physicsApi = { DrapeTerrainRoute: () => "{}" };
  await assert.rejects(
    drapeTerrainRouteWithPhysics({ routeSegment: {}, physicsApi }),
    /heightfield and projected route segment are required/
  );
  await assert.rejects(
    drapeTerrainRouteWithPhysics({
      heightField: {},
      routeSegment: {},
      surfaceOffset: Number.NaN,
      physicsApi
    }),
    /surface offset must be finite/
  );
});

