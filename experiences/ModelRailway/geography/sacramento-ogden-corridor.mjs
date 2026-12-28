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
