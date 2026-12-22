import { createHoTrackMesh } from "./model-railway-track-mesh.mjs";

const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};

/**
 * Resolves semantic track entities into local parametric mesh assets.
 * Geometry profiles are explicit inputs keyed by stable track part ID; this
 * adapter never invents manufacturer dimensions or Renderer resource IDs.
 */
export function compileModelRailwayTrackAssets(sceneSnapshot, geometryByPartId) {
  if (!sceneSnapshot || sceneSnapshot.schema !== "singularity.model-railway-scene-source.v1"
    || !Number.isSafeInteger(sceneSnapshot.sourceRevision) || sceneSnapshot.sourceRevision < 1
    || typeof sceneSnapshot.sourceId !== "string" || !sceneSnapshot.sourceId.trim()
    || !Array.isArray(sceneSnapshot.entities)) {
    throw new TypeError("A revisioned Model Railway scene-source snapshot is required.");
  }
  if (sceneSnapshot.representationScale !== "HO") {
    throw new RangeError("The current track mesh compiler supports HO representation only.");
  }
  if (!geometryByPartId || typeof geometryByPartId !== "object" || Array.isArray(geometryByPartId)) {
    throw new TypeError("An explicit track geometry registry keyed by part ID is required.");
  }

  const seen = new Set();
  const assets = sceneSnapshot.entities.map(entity => {
    if (!entity || entity.semanticRole !== "track-piece"
      || typeof entity.entityId !== "string" || !entity.entityId.trim()
      || typeof entity.trackPartId !== "string" || !entity.trackPartId.trim()) {
      throw new TypeError("Every scene entity must identify a track placement and track part.");
    }
    if (seen.has(entity.entityId)) throw new RangeError(`Duplicate track entity '${entity.entityId}'.`);
    seen.add(entity.entityId);
    if (entity.scaleId !== "HO") throw new RangeError(`Track entity '${entity.entityId}' is not HO.`);
    const profile = geometryByPartId[entity.trackPartId];
    if (!profile) throw new RangeError(`No explicit geometry profile exists for track part '${entity.trackPartId}'.`);
    return {
      entityId: entity.entityId,
      trackPartId: entity.trackPartId,
      mesh: createHoTrackMesh(profile),
    };
  });

  return freeze({
    schema: "singularity.model-railway-track-assets.v1",
    sourceId: sceneSnapshot.sourceId,
    sourceRevision: sceneSnapshot.sourceRevision,
    sourceRevisionId: sceneSnapshot.sourceRevisionId,
    coordinateFrame: "track-piece-local",
    spatialUnit: "metres",
    representationScale: "HO",
    assets,
    evidenceClass: "explicit-parametric-assets-not-manufacturer-product-geometry",
  });
}
