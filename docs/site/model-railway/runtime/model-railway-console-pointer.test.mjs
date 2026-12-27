import test from "node:test";
import assert from "node:assert/strict";
import { pickMountedConsoleControl, projectWorldPoint } from "./model-railway-console-pointer.mjs";

const identity = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];
const camera = { view: identity, projection: identity };
const viewport = { width: 800, height: 600 };

test("projects a world point into canvas-local pixel coordinates", () => {
  assert.deepEqual(projectWorldPoint(camera, { x: 0, y: 0, z: 0 }, viewport),
    { x: 400, y: 300, depth: 0 });
});

test("rejects points outside the clip depth and invalid viewports", () => {
  assert.equal(projectWorldPoint(camera, { x: 0, y: 0, z: 1.1 }, viewport), null);
  assert.equal(projectWorldPoint(camera, { x: 0, y: 0, z: 0 }, { width: 0, height: 600 }), null);
});

test("picks the nearest mounted control within the accessible hit radius", () => {
  const mount = {
    controls: [
      { controlId: "left", positionMetres: { x: -0.1, y: 0, z: 0 } },
      { controlId: "center", positionMetres: { x: 0, y: 0, z: 0 } },
      { controlId: "right", positionMetres: { x: 0.1, y: 0, z: 0 } }
    ]
  };
  const picked = pickMountedConsoleControl({
    camera, mount, viewport, pointer: { x: 400, y: 300 }, hitRadiusPixels: 30
  });
  assert.equal(picked.control.controlId, "center");
  assert.equal(picked.distancePixels, 0);
});

test("does not pick a control outside the hit radius", () => {
  const mount = { controls: [{ controlId: "center", positionMetres: { x: 0, y: 0, z: 0 } }] };
  assert.equal(pickMountedConsoleControl({
    camera, mount, viewport, pointer: { x: 500, y: 300 }, hitRadiusPixels: 30
  }), null);
});
