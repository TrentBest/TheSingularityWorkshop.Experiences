import { createHoTrackMesh } from "./model-railway-track-mesh.mjs";
import { createHoRollingStockMesh } from "./model-railway-rolling-stock-mesh.mjs";
import { createTrainController } from "./model-railway-train-controller.mjs";
import { createRailwayLayoutPreset } from "./model-railway-layout-presets.mjs";

/**
 * Authored first-playable HO oval. Coordinates are model-space metres on a
 * 2.4 m × 1.2 m hobby table. The loop is deliberately simple and closed:
 * one main line, no switches, sidings, or player editor in milestone one.
 */
export function createStarterRailwayLayout({ layoutId = "oval" } = {}) {
  const table = Object.freeze({ widthMetres: 2.4, depthMetres: 1.2 });
  const preset = createRailwayLayoutPreset(layoutId);
  const route = preset.points;
  const closedCenterline = preset.closedCenterline;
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
    revision: 1,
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
      Object.freeze({ stockId: "starter-boxcar-01", kind: "freight-car", distanceBehindMetres: 0.16 }),
      Object.freeze({ stockId: "starter-caboose-01", kind: "freight-car", distanceBehindMetres: 0.32 }),
    ]),
    evidenceClass: "authored-parametric-first-playable-layout-not-manufacturer-track-plan",
  });
}

/** Composes the authored oval, semantic rolling-stock meshes, and player controls. */
export function createStarterRailwaySimulation({ layoutId = "oval" } = {}) {
  const layout = createStarterRailwayLayout({ layoutId });
  const rollingStock = layout.consist.map(vehicle => createHoRollingStockMesh({
    stockId: vehicle.stockId,
    kind: vehicle.kind,
    lengthMetres: vehicle.kind === "locomotive" ? 0.15 : 0.12,
    widthMetres: 0.035,
    heightMetres: vehicle.kind === "locomotive" ? 0.052 : 0.045,
    windowCount: vehicle.kind === "locomotive" ? 2 : 0,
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
