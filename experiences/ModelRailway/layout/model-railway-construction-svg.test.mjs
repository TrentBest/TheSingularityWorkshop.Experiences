import test from "node:test";
import assert from "node:assert/strict";
import { createRailwayConstructionSheets } from "./model-railway-construction-svg.mjs";

const base = {
  layoutId: "yard-alpha", layoutRevision: 3, scaleId: "HO", scaleRatio: 87.1,
  tableWidthMetres: 1.8288, tableDepthMetres: 0.9144,
  trackPaths: [{ pathId: "main", points: [{ x: 0.1, z: 0.1 }, { x: 1.7, z: 0.1 }, { x: 1.7, z: 0.8 }] }],
  benchworkMembers: [{ memberId: "joist-1", center: { x: 0.9, z: 0.45 }, size: { x: 0.0381, z: 0.8382 } }],
};

test("exports physical model-size overview with track, benchwork, provenance and calibration", () => {
  const result = createRailwayConstructionSheets(base);
  assert.equal(result.schema, "singularity.model-railway-construction-sheets.v1");
  assert.match(result.overviewSvg, /data-path-id="main"/);
  assert.match(result.overviewSvg, /data-member-id="joist-1"/);
  assert.match(result.overviewSvg, /viewBox="0 0 1828\.8 914\.4"/);
  assert.match(result.pages[0].svg, /data-layer="calibration"/);
  assert.match(result.pages[0].svg, /100 mm calibration square/);
  assert.equal(result.printMode, "one-to-one-model-size");
  assert.match(result.printerWarning, /disable fit-to-page/);
});

test("tiles large tables into labelled pages with registration and overlap", () => {
  const result = createRailwayConstructionSheets({
    ...base, tableWidthMetres: 4.8768, tableDepthMetres: 2.4384,
    pageWidthMm: 210, pageHeightMm: 297, marginMm: 10, overlapMm: 8,
  });
  assert.ok(result.page.totalPages > 1);
  assert.equal(result.pages.length, result.page.totalPages);
  assert.match(result.pages[0].svg, /data-layer="registration"/);
  assert.match(result.pages[0].svg, /Sheet 1 of/);
  assert.equal(result.page.overlapMm, 8);
});

test("rejects ambiguous or invalid geometry and page settings", () => {
  assert.throws(() => createRailwayConstructionSheets({ ...base, layoutRevision: 0 }), /revision/);
  assert.throws(() => createRailwayConstructionSheets({ ...base, trackPaths: [{ pathId: "bad", points: [{ x: NaN, z: 0 }, { x: 1, z: 1 }] }] }), /finite/);
  assert.throws(() => createRailwayConstructionSheets({ ...base, pageWidthMm: 10, marginMm: 6 }), /Margins/);
});

test("allows a no-calibration export while retaining explicit scale metadata", () => {
  const result = createRailwayConstructionSheets({ ...base, includeCalibration: false });
  assert.doesNotMatch(result.overviewSvg, /calibration square/);
  assert.equal(result.scaleRatio, 87.1);
  assert.equal(result.geometryUnit, "metres");
});
