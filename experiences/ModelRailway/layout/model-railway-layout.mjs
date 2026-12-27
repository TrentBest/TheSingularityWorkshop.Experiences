const TAU = Math.PI * 2;

const finite = value => Number.isFinite(value);
const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};
const normalizeAngle = angle => ((angle % TAU) + TAU) % TAU;
const angleDistance = (a, b) => {
  const delta = normalizeAngle(a - b);
  return Math.min(delta, TAU - delta);
};
const rotate = (point, angle) => ({
  x: point.x * Math.cos(angle) - point.z * Math.sin(angle),
  z: point.x * Math.sin(angle) + point.z * Math.cos(angle),
});
const distance = (a, b) => Math.hypot(a.x - b.x, a.z - b.z);

export function createTrackPieceDefinition(input) {
  if (!input || typeof input !== "object") throw new TypeError("Track piece definition is required.");
  const { partId, scaleId, ports, bounds } = input;
  if (typeof partId !== "string" || !partId.trim()) throw new TypeError("A stable track part identity is required.");
  if (typeof scaleId !== "string" || !scaleId.trim()) throw new TypeError("A scale identity is required.");
  if (!Array.isArray(ports) || ports.length < 2) throw new RangeError("A track piece needs at least two connector ports.");
  if (!bounds || ![bounds.minX, bounds.minZ, bounds.maxX, bounds.maxZ].every(finite)
    || bounds.minX >= bounds.maxX || bounds.minZ >= bounds.maxZ) {
    throw new RangeError("Track piece bounds must be finite and non-empty.");
  }
  const ids = new Set();
  for (const port of ports) {
    if (!port || typeof port.id !== "string" || !port.id.trim() || ids.has(port.id)
      || !finite(port.x) || !finite(port.z) || !finite(port.headingRadians)) {
      throw new TypeError("Track ports need unique IDs and finite local position/heading values.");
    }
    ids.add(port.id);
  }
  return freeze({ partId, scaleId, ports: ports.map(port => ({ ...port, headingRadians: normalizeAngle(port.headingRadians) })), bounds: { ...bounds } });
}

export function createTrackLayout({ scaleId = "HO", revision = 1, tableWidth, tableDepth, placements = [] }) {
  if (typeof scaleId !== "string" || !scaleId.trim()) throw new TypeError("Layout scale identity is required.");
  if (!Number.isSafeInteger(revision) || revision < 1) throw new RangeError("Layout revision must be a positive safe integer.");
  if (!finite(tableWidth) || tableWidth <= 0 || !finite(tableDepth) || tableDepth <= 0) {
    throw new RangeError("Table dimensions must be finite positive values in metres.");
  }
  if (!Array.isArray(placements)) throw new TypeError("Placements must be an array.");
  const snapshot = { schema: "singularity.model-railway-layout.v1", revision, scaleId, units: "metres", tableWidth, tableDepth, placements: placements.map(p => ({ ...p, position: { ...p.position } })) };
  const result = validateTrackLayout(snapshot);
  if (result.errors.length) throw new RangeError(result.errors.map(e => e.message).join(" "));
  return freeze(snapshot);
}

export function getWorldPorts(placement) {
  const angle = placement.rotationRadians;
  return placement.definition.ports.map(port => {
    const local = rotate(port, angle);
    return {
      placementId: placement.placementId,
      portId: port.id,
      x: local.x + placement.position.x,
      z: local.z + placement.position.z,
      headingRadians: normalizeAngle(port.headingRadians + angle),
    };
  });
}

function placementBounds(placement) {
  const b = placement.definition.bounds;
  const corners = [
    { x: b.minX, z: b.minZ }, { x: b.minX, z: b.maxZ },
    { x: b.maxX, z: b.minZ }, { x: b.maxX, z: b.maxZ },
  ].map(p => {
    const r = rotate(p, placement.rotationRadians);
    return { x: r.x + placement.position.x, z: r.z + placement.position.z };
  });
  return {
    minX: Math.min(...corners.map(p => p.x)), maxX: Math.max(...corners.map(p => p.x)),
    minZ: Math.min(...corners.map(p => p.z)), maxZ: Math.max(...corners.map(p => p.z)),
  };
}

