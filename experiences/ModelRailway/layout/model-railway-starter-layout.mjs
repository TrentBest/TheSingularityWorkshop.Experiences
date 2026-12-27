import { createHoTrackMesh } from "./model-railway-track-mesh.mjs";
import { createHoRollingStockMesh } from "./model-railway-rolling-stock-mesh.mjs";
import { createTrainController } from "./model-railway-train-controller.mjs";
import { createRailwayLayoutPreset } from "./model-railway-layout-presets.mjs";
import { listRailwayTablePresets } from "./model-railway-benchwork.mjs";

const TABLE_FOR_LAYOUT = Object.freeze({
  oval: "home-compact",
  "figure-eight": "intermediate-scenic",
  "over-under": "freight-yard",
});

/**
 * Authored HO route fitted to one of three physically distinct benchwork installations.
 * The route is scaled uniformly to preserve geometry and keep a 100 mm edge margin.
 */
export function createStarterRailwayLayout({ layoutId = "oval", tableId } = {}) {
  // Validate the route identity before deriving its default physical table.
  const preset = createRailwayLayoutPreset(layoutId);
  const selectedTableId = tableId ?? TABLE_FOR_LAYOUT[layoutId];
  const tablePreset = listRailwayTablePresets().find(item => item.tableId === selectedTableId);
  if (!tablePreset) throw new RangeError("Unknown railway table preset: " + selectedTableId);
  const table = Object.freeze({
    tableId: tablePreset.tableId,
    name: tablePreset.name,
    widthMetres: tablePreset.widthMetres,
    depthMetres: tablePreset.depthMetres,
    heightMetres: tablePreset.heightMetres,
    operatingRole: tablePreset.operatingRole,
  });
  const sourcePoints = preset.points;
  const minX = Math.min(...sourcePoints.map(point => point.x));
  const maxX = Math.max(...sourcePoints.map(point => point.x));
  const minZ = Math.min(...sourcePoints.map(point => point.z));
  const maxZ = Math.max(...sourcePoints.map(point => point.z));
  const sourceWidth = maxX - minX;
  const sourceDepth = maxZ - minZ;
  const scale = Math.min(
    (table.widthMetres - 0.2) / sourceWidth,
    (table.depthMetres - 0.2) / sourceDepth,
  );
  if (!Number.isFinite(scale) || scale <= 0) throw new RangeError("The selected table is too small for the HO route.");
  const centerX = table.widthMetres / 2;
  const centerZ = table.depthMetres / 2;
  const route = Object.freeze(sourcePoints.map(point => Object.freeze({
    x: Math.max(0.1, Math.min(table.widthMetres - 0.1, centerX + (point.x - (minX + maxX) / 2) * scale)),
    y: point.y,
    z: Math.max(0.1, Math.min(table.depthMetres - 0.1, centerZ + (point.z - (minZ + maxZ) / 2) * scale)),
  })));
  const closedCenterline = Object.freeze([...route, route[0]]);
  const trackMesh = createHoTrackMesh({
    centerline: closedCenterline,
    gaugeMetres: 0.0165,
    railHeadWidthMetres: 0.0012,
    railHeightMetres: 0.002,
    tieLengthMetres: 0.034,
    tieWidthMetres: 0.0032,
    tieHeightMetres: 0.002,
    tieSpacingMetres: 0.018,
  });
  return Object.freeze({
    schema: "singularity.model-railway-starter-layout.v1",
    layoutId: "starter-ho-" + preset.layoutId,
    revision: 2,
    scaleId: "HO",
    spatialUnit: "metres",
    table,
    route,
    track: Object.freeze({
      trackId: "main-line",
      gaugeMetres: trackMesh.gaugeMetres,
      centerline: closedCenterline,
      mesh: trackMesh,
      maximumElevationMetres: preset.maximumElevationMetres,
      minimumElevationMetres: preset.minimumElevationMetres,
    }),
    consist: Object.freeze([
      Object.freeze({ stockId: "starter-diesel-01", kind: "locomotive", distanceBehindMetres: 0 }),
      Object.freeze({ stockId: "starter-boxcar-01", kind: "freight-car", freightCarStyle: "flatcar", distanceBehindMetres: 0.16 }),
      Object.freeze({ stockId: "starter-caboose-01", kind: "freight-car", distanceBehindMetres: 0.32 }),
    ]),
    evidenceClass: "authored-parametric-ho-route-fitted-to-physical-table-not-a-manufacturer-track-plan",
  });
}

/** Composes the authored layout, semantic rolling-stock meshes, and player controls. */
export function createStarterRailwaySimulation({ layoutId = "oval", tableId = TABLE_FOR_LAYOUT[layoutId] } = {}) {
  const layout = createStarterRailwayLayout({ layoutId, tableId });
  const rollingStock = layout.consist.map(vehicle => createHoRollingStockMesh({
    stockId: vehicle.stockId,
    kind: vehicle.kind,
    lengthMetres: vehicle.kind === "locomotive" ? 0.15 : 0.12,
    widthMetres: 0.035,
    heightMetres: vehicle.kind === "locomotive" ? 0.052 : 0.045,
    windowCount: vehicle.kind === "locomotive" ? 2 : 0,
    freightCarStyle: vehicle.freightCarStyle ?? "boxcar",
  }));
  const controller = createTrainController({
    route: layout.route,
    trainId: "starter-local-freight",
    cars: layout.consist.map(vehicle => ({
      carId: vehicle.stockId,
      kind: vehicle.kind,
      distanceBehindMetres: vehicle.distanceBehindMetres,
    })),
  });
  return Object.freeze({ layout, rollingStock: Object.freeze(rollingStock), controller });
}
