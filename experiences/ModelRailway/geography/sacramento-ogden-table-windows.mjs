import { listRailwayTablePresets } from "../layout/model-railway-benchwork.mjs";

const finite = Number.isFinite;
const EARTH_RADIUS_METRES = 6_371_008.8;
const RADIANS_PER_DEGREE = Math.PI / 180;

function interpolateCoordinate(start, end, fraction) {
  return [
    start[0] + ((end[0] - start[0]) * fraction),
    start[1] + ((end[1] - start[1]) * fraction)
  ];
}

function coordinateAtMeasure(coordinates, measures, target) {
  if (target < measures[0] - 1e-9 || target > measures.at(-1) + 1e-9) {
    throw new RangeError("Requested table route window lies outside the source route measures.");
  }
  if (target <= measures[0]) return [...coordinates[0]];
  if (target >= measures.at(-1)) return [...coordinates.at(-1)];
  for (let index = 1; index < measures.length; index++) {
    if (measures[index] < target) continue;
    const span = measures[index] - measures[index - 1];
    if (span <= 0) continue;
    const fraction = (target - measures[index - 1]) / span;
    return interpolateCoordinate(coordinates[index - 1], coordinates[index], fraction);
  }
  throw new RangeError("Could not interpolate the requested route measure.");
}

function extractRouteWindow(coordinates, measures, startKm, endKm) {
  if (!finite(startKm) || !finite(endKm) || endKm <= startKm) {
    throw new RangeError("Geographic table route measure window is invalid.");
  }
  const points = [coordinateAtMeasure(coordinates, measures, startKm)];
  for (let index = 0; index < measures.length; index++) {
    if (measures[index] > startKm + 1e-9 && measures[index] < endKm - 1e-9) {
      points.push([...coordinates[index]]);
    }
  }
  points.push(coordinateAtMeasure(coordinates, measures, endKm));
  const unique = [];
  for (const point of points) {
    const previous = unique.at(-1);
    if (!previous || Math.hypot(point[0] - previous[0], point[1] - previous[1]) > 1e-10) {
      unique.push(point);
    }
  }
  if (unique.length < 2) throw new RangeError("Geographic table route window contains fewer than two distinct points.");
  return unique;
}

function projectLocalEquirectangular(coordinates) {
  const originLongitude = coordinates.reduce((sum, point) => sum + point[0], 0) / coordinates.length;
  const originLatitude = coordinates.reduce((sum, point) => sum + point[1], 0) / coordinates.length;
  const metresPerDegreeLatitude = EARTH_RADIUS_METRES * RADIANS_PER_DEGREE;
  const metresPerDegreeLongitude = metresPerDegreeLatitude * Math.cos(originLatitude * RADIANS_PER_DEGREE);
  const points = coordinates.map(([longitude, latitude]) => ({
    x: (longitude - originLongitude) * metresPerDegreeLongitude,
    z: (latitude - originLatitude) * metresPerDegreeLatitude
  }));
  return {
    originLongitudeLatitude: [originLongitude, originLatitude],
    metresPerDegreeLongitude,
    metresPerDegreeLatitude,
    points
  };
}

/**
 * Extracts real FRA route-measure windows and maps them into the existing physical table footprints.
 * The transform is a compressed local geographic reference, not HO scale or surveyed rail geometry.
 */