export function validateTrackLayout(layout, { snapTolerance = 0.002, headingToleranceRadians = 0.04 } = {}) {
  const errors = [];
  if (!layout || !Array.isArray(layout.placements)) return { valid: false, errors: [{ path: "$", message: "A layout with placements is required." }] };
  const ids = new Set();
  const worldBounds = [];
  for (const [index, placement] of layout.placements.entries()) {
    const path = `$.placements[${index}]`;
    if (!placement || typeof placement.placementId !== "string" || !placement.placementId.trim()) {
      errors.push({ path, message: "Placement identity is required." }); continue;
    }
    if (ids.has(placement.placementId)) errors.push({ path, message: "Duplicate placement identity." });
    ids.add(placement.placementId);
    if (!placement.definition || placement.definition.scaleId !== layout.scaleId) {
      errors.push({ path, message: "Track piece scale does not match the layout scale." }); continue;
    }
    if (!placement.position || !finite(placement.position.x) || !finite(placement.position.z) || !finite(placement.rotationRadians)) {
      errors.push({ path, message: "Placement pose must be finite." }); continue;
    }
    const b = placementBounds(placement);
    worldBounds.push({ placementId: placement.placementId, bounds: b });
    if (b.minX < -snapTolerance || b.minZ < -snapTolerance || b.maxX > layout.tableWidth + snapTolerance || b.maxZ > layout.tableDepth + snapTolerance) {
      errors.push({ path, message: "Track piece extends beyond the table boundary." });
    }
  }
  const ports = layout.placements.flatMap(getWorldPorts);
  const connections = new Map();
  const paired = new Set();
  for (let i = 0; i < ports.length; i++) {
    for (let j = i + 1; j < ports.length; j++) {
      const a = ports[i], b = ports[j];
      if (a.placementId === b.placementId || distance(a, b) > snapTolerance) continue;
      const keyA = `${a.placementId}/${a.portId}`, keyB = `${b.placementId}/${b.portId}`;
      if (angleDistance(a.headingRadians, normalizeAngle(b.headingRadians + Math.PI)) > headingToleranceRadians) {
        errors.push({ path: keyA, message: `Connector meets ${keyB} with incompatible heading.` });
        continue;
      }
      if (paired.has(keyA) || paired.has(keyB)) {
        errors.push({ path: keyA, message: "A connector cannot connect to more than one track port." });
        continue;
      }
      paired.add(keyA); paired.add(keyB);
      connections.set(keyA, keyB); connections.set(keyB, keyA);
    }
  }
  // Bounding envelopes necessarily overlap at a joined connector (especially
  // where a turnout's broad envelope meets each branch). Keep rejecting unrelated
  // overlaps; only directly connected placement pairs receive this coarse-envelope
  // exemption. Exact rail-to-rail clearance remains a later geometry-level check.
  const connectedPlacementPairs = new Set();
  for (const [from, to] of connections) {
    const a = from.slice(0, from.lastIndexOf("/"));
    const b = to.slice(0, to.lastIndexOf("/"));
    connectedPlacementPairs.add([a, b].sort().join("|"));
  }
  for (let i = 0; i < worldBounds.length; i++) {
    for (let j = i + 1; j < worldBounds.length; j++) {
      const a = worldBounds[i], b = worldBounds[j];
      if (connectedPlacementPairs.has([a.placementId, b.placementId].sort().join("|"))) continue;
      const overlapX = Math.min(a.bounds.maxX, b.bounds.maxX) - Math.max(a.bounds.minX, b.bounds.minX);
      const overlapZ = Math.min(a.bounds.maxZ, b.bounds.maxZ) - Math.max(a.bounds.minZ, b.bounds.minZ);
      if (overlapX > snapTolerance && overlapZ > snapTolerance) {
        errors.push({
          path: a.placementId,
          message: `Track envelope overlaps placement '${b.placementId}'; clearance is not satisfied.`,
        });
      }
    }
  }
  return { valid: errors.length === 0, errors, connectedPortCount: paired.size, totalPortCount: ports.length, connections };
}

export function proposeSnapPlacement(layout, definition, {
  placementId, targetPlacementId, targetPortId, candidatePortId,
}) {
  if (!layout || !Array.isArray(layout.placements)) throw new TypeError("A layout snapshot is required.");
  if (!definition || definition.scaleId !== layout.scaleId) throw new RangeError("Track piece scale does not match the layout.");
  if (layout.placements.some(p => p.placementId === placementId)) throw new RangeError("Placement identity already exists.");
  const targetPlacement = layout.placements.find(p => p.placementId === targetPlacementId);
  if (!targetPlacement) throw new RangeError("Target placement does not exist.");
  const target = getWorldPorts(targetPlacement).find(p => p.portId === targetPortId);
  const candidate = definition.ports.find(p => p.id === candidatePortId);
  if (!target || !candidate) throw new RangeError("Target or candidate connector does not exist.");
  const rotationRadians = normalizeAngle(target.headingRadians + Math.PI - candidate.headingRadians);
  const rotatedCandidate = rotate(candidate, rotationRadians);
  const placement = {
    placementId, definition,
    rotationRadians,
    position: { x: target.x - rotatedCandidate.x, z: target.z - rotatedCandidate.z },
  };
  const proposal = { schema: "singularity.model-railway-placement-proposal.v1", placement, target: { placementId: targetPlacementId, portId: targetPortId }, candidatePortId };
  const preview = { ...layout, placements: [...layout.placements, placement] };
  const validation = validateTrackLayout(preview);
  return freeze({ ...proposal, valid: validation.valid, errors: validation.errors });
}

export function commitTrackPlacement(layout, proposal) {
  if (!proposal || proposal.schema !== "singularity.model-railway-placement-proposal.v1" || !proposal.valid) {
    throw new RangeError("Only a valid, explicitly accepted placement proposal can be committed.");
  }
  return createTrackLayout({ ...layout, revision: layout.revision + 1, placements: [...layout.placements, proposal.placement] });
}

export function isSingleClosedLoop(layout, options) {
  const validation = validateTrackLayout(layout, options);
  if (!validation.valid || layout.placements.length < 3) return false;
  if (layout.placements.some(p => p.definition.ports.length !== 2)) return false;
  if (validation.connectedPortCount !== validation.totalPortCount) return false;
  const adjacency = new Map(layout.placements.map(p => [p.placementId, new Set()]));
  for (const [from, to] of validation.connections) {
    const a = from.slice(0, from.lastIndexOf("/"));
    const b = to.slice(0, to.lastIndexOf("/"));
    adjacency.get(a)?.add(b);
  }
  const visited = new Set();
  const pending = [layout.placements[0].placementId];
  while (pending.length) {
    const current = pending.pop();
    if (visited.has(current)) continue;
    visited.add(current);
    for (const next of adjacency.get(current) ?? []) if (!visited.has(next)) pending.push(next);
  }
  return visited.size === layout.placements.length && [...adjacency.values()].every(neighbours => neighbours.size === 2);
}
