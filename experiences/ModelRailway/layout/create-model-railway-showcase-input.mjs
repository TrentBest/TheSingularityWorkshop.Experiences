import { mkdir, writeFile } from "node:fs/promises";
import { dirname, resolve } from "node:path";
import { createStarterRailwaySimulation } from "./model-railway-starter-layout.mjs";
import { createRailwayBenchworkAssembly } from "./model-railway-benchwork.mjs";
import { createRailwayBenchworkRenderParts } from "./model-railway-benchwork-render.mjs";

const [inputPath, manifestPath, layoutId = "oval", tableId = layoutId === "oval" ? "home-compact" : layoutId === "figure-eight" ? "intermediate-scenic" : "freight-yard"] = process.argv.slice(2);
if (!inputPath || !manifestPath) {
  throw new Error("Usage: node create-model-railway-showcase-input.mjs <frame-input.json> <railway-manifest.json> [oval|figure-eight|over-under] [home-compact|intermediate-scenic|freight-yard]");
}
const simulation = createStarterRailwaySimulation({ layoutId, tableId });
const benchwork = createRailwayBenchworkAssembly(tableId);
const initial = simulation.controller.getState();
const materialIds = new Map([
  ["track-rail", 201], ["track-sleeper", 202],
  ["painted-metal", 203], ["dark-metal", 204], ["roof-finish", 205],
  ["glass", 206], ["steel", 207], ["emissive-lens", 208],
  ["benchwork-lumber", 209], ["benchwork-plywood", 210],
]);
const colors = {
  "track-rail": [0.62, 0.69, 0.75, 1],
  "track-sleeper": [0.24, 0.17, 0.12, 1],
  "painted-metal": [0.72, 0.16, 0.09, 1],
  "dark-metal": [0.12, 0.15, 0.18, 1],
  "roof-finish": [0.2, 0.23, 0.26, 1],
  "glass": [0.12, 0.48, 0.62, 1],
  "steel": [0.48, 0.53, 0.58, 1],
  "emissive-lens": [1, 0.78, 0.32, 1],
  "benchwork-lumber": [0.42, 0.25, 0.12, 1],
  "benchwork-plywood": [0.56, 0.37, 0.19, 1],
};
const matrix = (pose) => {
  const angle = pose.headingRadians + Math.PI / 2;
  const c = Math.cos(angle), s = Math.sin(angle);
  return [c, 0, -s, 0, 0, 1, 0, 0, s, 0, c, 0, pose.position.x, pose.position.y ?? 0, pose.position.z, 1];
};
const parts = [];
let geometryId = 1000;
function addPart({ entityKey, entityIdentity, partKey, partIdentity, semanticRole, materialKey, positions, indices, worldTransform, detailTiers }) {
  parts.push({
    entityKey, entityIdentity, partKey, partIdentity, semanticRole,
    geometryResourceIdentity: geometryId++,
    materialResourceIdentity: materialIds.get(materialKey),
    materialColorLinear: colors[materialKey],
    positions: [...positions], indices: [...indices],
    worldTransform,
    detailTiers: [...detailTiers],
  });
}
const identity = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];
const everyTier = ["near", "mid", "far"];
addPart({
  entityKey: "main-line", entityIdentity: 10, partKey: "rails", partIdentity: 1,
  semanticRole: "track-rails", materialKey: "track-rail",
  positions: simulation.layout.track.mesh.rails.positions,
  indices: simulation.layout.track.mesh.rails.indices,
  worldTransform: identity, detailTiers: everyTier,
});
addPart({
  entityKey: "main-line", entityIdentity: 10, partKey: "sleepers", partIdentity: 2,
  semanticRole: "track-sleepers", materialKey: "track-sleeper",
  positions: simulation.layout.track.mesh.sleepers.positions,
  indices: simulation.layout.track.mesh.sleepers.indices,
  worldTransform: identity, detailTiers: everyTier,
});
for (const part of createRailwayBenchworkRenderParts(benchwork)) {
  addPart(part);
}
for (const vehicle of initial.vehicles) {
  const consistEntry = simulation.layout.consist.find(item => item.stockId === vehicle.carId);
  if (!consistEntry) throw new Error("Vehicle is missing from the authored consist: " + vehicle.carId);
  const entityIdentity = 1000 + simulation.layout.consist.indexOf(consistEntry);
  const stock = simulation.rollingStock.find(item => item.stockId === vehicle.carId);
  let partIdentity = 1;
  for (const part of stock.parts) {
    addPart({
      entityKey: vehicle.carId, entityIdentity, partKey: part.partId,
      partIdentity: partIdentity++, semanticRole: part.semanticRole,
      materialKey: part.materialKey, positions: part.positions, indices: part.indices,
      worldTransform: matrix(vehicle.pose), detailTiers: part.lods,
    });
  }
}
const input = {
  schema: "singularity.model-railway-render-input.v1",
  sourceId: "experiences.model-railway.layout",
  sourceRevision: simulation.layout.revision,
  sourceRevisionId: "model-railway-layout:" + simulation.layout.revision,
  coordinateFrame: "model-railway-table-local",
  spatialUnit: "metres",
  observerId: "model-railway-overhead-camera",
  observerRevision: 1,
  parts,
};
const manifest = {
  schema: "singularity.model-railway-browser-manifest.v1",
  layoutId: simulation.layout.layoutId,
  scaleId: simulation.layout.scaleId,
  table: { ...simulation.layout.table, ...benchwork.table },
  benchwork: {
    schema: benchwork.schema,
    tableId: benchwork.table.tableId,
    framingMemberCount: benchwork.members.length,
    plywoodPanelCount: benchwork.plywoodPanels.length,
    moduleBoundariesMetres: benchwork.moduleBoundariesMetres,
    evidenceClass: benchwork.evidenceClass,
  },
  route: simulation.layout.route,
  consist: simulation.layout.consist.map((item, index) => ({ ...item, entityIdentity: 1000 + index })),
  trainId: initial.trainId,
  physics: {
    fixedStepSeconds: 1 / 60,
    supplyVoltageVolts: 12,
    supplyCurrentLimitAmperes: 0.5,
    gradeRadians: 0,
    parameterSetId: "illustrative-ho-electric-v1",
    parameterMaturity: "Illustrative",
    evidenceClass: "Physics-owned-HoElectricTrainStepper-via-dotnet-webassembly"
  },
  evidenceClass: "renderer-exported-geometry-with-Physics-integrated-longitudinal-motion-and-parametric-benchwork",
};
await mkdir(dirname(resolve(inputPath)), { recursive: true });
await mkdir(dirname(resolve(manifestPath)), { recursive: true });
await writeFile(inputPath, JSON.stringify(input));
await writeFile(manifestPath, JSON.stringify(manifest));
console.log("MODEL_RAILWAY_INPUT_PARTS=" + parts.length);
console.log("MODEL_RAILWAY_BENCHWORK_MEMBERS=" + benchwork.members.length);
console.log("MODEL_RAILWAY_PLYWOOD_PANELS=" + benchwork.plywoodPanels.length);
console.log("MODEL_RAILWAY_ROUTE_POINTS=" + manifest.route.length);
