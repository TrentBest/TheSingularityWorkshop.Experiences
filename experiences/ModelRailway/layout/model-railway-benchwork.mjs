const finite = Number.isFinite;

const LUMBER = Object.freeze({
  materialId: "softwood-framing-lumber",
  nominalSize: "2x4",
  actualWidthMetres: 0.0381,
  actualDepthMetres: 0.0889,
  evidence: "common-north-american-dressed-lumber-nominal-2x4-actual-1.5x3.5-inches",
});

const PLYWOOD = Object.freeze({
  materialId: "structural-plywood-visualization-assumption",
  sheetWidthMetres: 1.2192,
  sheetLengthMetres: 2.4384,
  thicknessMetres: 0.018,
  evidence: "4x8-ft-sheet-footprint; 18-mm-thickness-is-an-explicit-design-assumption-not-a-grade-or-product-specification",
});

const TABLES = Object.freeze({
  "home-compact": Object.freeze({
    tableId: "home-compact",
    name: "Compact home railroad",
    widthMetres: 1.8288,
    depthMetres: 0.9144,
    heightMetres: 0.762,
    moduleWidthMetres: 1.8288,
    joistSpacingMetres: 0.4064,
    legInsetMetres: 0.0762,
    operatingRole: "starter-continuous-running",
    description: "A six-by-three-foot domestic hobby bench with a compact continuous-running railroad.",
  }),
  "intermediate-scenic": Object.freeze({
    tableId: "intermediate-scenic",
    name: "Intermediate scenic railroad",
    widthMetres: 2.4384,
    depthMetres: 1.2192,
    heightMetres: 0.762,
    moduleWidthMetres: 1.2192,
    joistSpacingMetres: 0.4064,
    legInsetMetres: 0.0762,
    operatingRole: "scenic-mainline-and-industries",
    description: "A four-by-eight-foot scenic layout with grades, bridges, tunnels, and multiple industries.",
  }),
  "freight-yard": Object.freeze({
    tableId: "freight-yard",
    name: "Freight yard operations railroad",
    widthMetres: 4.8768,
    depthMetres: 2.4384,
    heightMetres: 0.762,
    moduleWidthMetres: 1.2192,
    joistSpacingMetres: 0.4064,
    legInsetMetres: 0.1016,
    operatingRole: "classification-yard-and-traffic-management",
    description: "A modular sixteen-by-eight-foot exhibition-style freight yard and operating railroad.",
  }),
});

function positive(value, name) {
  if (!finite(value) || value <= 0) throw new RangeError(name + " must be finite and positive.");
}

function member(id, kind, materialId, center, size, supports = []) {
  return Object.freeze({
    memberId: id, kind, materialId,
    center: Object.freeze(center),
    size: Object.freeze(size),
    supports: Object.freeze([...supports]),
  });
}

function positionsAcross(length, spacing) {
  const result = [];
  for (let value = spacing; value < length - spacing * 0.25; value += spacing) result.push(value);
  return result;
}

/**
 * Creates an inspectable, individual-member benchwork and plywood assembly.
 * This is a visualization/assembly model, not structural engineering certification.
 */
