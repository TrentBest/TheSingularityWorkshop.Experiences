const finite = Number.isFinite;

export function validateGeographicCorridorPlan(plan) {
  if (!plan || plan.schema !== "singularity.model-railway-geographic-corridor.v1"
    || typeof plan.corridorId !== "string" || !plan.corridorId.trim()
    || !plan.source || plan.source.coordinateReferenceSystem !== "EPSG:4326"
    || plan.source.networkSelection !== "primary-owner-up"
    || typeof plan.source.workflowRunUrl !== "string"
    || !Array.isArray(plan.segments) || plan.segments.length === 0
    || !Array.isArray(plan.tableAssignments)) {
    throw new TypeError("Geographic corridor plan is missing its schema, source, segment, or table assignments.");
  }

  const segmentIds = new Set();
  for (const segment of plan.segments) {
    if (!segment || typeof segment.segmentId !== "string" || segmentIds.has(segment.segmentId)
      || !segment.start || !segment.end
      || !finite(segment.start.longitude) || !finite(segment.start.latitude)
      || !finite(segment.end.longitude) || !finite(segment.end.latitude)
      || !finite(segment.start.snapDistanceKm) || !finite(segment.end.snapDistanceKm)
      || !Number.isSafeInteger(segment.nodeCount) || !Number.isSafeInteger(segment.edgeCount)
      || segment.nodeCount !== segment.edgeCount + 1
      || !finite(segment.networkLengthKm) || segment.networkLengthKm <= 0
      || !finite(segment.geometryLengthKm) || segment.geometryLengthKm <= 0
      || !Number.isSafeInteger(segment.sourceVertexCount) || segment.sourceVertexCount < 2) {
      throw new TypeError("Geographic corridor segment has invalid route geometry evidence.");
    }
    if (segment.start.snapDistanceKm > 5 || segment.end.snapDistanceKm > 5) {
      throw new RangeError("Geographic corridor endpoint snap exceeds the five kilometre safety bound.");
    }
    segmentIds.add(segment.segmentId);
  }

  const assignmentIds = new Set();
  for (const assignment of plan.tableAssignments) {
    if (!assignment || typeof assignment.segmentId !== "string"
      || typeof assignment.tableId !== "string" || !assignment.tableId.trim()
      || assignmentIds.has(assignment.tableId)
      || typeof assignment.region !== "string" || !assignment.region.trim()
      || !finite(assignment.routeMeasureStartKm) || !finite(assignment.routeMeasureEndKm)
      || assignment.routeMeasureStartKm < 0
      || assignment.routeMeasureEndKm < assignment.routeMeasureStartKm) {
      throw new TypeError("Geographic table assignment is malformed or duplicated.");
    }
    const segment = plan.segments.find(item => item.segmentId === assignment.segmentId);
    if (!segment) throw new RangeError("Geographic table assignment references an unknown route segment.");
    if (assignment.routeMeasureEndKm > segment.geometryLengthKm + 1e-6) {
      throw new RangeError("Geographic table assignment exceeds the compiled route geometry.");
    }
    assignmentIds.add(assignment.tableId);
  }

  return Object.freeze({
    ...plan,
    segments: plan.segments.map(segment => Object.freeze({ ...segment })),
    tableAssignments: plan.tableAssignments.map(assignment => Object.freeze({ ...assignment })),
  });
}

export function getGeographicTableAssignments(plan) {
  const validated = validateGeographicCorridorPlan(plan);
  return [...validated.tableAssignments].sort(
    (a, b) => a.routeMeasureStartKm - b.routeMeasureStartKm
  );
}


export function validateDonnerRouteSegment(segment) {
  if (!segment || segment.schema !== "fsm-rest.model-railway-projected-route-segment.v1"
    || segment.segmentId !== "donner-summit"
    || segment.coordinateReferenceSystem !== "EPSG:26910"
    || segment.terrainTileId !== "donner-summit-3dep-dem"
    || segment.terrainBoundsKind !== "heightfield-sample-centre-domain"
    || segment.geometry?.type !== "MultiLineString"
    || !Array.isArray(segment.geometry.coordinates) || segment.geometry.coordinates.length === 0
    || !Array.isArray(segment.trackEdges)
    || !segment.source || segment.source.sourceRouteCoordinateReferenceSystem !== "EPSG:4326"
    || !String(segment.source.projectionRequest ?? "").includes("outSR=26910")
    || !Number.isSafeInteger(segment.trackEdgeCount)
    || segment.trackEdgeCount !== segment.trackEdges.length
    || !Number.isSafeInteger(segment.clippedVertexCount)
    || !finite(segment.routeMeasureStartKm) || !finite(segment.routeMeasureEndKm)
    || segment.routeMeasureStartKm < 0 || segment.routeMeasureEndKm <= segment.routeMeasureStartKm
    || !finite(segment.clippedGeometryLengthMetres) || segment.clippedGeometryLengthMetres <= 0
    || !/^[a-f0-9]{64}$/.test(segment.geometrySha256 ?? "")) {
    throw new TypeError("Donner route overlay is missing its schema, projected frame, source or geometry evidence.");
  }

  const bounds = segment.terrainBounds;
  if (!bounds || !finite(bounds.minX) || !finite(bounds.minY)
    || !finite(bounds.maxX) || !finite(bounds.maxY)
    || bounds.minX >= bounds.maxX || bounds.minY >= bounds.maxY) {
    throw new TypeError("Donner route overlay terrain bounds are invalid.");
  }

  const edgeIds = new Set();
  let vertexCount = 0;
  let lengthMetres = 0;
  for (const edge of segment.trackEdges) {
    if (!Number.isSafeInteger(edge.fraArcId) || edgeIds.has(edge.fraArcId)
      || edge.rightOfWayOwner1 !== "UP"
      || edge.candidateEligibility !== "primary-owner-up") {
      throw new TypeError("Donner route overlay contains a duplicate or non-UP freight edge.");
    }
    edgeIds.add(edge.fraArcId);
  }
  for (const line of segment.geometry.coordinates) {
    if (!Array.isArray(line) || line.length < 2) {
      throw new TypeError("Donner route overlay contains an invalid clipped line.");
    }
    vertexCount += line.length;
    for (const point of line) {
      if (!Array.isArray(point) || point.length !== 2 || !finite(point[0]) || !finite(point[1])
        || point[0] < bounds.minX - 1e-6 || point[0] > bounds.maxX + 1e-6
        || point[1] < bounds.minY - 1e-6 || point[1] > bounds.maxY + 1e-6) {
        throw new RangeError("Donner route overlay point lies outside the DEM tile bounds.");
      }
    }
    for (let index = 1; index < line.length; index++) {
      lengthMetres += Math.hypot(
        line[index][0] - line[index - 1][0],
        line[index][1] - line[index - 1][1],
      );
    }
  }
  if (vertexCount !== segment.clippedVertexCount
    || Math.abs(lengthMetres - segment.clippedGeometryLengthMetres) > 0.05) {
    throw new RangeError("Donner route overlay geometry counts or length do not match its evidence.");
  }

  return Object.freeze({
    ...segment,
    geometry: Object.freeze({
      ...segment.geometry,
      coordinates: Object.freeze(segment.geometry.coordinates.map(line =>
        Object.freeze(line.map(point => Object.freeze([...point]))))),
    }),
    trackEdges: Object.freeze(segment.trackEdges.map(edge => Object.freeze({ ...edge }))),
  });
}
