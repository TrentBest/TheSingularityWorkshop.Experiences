import { validateTrackLayout } from "./model-railway-layout.mjs";

const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};

/**
 * Projects an accepted layout revision into a host-neutral, source-owned scene
 * description. This is deliberately not a Renderer RenderSceneSnapshot:
 * geometry/material resource identities must be resolved by the Renderer-facing
 * asset adapter, not guessed by the layout domain.
 */
export function createModelRailwaySceneSnapshot(layout, {
  sourceId = "experiences.model-railway.layout",
  coordinateFrame = "model-railway-table-local",
} = {}) {
  if (!layout || !Number.isSafeInteger(layout.revision) || layout.revision < 1) {
    throw new TypeError("A revisioned Model Railway layout is required.");
  }
  if (typeof sourceId !== "string" || !sourceId.trim()) {
    throw new TypeError("A stable scene source identity is required.");
  }
  if (typeof coordinateFrame !== "string" || !coordinateFrame.trim()) {
    throw new TypeError("A coordinate-frame identity is required.");
  }

  const validation = validateTrackLayout(layout);
  if (!validation.valid) {
    throw new RangeError(`Cannot publish an invalid layout: ${validation.errors.map(error => error.message).join(" ")}`);
  }

  const entities = layout.placements.map(placement => ({
    entityId: placement.placementId,
    semanticRole: "track-piece",
    trackPartId: placement.definition.partId,
    scaleId: placement.definition.scaleId,
    transform: {
      translation: { x: placement.position.x, y: 0, z: placement.position.z },
      rotationRadiansAboutY: placement.rotationRadians,
    },
    localBoundsMetres: { ...placement.definition.bounds },
    connectors: placement.definition.ports.map(port => ({
      portId: port.id,
      localPositionMetres: { x: port.x, y: 0, z: port.z },
      tangentHeadingRadians: port.headingRadians,
    })),
  }));

  return freeze({
    schema: "singularity.model-railway-scene-source.v1",
    sourceId,
    sourceRevision: layout.revision,
    sourceRevisionId: `model-railway-layout:${layout.revision}`,
    coordinateFrame,
    spatialUnit: "metres",
    representationScale: layout.scaleId,
    table: { widthMetres: layout.tableWidth, depthMetres: layout.tableDepth },
    entities,
  });
}
