import { createHoTrackMesh } from "./model-railway-track-mesh.mjs";
import { createHoRollingStockMesh } from "./model-railway-rolling-stock-mesh.mjs";
import { createTrainController } from "./model-railway-train-controller.mjs";

/**
 * Authored first-playable HO oval. Coordinates are model-space metres on a
 * 2.4 m × 1.2 m hobby table. The loop is deliberately simple and closed:
 * one main line, no switches, sidings, or player editor in milestone one.
 */
export function createStarterRailwayLayout() {
  const table = Object.freeze({ widthMetres: 2.4, depthMetres: 1.2 });
  const route = Object.freeze(Array.from({ length: 192 }, (_, index) => {
    const angle = index / 48 * Math.PI * 2;
    return Object.freeze({
      x: 1.2 + Math.cos(angle) * 0.96,
      z: 0.6 + Math.sin(angle) * 0.42,
    });
  }));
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
    layoutId: "starter-ho-oval",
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
export function createStarterRailwaySimulation() {
  const layout = createStarterRailwayLayout();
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