export function compileSacramentoOgdenTableWindows({
  route,
  corridorPlan,
  tablePresets = listRailwayTablePresets()
} = {}) {
  if (route?.schema !== "fsm-rest.rail-corridor-route.v1"
    || route?.routeId !== "sacramento-ogden-up-freight-candidate") {
    throw new TypeError("A source-backed Sacramento–Ogden UP freight route is required.");
  }
  if (corridorPlan?.schema !== "singularity.model-railway-geographic-corridor.v1"
    || !Array.isArray(corridorPlan.tableAssignments)) {
    throw new TypeError("The Sacramento–Ogden geographic corridor plan is required.");
  }
  const geometry = route.route?.geometry;
  const coordinates = geometry?.coordinates;
  const measures = route.route?.routeMeasureKmByVertex;
  if (geometry?.type !== "LineString" || !Array.isArray(coordinates)
    || coordinates.length < 2 || !Array.isArray(measures)
    || measures.length !== coordinates.length) {
    throw new TypeError("FRA route geometry and route measures must be aligned LineString arrays.");
  }
  if (route.route?.edgeCount !== route.route?.steps?.length
    || route.route?.nodeCount !== route.route?.edgeCount + 1) {
    throw new TypeError("FRA route graph must be connected with one more node than edges.");
  }
  for (let index = 0; index < coordinates.length; index++) {
    const point = coordinates[index];
    if (!Array.isArray(point) || point.length < 2
      || !finite(point[0]) || !finite(point[1])
      || point[0] < -180 || point[0] > 180
      || point[1] < -90 || point[1] > 90) {
      throw new TypeError("FRA route geometry contains an invalid WGS84 coordinate.");
    }
    if (!finite(measures[index]) || (index > 0 && measures[index] < measures[index - 1])) {
      throw new TypeError("FRA route measures must be finite and non-decreasing.");
    }
  }

  const tables = new Map(tablePresets.map(table => [table.tableId, table]));
  const assignments = corridorPlan.tableAssignments;
  if (assignments.length !== 3 || new Set(assignments.map(item => item.tableId)).size !== 3) {
    throw new TypeError("The Sacramento–Ogden corridor must bind exactly three distinct physical table installations.");
  }

  const windows = assignments.map(assignment => {
    const table = tables.get(assignment.tableId);
    if (!table) throw new RangeError("No physical table preset exists for " + assignment.tableId + ".");
    const sourcePoints = extractRouteWindow(
      coordinates,
      measures,
      assignment.routeMeasureStartKm,
      assignment.routeMeasureEndKm
    );
    const projected = projectLocalEquirectangular(sourcePoints);
    const minX = Math.min(...projected.points.map(point => point.x));
    const maxX = Math.max(...projected.points.map(point => point.x));
    const minZ = Math.min(...projected.points.map(point => point.z));
    const maxZ = Math.max(...projected.points.map(point => point.z));
    const spanX = maxX - minX;
    const spanZ = maxZ - minZ;
    if (spanX <= 0 || spanZ <= 0) {
      throw new RangeError("Route window " + assignment.tableId + " has no two-dimensional geographic extent.");
    }
    const edgeClearanceMetres = 0.025;
    const usableWidth = table.widthMetres - (edgeClearanceMetres * 2);
    const usableDepth = table.depthMetres - (edgeClearanceMetres * 2);
    if (usableWidth <= 0 || usableDepth <= 0) {
      throw new RangeError("Physical table " + assignment.tableId + " is too small for geographic route ribbon clearance.");
    }
    const scale = Math.min(usableWidth / spanX, usableDepth / spanZ);
    const usedWidth = spanX * scale;
    const usedDepth = spanZ * scale;
    const offsetX = (table.widthMetres - usedWidth) / 2;
    const offsetZ = (table.depthMetres - usedDepth) / 2;
    const localPoints = projected.points.map(point => ({
      x: offsetX + ((point.x - minX) * scale),
      z: offsetZ + ((point.z - minZ) * scale)
    }));
    const sourceMeasureLengthKm = assignment.routeMeasureEndKm - assignment.routeMeasureStartKm;

    return {
      tableId: assignment.tableId,
      region: assignment.region,
      purpose: assignment.purpose,
      routeId: route.routeId,
      sourceCoordinateReferenceSystem: "EPSG:4326",
      localCoordinateFrameId: "railway-world",
      routeMeasureStartKm: assignment.routeMeasureStartKm,
      routeMeasureEndKm: assignment.routeMeasureEndKm,
      routeMeasureLengthKm: sourceMeasureLengthKm,
      sourcePointCount: sourcePoints.length,
      sourceGeographicCoordinates: sourcePoints,
      localPoints,
      geographicBounds: {
        minLongitude: Math.min(...sourcePoints.map(point => point[0])),
        minLatitude: Math.min(...sourcePoints.map(point => point[1])),
        maxLongitude: Math.max(...sourcePoints.map(point => point[0])),
        maxLatitude: Math.max(...sourcePoints.map(point => point[1]))
      },
      tableDimensionsMetres: {
        width: table.widthMetres,
        depth: table.depthMetres
      },
      usedFootprintMetres: { width: usedWidth, depth: usedDepth },
      tableEdgeClearanceMetres: edgeClearanceMetres,
      localEquirectangularTransform: {
        type: "local-equirectangular",
        originLongitudeLatitude: projected.originLongitudeLatitude,
        metresPerDegreeLongitude: projected.metresPerDegreeLongitude,
        metresPerDegreeLatitude: projected.metresPerDegreeLatitude,
        tableMetresPerGeographicMetre: scale,
        geographicMetresPerTableMetre: 1 / scale,
        centeringOffsetMetres: { x: offsetX, z: offsetZ }
      },
      trackGeometryBindingStatus: "compressed-geographic-reference-ribbon-ready;rail-profile-clearance-and-operating-geometry-unverified",
      evidenceClass: "compressed-fra-narn-geographic-reference-not-survey-grade-track"
    };
  });

  return {
    schema: "singularity.model-railway-sacramento-ogden-table-windows.v1",
    corridorId: corridorPlan.corridorId,
    routeId: route.routeId,
    sourceRouteGeometryLengthKm: route.route.geometryLengthKm,
    sourceRouteVertexCount: coordinates.length,
    sourceRouteEdgeCount: route.route.edgeCount,
    windows
  };
}
