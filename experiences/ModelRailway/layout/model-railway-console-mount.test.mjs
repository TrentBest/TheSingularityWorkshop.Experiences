import test from "node:test";
import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { mkdtempSync, readFileSync, rmSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, resolve } from "node:path";

test("each physical table exports four stable, spatially ordered operator controls", () => {
  const directory = mkdtempSync(join(tmpdir(), "railway-console-mount-"));
  try {
    const inputPath = join(directory, "render-input.json");
    const manifestPath = join(directory, "manifest.json");
    execFileSync(process.execPath, [
      resolve("experiences/ModelRailway/layout/create-model-railway-showcase-input.mjs"),
      inputPath,
      manifestPath,
      "oval"
    ], { stdio: "pipe" });

    const input = JSON.parse(readFileSync(inputPath, "utf8"));
    const manifest = JSON.parse(readFileSync(manifestPath, "utf8"));
    assert.equal(manifest.warehouse.installations.length, 3);

    const controlIds = ["transport-toggle", "throttle-decrease", "throttle-increase", "direction-reverse"];
    for (const installation of manifest.warehouse.installations) {
      const controls = installation.controllerMount.controls;
      assert.deepEqual(controls.map(item => item.controlId), controlIds);
      assert.equal(new Set(controls.map(item => item.controlId)).size, controls.length);
      assert.ok(controls.every(item => Number.isFinite(item.positionMetres.x)
        && Number.isFinite(item.positionMetres.y)
        && Number.isFinite(item.positionMetres.z)));
      assert.deepEqual(controls.map(item => item.positionMetres.x),
        [...controls].map(item => item.positionMetres.x).sort((a, b) => a - b));
      assert.ok(installation.controllerMount.semanticIntents.includes("railway.throttle.set"));
      assert.ok(installation.controllerMount.semanticIntents.includes("railway.transport.toggle"));
      assert.ok(installation.controllerMount.semanticIntents.includes("railway.direction.reverse"));
    }

    const physicalControls = input.parts.filter(item => item.semanticRole === "railway-controller-control");
    assert.equal(physicalControls.length, 12);
  } finally {
    rmSync(directory, { recursive: true, force: true });
  }
});
