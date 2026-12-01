import test from "node:test";
import assert from "node:assert/strict";
import { createHermitComposition, createHermitLayout, exportDominoGrid, getDominoEnvironment, getDominoLayoutKinds } from "./hermit-domino-planner.js";

test("Hermit exposes the documented layout vocabulary", () => {
  assert.deepEqual(getDominoLayoutKinds(), ["cascade", "wave", "spiral", "branching", "bridge"]);
});

test("each layout is deterministic, nonempty, and stays within its grid", () => {
  for (const key of getDominoLayoutKinds()) {
    const first = createHermitLayout(key);
    const second = createHermitLayout(key);
    assert.deepEqual(first, second, key);
    assert.ok(first.tiles.length > 0, key);
    const occupied = new Set();
    for (const tile of first.tiles) {
      assert.ok(tile.x >= 0 && tile.x < first.width, key);
      assert.ok(tile.z >= 0 && tile.z < first.depth, key);
      assert.ok(tile.level >= 0 && tile.level < first.maximumLevels, key);
      assert.ok([0, 45, 90, 135].includes(tile.angle), key);
      const id = `${tile.x}:${tile.z}:${tile.level}`;
      assert.ok(!occupied.has(id), `${key} contains duplicate cell ${id}`);
      occupied.add(id);
    }
  }
});

test("bridge composition includes an elevated level for later structural validation", () => {
  const layout = createHermitLayout("bridge");
  assert.ok(layout.tiles.some(tile => tile.level > 0));
});

test("Hermit can combine a layout with a distinct diegetic environment", () => {
  const composition = createHermitComposition("spiral", "tavern");
  assert.equal(composition.creator, "hermit-local-layout-planner");
  assert.equal(composition.layout.title, "The Spiral");
  assert.equal(composition.environment.title, "The Tavern Table");
  assert.match(composition.note, /spiral/);
  assert.match(composition.executionBoundary, /no rigid-body simulation/);
});

test("export preserves occupancy, orientation, and level dimensions", () => {
  const layout = createHermitLayout("bridge");
  const exported = exportDominoGrid(layout);
  assert.equal(exported.schema, "singularity.domino-layout.v1");
  assert.equal(exported.occupancyMasks.length, layout.width * layout.depth);
  assert.equal(exported.orientations.length, layout.width * layout.depth * layout.maximumLevels);
  assert.equal(exported.occupancyMasks.reduce((sum, mask) => sum + BigInt(mask).toString(2).replaceAll("0", "").length, 0), layout.tiles.length);
  assert.equal(exported.orientationRadians.length, 4);
  assert.ok(exported.orientations.some(code => code === 3));
});

test("unknown layouts and environments fail closed", () => {
  assert.throws(() => createHermitLayout("guess"), RangeError);
  assert.throws(() => getDominoEnvironment("castle"), RangeError);
  assert.throws(() => createHermitLayout("wave", { width: 4 }), RangeError);
});
