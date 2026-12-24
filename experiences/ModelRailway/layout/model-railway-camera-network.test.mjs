import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayCameraNetwork, validateRailwayCameraNetwork, createCameraDisplayPlayback, advanceCameraDisplayPlayback } from "./model-railway-camera-network.mjs";

const camera = cameraId => ({ cameraId, pose: { position: { x: 0, y: 2, z: 0 }, target: { x: 1, y: 0, z: 0 } }, projection: { fieldOfViewDegrees: 60 }, capture: { intervalFrames: 3 } });
const feed = (cameraId, order, triggerZoneId, triggerKind = "enter") => ({ cameraId, order, triggerZoneId, triggerKind });
function network() {
  return createRailwayCameraNetwork({
    schema: "singularity.model-railway-camera-network.v1",
    cameras: [camera("approach"), camera("bridge"), camera("exit")],
    displays: [
      { displayId: "wall", pose: { position: { x: 2, y: 1.5, z: 0 }, normal: { x: 0, y: 0, z: 1 } }, size: { widthMetres: 1.2, heightMetres: 0.7 }, mode: "sequence", feeds: [feed("approach",0,"approach"), feed("bridge",1,"bridge"), feed("exit",2,"exit")] },
      { displayId: "monitor-a", pose: { position: { x: 3, y: 1, z: 0 }, normal: { x: 0, y: 0, z: 1 } }, size: { widthMetres: 0.5, heightMetres: 0.3 }, mode: "sequence", feeds: [feed("approach",0,"approach"), feed("bridge",1,"bridge"), feed("exit",2,"exit")] },
      { displayId: "monitor-b", pose: { position: { x: 3.6, y: 1, z: 0 }, normal: { x: 0, y: 0, z: 1 } }, size: { widthMetres: 0.5, heightMetres: 0.3 }, mode: "single", feeds: [feed("bridge",0,"bridge")] },
    ],
    groups: [{ groupId: "district-wall", displayIds: ["wall","monitor-a"], policy: "shared-sequence" }],
  });
}

test("accepts a three-camera bridge and tunnel display network", () => {
  const value = network();
  assert.equal(validateRailwayCameraNetwork(value).valid, true);
  assert.equal(value.cameras.length, 3);
});

test("rejects missing camera references and invalid physical display dimensions", () => {
  const invalid = { schema: "singularity.model-railway-camera-network.v1", cameras: [camera("one")], displays: [{ displayId: "screen", pose: { position: { x: 0,y: 0,z: 0 }, normal: { x: 0,y: 0,z: 1 } }, size: { widthMetres: 0,heightMetres: 1 }, mode: "single", feeds: [feed("missing",0,"bridge")] }], groups: [] };
  const result = validateRailwayCameraNetwork(invalid);
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(error => error.message.includes("unknown camera")));
  assert.ok(result.errors.some(error => error.message.includes("positive finite metres")));
});

test("zone events advance a sequential display and synchronized group together", () => {
  const value = network();
  let state = createCameraDisplayPlayback(value);
  state = advanceCameraDisplayPlayback(value,state,{ eventId: "train-1-bridge-enter", zoneId: "bridge", kind: "enter" });
  assert.equal(state.displays.wall.activeFeedIndex,1);
  assert.equal(state.displays["monitor-a"].activeFeedIndex,1);
  assert.equal(state.groups["district-wall"].activeFeedIndex,1);
});

test("duplicate event delivery is idempotent and pause does not advance feeds", () => {
  const value = network();
  let state = createCameraDisplayPlayback(value);
  const event = { eventId: "train-1-approach-enter", zoneId: "approach", kind: "enter" };
  state = advanceCameraDisplayPlayback(value,state,event);
  const duplicate = advanceCameraDisplayPlayback(value,state,event);
  assert.deepEqual(duplicate,state);
  const paused = advanceCameraDisplayPlayback(value,state,{ eventId: "train-1-pause", zoneId: "approach", kind: "pause" });
  assert.equal(paused.displays.wall.activeFeedIndex,0);
});

test("reverse entry can be authored as a distinct transition", () => {
  const value = createRailwayCameraNetwork({
    schema: "singularity.model-railway-camera-network.v1",
    cameras: [camera("cam-a"),camera("cam-b")],
    displays: [{ displayId: "sequence", pose: { position: { x: 0,y: 1,z: 0 }, normal: { x: 0,y: 0,z: 1 } }, size: { widthMetres: 1,heightMetres: 0.5 }, mode: "sequence", feeds: [feed("cam-a",0,"bridge","enter"),feed("cam-b",1,"bridge","reverse-enter")] }],
    groups: [],
  });
  const state = advanceCameraDisplayPlayback(value,createCameraDisplayPlayback(value),{ eventId: "reverse-1", zoneId: "bridge", kind: "reverse-enter" });
  assert.equal(state.displays.sequence.activeFeedIndex,1);
});

test("rejects synchronized groups whose displays have divergent trigger sequences", () => {
  const invalid = {
    cameras: [camera("a"), camera("b"), camera("c")],
    displays: [
      { displayId: "left", pose: { position: { x: 0,y: 1,z: 0 }, normal: { x: 0,y: 0,z: 1 } }, size: { widthMetres: 1,heightMetres: 0.5 }, mode: "sequence", feeds: [feed("a",0,"approach"),feed("b",1,"bridge")] },
      { displayId: "right", pose: { position: { x: 1,y: 1,z: 0 }, normal: { x: 0,y: 0,z: 1 } }, size: { widthMetres: 1,heightMetres: 0.5 }, mode: "sequence", feeds: [feed("a",0,"approach"),feed("c",1,"tunnel")] },
    ],
    groups: [{ groupId: "wall", displayIds: ["left","right"], policy: "shared-sequence" }],
  };
  const result = validateRailwayCameraNetwork({ schema: "singularity.model-railway-camera-network.v1", ...invalid });
  assert.equal(result.valid, false);
  assert.ok(result.errors.some(error => error.message.includes("same ordered trigger sequence")));
});

test("rejects malformed camera records with domain validation instead of clone-time errors", () => {
  assert.throws(
    () => createRailwayCameraNetwork({ schema: "singularity.model-railway-camera-network.v1", cameras: [{ cameraId: "broken" }], displays: [], groups: [] }),
    error => error instanceof RangeError && error.message.includes("finite 3D vectors"),
  );
});
