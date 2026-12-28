import { createHash } from "node:crypto";
import { inflateSync } from "node:zlib";

function finite(value) {
  return Number.isFinite(value);
}

function sampleIndices(size, step) {
  const result = [];
  for (let value = 0; value < size - 1; value += step) result.push(value);
  if (result.at(-1) !== size - 1) result.push(size - 1);
  return result;
}

/**
 * Builds a decimated, display-only relief mesh from the source-backed Physics Float32 heightfield.
 * Source elevations and unit provenance remain in metadata; vertical display normalization is not
 * a physical elevation transform and must not be used for rail grades, collision or survey claims.
 */
export function createGeographicTerrainReliefMesh({
  heightFieldSource,
  widthMetres,
  depthMetres,
  displayReliefHeightMetres = 0.18,
  sampleStep = 4,
  edgeMarginMetres = 0.04,
  baseOffsetMetres = 0.004
} = {}) {
  if (heightFieldSource?.schema !== "physics.terrain-heightfield-source-sample.v2") {
    throw new TypeError("A Physics v2 Float32 terrain heightfield source is required.");
  }
  const grid = heightFieldSource.heightField;
  if (grid?.encoding !== "zlib-base64-f32le"
    || grid?.rowOrder !== "south-to-north"
    || grid?.columnOrder !== "west-to-east"
    || grid?.originIsCellCentre !== true) {
    throw new TypeError("Terrain source encoding or sample order is unsupported.");
  }
  if (grid.coordinateFrameId !== "EPSG:26910"
    || grid.linearUnit !== "metre"
    || typeof grid.verticalUnit !== "string" || !grid.verticalUnit.trim()
    || typeof grid.verticalDatum !== "string" || !grid.verticalDatum.trim()
    || typeof grid.positiveVerticalDirection !== "string" || !grid.positiveVerticalDirection.trim()) {
    throw new TypeError("Terrain coordinate and unit provenance must be explicit.");
  }
  for (const [value, name] of [
    [widthMetres, "widthMetres"],
    [depthMetres, "depthMetres"],
    [displayReliefHeightMetres, "displayReliefHeightMetres"],
    [sampleStep, "sampleStep"],
    [edgeMarginMetres, "edgeMarginMetres"],
    [baseOffsetMetres, "baseOffsetMetres"]
  ]) {
    if (!finite(value) || value <= 0) throw new RangeError(name + " must be finite and positive.");
  }
  if (!Number.isInteger(sampleStep)) throw new RangeError("sampleStep must be an integer.");
  const width = grid.width;
  const height = grid.height;
  if (!Number.isInteger(width) || !Number.isInteger(height) || width < 2 || height < 2) {
    throw new TypeError("Terrain source dimensions must be integer dimensions of at least 2×2.");
  }
  if (!finite(grid.cellWidth) || grid.cellWidth <= 0
    || !finite(grid.cellHeight) || grid.cellHeight <= 0
    || !finite(grid.originX) || !finite(grid.originY)) {
    throw new TypeError("Terrain source sample geometry is invalid.");
  }

  const compressed = Buffer.from(grid.dataBase64 ?? "", "base64");
  const compressedDigest = createHash("sha256").update(compressed).digest("hex");
  if (compressedDigest !== grid.dataSha256) {
    throw new Error("Terrain source compressed payload SHA-256 does not match its manifest.");
  }
  const raw = inflateSync(compressed);
  const sampleCount = width * height;
  if (raw.length !== sampleCount * Float32Array.BYTES_PER_ELEMENT) {
    throw new Error("Terrain source Float32 payload length does not match its grid dimensions.");
  }
  const rawDigest = createHash("sha256").update(raw).digest("hex");
  if (rawDigest !== grid.uncompressedDataSha256) {
    throw new Error("Terrain source uncompressed payload SHA-256 does not match its manifest.");
  }

  const values = new Float32Array(sampleCount);
  let minimumElevation = Number.POSITIVE_INFINITY;
  let maximumElevation = Number.NEGATIVE_INFINITY;
  for (let index = 0; index < sampleCount; index++) {
    const value = raw.readFloatLE(index * Float32Array.BYTES_PER_ELEMENT);
    if (!Number.isFinite(value)) throw new Error("Terrain source contains a non-finite Float32 sample.");
    values[index] = value;
    minimumElevation = Math.min(minimumElevation, value);
    maximumElevation = Math.max(maximumElevation, value);
  }
  if (!(maximumElevation > minimumElevation)
    || !finite(grid.minimumElevation) || !finite(grid.maximumElevation)
    || Math.abs(minimumElevation - grid.minimumElevation) > 1e-3
    || Math.abs(maximumElevation - grid.maximumElevation) > 1e-3) {
    throw new Error("Terrain source elevation range does not match its manifest.");
  }

  const sourceSpanX = (width - 1) * grid.cellWidth;
  const sourceSpanZ = (height - 1) * grid.cellHeight;
  const expectedSampleBounds = {
    minX: grid.originX,
    minY: grid.originY,
    maxX: grid.originX + sourceSpanX,
    maxY: grid.originY + sourceSpanZ
  };
  for (const key of ["minX", "minY", "maxX", "maxY"]) {
    if (!finite(grid.sampleBounds?.[key])
      || Math.abs(grid.sampleBounds[key] - expectedSampleBounds[key]) > 1e-6) {
      throw new Error("Terrain source sample bounds do not match its cell-centre geometry.");
    }
  }
  const usableWidth = widthMetres - (edgeMarginMetres * 2);
  const usableDepth = depthMetres - (edgeMarginMetres * 2);
  if (usableWidth <= 0 || usableDepth <= 0) {
    throw new RangeError("Terrain display panel is too small for its edge margin.");
  }
  const horizontalScale = Math.min(usableWidth / sourceSpanX, usableDepth / sourceSpanZ);
  const usedWidth = sourceSpanX * horizontalScale;
  const usedDepth = sourceSpanZ * horizontalScale;
  const offsetX = (widthMetres - usedWidth) / 2;
  const offsetZ = (depthMetres - usedDepth) / 2;
  const columns = sampleIndices(width, sampleStep);
  const rows = sampleIndices(height, sampleStep);
  const positions = [];
  const indices = [];
  for (let rowIndex = 0; rowIndex < rows.length; rowIndex++) {
    const sourceRow = rows[rowIndex];
    for (let columnIndex = 0; columnIndex < columns.length; columnIndex++) {
      const sourceColumn = columns[columnIndex];
      const sourceValue = values[(sourceRow * width) + sourceColumn];
      const normalizedElevation = (sourceValue - minimumElevation) / (maximumElevation - minimumElevation);
      positions.push(
        offsetX + (sourceColumn * grid.cellWidth * horizontalScale),
        baseOffsetMetres + (normalizedElevation * displayReliefHeightMetres),
        offsetZ + (sourceRow * grid.cellHeight * horizontalScale)
      );
    }
  }
  const meshWidth = columns.length;
  const meshHeight = rows.length;
  for (let row = 0; row < meshHeight - 1; row++) {
    for (let column = 0; column < meshWidth - 1; column++) {
      const southWest = (row * meshWidth) + column;
      const southEast = southWest + 1;
      const northWest = southWest + meshWidth;
      const northEast = northWest + 1;
      indices.push(southWest, northWest, southEast, southEast, northWest, northEast);
    }
  }

  return {
    schema: "experiences.model-railway-geographic-terrain-relief-mesh.v1",
    tileId: heightFieldSource.tileId,
    sourceRasterSha256: heightFieldSource.source?.rasterSha256 ?? null,
    sourceDataSha256: grid.dataSha256,
    sourceDimensions: { width, height },
    sourceSampleBounds: expectedSampleBounds,
    sourceOriginIsCellCentre: grid.originIsCellCentre,
    sourceCoordinateFrameId: grid.coordinateFrameId,
    horizontalUnit: grid.linearUnit,
    verticalUnit: grid.verticalUnit,
    verticalDatum: grid.verticalDatum,
    positiveVerticalDirection: grid.positiveVerticalDirection,
    sourceElevationRange: { minimum: minimumElevation, maximum: maximumElevation },
    sourceCellSpacing: { x: grid.cellWidth, z: grid.cellHeight },
    displayTransform: {
      type: "normalized-source-elevation-range-to-display-relief",
      physicalScaleValidated: false,
      displayReliefHeightMetres,
      baseOffsetMetres,
      note: "Presentation-only relief normalization. Do not use for rail grades, physics, collision, surveyed elevation, or physical scale."
    },
    horizontalTransform: {
      type: "uniform-horizontal-fit-to-display-panel",
      sourceSpanMetres: { x: sourceSpanX, z: sourceSpanZ },
      panelSizeMetres: { width: widthMetres, depth: depthMetres },
      usedFootprintMetres: { width: usedWidth, depth: usedDepth },
      edgeMarginMetres,
      metresToDisplayMetres: horizontalScale
    },
    decimation: {
      sourceSampleStep: sampleStep,
      outputColumns: meshWidth,
      outputRows: meshHeight,
      displayVertexCount: meshWidth * meshHeight,
      displayTriangleCount: indices.length / 3,
      approximateDisplayCellSpacingMetres: {
        x: sampleStep * grid.cellWidth * horizontalScale,
        z: sampleStep * grid.cellHeight * horizontalScale
      }
    },
    positions,
    indices
  };
}