export function createRailwayBenchworkAssembly(tableId) {
  const table = TABLES[tableId];
  if (!table) throw new RangeError("Unknown railway table preset: " + tableId);
  const { widthMetres: width, depthMetres: depth, heightMetres: height } = table;
  positive(width, "Table width");
  positive(depth, "Table depth");
  positive(height, "Table height");

  const lumberWidth = LUMBER.actualWidthMetres;
  const lumberDepth = LUMBER.actualDepthMetres;
  const deckThickness = PLYWOOD.thicknessMetres;
  const frameTop = height - deckThickness;
  const frameCenterY = frameTop - lumberDepth / 2;
  const frameBottom = frameTop - lumberDepth;
  const members = [];
  const panels = [];
  const supports = [];
  const add = (item) => { members.push(item); return item.memberId; };

  const front = add(member(tableId + ":frame:front", "perimeter-rail", LUMBER.materialId,
    { x: width / 2, y: frameCenterY, z: lumberWidth / 2 },
    { x: width, y: lumberDepth, z: lumberWidth }));
  const back = add(member(tableId + ":frame:back", "perimeter-rail", LUMBER.materialId,
    { x: width / 2, y: frameCenterY, z: depth - lumberWidth / 2 },
    { x: width, y: lumberDepth, z: lumberWidth }));
  const left = add(member(tableId + ":frame:left", "perimeter-rail", LUMBER.materialId,
    { x: lumberWidth / 2, y: frameCenterY, z: depth / 2 },
    { x: lumberWidth, y: lumberDepth, z: depth - 2 * lumberWidth }));
  const right = add(member(tableId + ":frame:right", "perimeter-rail", LUMBER.materialId,
    { x: width - lumberWidth / 2, y: frameCenterY, z: depth / 2 },
    { x: lumberWidth, y: lumberDepth, z: depth - 2 * lumberWidth }));

  const joistXs = positionsAcross(width, table.joistSpacingMetres);
  const joistIds = [];
  for (let i = 0; i < joistXs.length; i++) {
    joistIds.push(add(member(tableId + ":joist:" + String(i + 1).padStart(2, "0"), "cross-joist", LUMBER.materialId,
      { x: joistXs[i], y: frameCenterY, z: depth / 2 },
      { x: lumberWidth, y: lumberDepth, z: depth - 2 * lumberWidth }, [front, back])));
  }

  const legXs = [...new Set([table.legInsetMetres, width - table.legInsetMetres])];
  const legZs = [...new Set([table.legInsetMetres, depth - table.legInsetMetres])];
  let legIndex = 0;
  const legIds = [];
  for (const x of legXs) for (const z of legZs) {
    legIndex++;
    legIds.push(add(member(tableId + ":leg:" + String(legIndex).padStart(2, "0"), "table-leg", LUMBER.materialId,
      { x, y: frameBottom / 2, z },
      { x: lumberWidth, y: frameBottom, z: lumberWidth }, [front, back, left, right])));
  }

  // Add intermediate support legs on the large table's long sides at module boundaries.
  if (width > 3) {
    for (const x of positionsAcross(width, table.moduleWidthMetres)) {
      for (const z of legZs) {
        legIndex++;
        legIds.push(add(member(tableId + ":leg:" + String(legIndex).padStart(2, "0"), "table-leg", LUMBER.materialId,
          { x, y: frameBottom / 2, z },
          { x: lumberWidth, y: frameBottom, z: lumberWidth }, [front, back])));
      }
    }
  }

  const sheetRows = Math.ceil(depth / PLYWOOD.sheetWidthMetres);
  const sheetColumns = Math.ceil(width / PLYWOOD.sheetLengthMetres);
  for (let row = 0; row < sheetRows; row++) {
    for (let column = 0; column < sheetColumns; column++) {
      const x0 = column * PLYWOOD.sheetLengthMetres;
      const z0 = row * PLYWOOD.sheetWidthMetres;
      const panelWidth = Math.min(PLYWOOD.sheetLengthMetres, width - x0);
      const panelDepth = Math.min(PLYWOOD.sheetWidthMetres, depth - z0);
      const panelId = tableId + ":plywood:" + String(panels.length + 1).padStart(2, "0");
      panels.push(Object.freeze({
        panelId, materialId: PLYWOOD.materialId,
        center: Object.freeze({ x: x0 + panelWidth / 2, y: height - deckThickness / 2, z: z0 + panelDepth / 2 }),
        size: Object.freeze({ x: panelWidth, y: deckThickness, z: panelDepth }),
        supports: Object.freeze([front, back, left, right, ...joistIds]),
        sheetFootprintMetres: Object.freeze({ width: panelWidth, length: panelDepth }),
        cutFromStandardSheet: panelWidth < PLYWOOD.sheetLengthMetres || panelDepth < PLYWOOD.sheetWidthMetres,
      }));
    }
  }

  for (const panel of panels) supports.push(Object.freeze({
    supportedId: panel.panelId,
    supportIds: panel.supports,
    relationship: "plywood-rests-on-benchwork",
  }));

  return Object.freeze({
    schema: "singularity.model-railway-benchwork.v1",
    table: Object.freeze({ ...table }),
    coordinateFrame: "railway-world",
    spatialUnit: "metres",
    deckTopElevationMetres: height,
    frameBottomElevationMetres: frameBottom,
    materials: Object.freeze({ framing: LUMBER, plywood: PLYWOOD }),
    members: Object.freeze(members),
    plywoodPanels: Object.freeze(panels),
    supportRelationships: Object.freeze(supports),
    moduleBoundariesMetres: Object.freeze(positionsAcross(width, table.moduleWidthMetres)),
    evidenceClass: "inspectable-parametric-hobby-benchwork-not-structural-engineering-certification",
  });
}

export function listRailwayTablePresets() {
  return Object.freeze(Object.values(TABLES).map(table => Object.freeze({ ...table })));
}
