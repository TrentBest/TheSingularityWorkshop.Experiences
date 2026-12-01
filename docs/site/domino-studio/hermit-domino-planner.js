const ORIENTATIONS = Object.freeze([0, 45, 90, 135]);

const LAYOUTS = Object.freeze({
  cascade: {
    title: "The Cascade",
    intent: "A flowing switchback path. Each turn changes the direction of travel so you can watch the chain weave across the table.",
  },
  wave: {
    title: "The Wave",
    intent: "A rolling line that rises and falls across the board. The changing angle makes the pattern feel like a travelling ripple.",
  },
  spiral: {
    title: "The Spiral",
    intent: "A path that curls inward. The center becomes the visual destination of the whole arrangement.",
  },
  branching: {
    title: "The Branching Tree",
    intent: "A central trunk with several branches. It is a layout for exploring where one trigger might split into separate paths.",
  },
  bridge: {
    title: "The Overpass",
    intent: "Two paths cross at different levels. The raised segment is an authoring concept only; physical support and clearance still need validation.",
  },
});

const ENVIRONMENTS = Object.freeze({
  workshop: {
    title: "The Workshop Table",
    description: "A warm timber workbench with measuring marks, tools, and room to experiment.",
    surface: "timber",
    accent: "brass",
  },
  tavern: {
    title: "The Tavern Table",
    description: "A candlelit game table, ready for friends to gather around the dominoes.",
    surface: "oak",
    accent: "copper",
  },
  garden: {
    title: "The Garden Courtyard",
    description: "A sheltered stone table surrounded by greenery and open air.",
    surface: "stone",
    accent: "leaf",
  },
  observatory: {
    title: "The Observatory Deck",
    description: "A dark, precise platform beneath the stars, built for ambitious patterns.",
    surface: "midnight",
    accent: "starlight",
  },
});

function point(x, z, level = 0, angle = 0) {
  return Object.freeze({ x, z, level, angle });
}

function cascade(width, depth) {
  const result = [];
  for (let z = 1; z < depth - 1; z += 2) {
    const row = Math.floor((z - 1) / 2);
    if (row % 2 === 0) {
      for (let x = 1; x < width - 1; x++) result.push(point(x, z, 0, 0));
    } else {
      for (let x = width - 2; x >= 1; x--) result.push(point(x, z, 0, 0));
    }
  }
  return result;
}

function wave(width, depth) {
  const mid = (depth - 1) / 2;
  return Array.from({ length: width - 2 }, (_, i) => {
    const x = i + 1;
    const z = Math.max(1, Math.min(depth - 2, Math.round(mid + Math.sin(i * 0.92) * Math.max(1, depth / 4))));
    const angle = i % 2 === 0 ? 45 : 135;
    return point(x, z, 0, angle);
  });
}

function spiral(width, depth) {
  const result = [];
  let left = 1, right = width - 2, top = 1, bottom = depth - 2;
  while (left <= right && top <= bottom) {
    for (let x = left; x <= right; x++) result.push(point(x, top, 0, 0));
    top++;
    for (let z = top; z <= bottom; z++) result.push(point(right, z, 0, 90));
    right--;
    if (top <= bottom) {
      for (let x = right; x >= left; x--) result.push(point(x, bottom, 0, 0));
      bottom--;
    }
    if (left <= right) {
      for (let z = bottom; z >= top; z--) result.push(point(left, z, 0, 90));
      left++;
    }
  }
  return result;
}

function branching(width, depth) {
  const cx = Math.floor(width / 2), cz = Math.floor(depth / 2);
  const result = [];
  for (let x = 1; x < width - 1; x++) result.push(point(x, cz, 0, 0));
  for (let z = 1; z < depth - 1; z++) {
    if (z !== cz) result.push(point(cx, z, 0, 90));
  }
  for (let x = 2; x < cx - 1; x++) result.push(point(x, Math.max(1, cz - 2), 0, 0));
  for (let x = cx + 2; x < width - 2; x++) result.push(point(x, Math.min(depth - 2, cz + 2), 0, 0));
  return result;
}

function bridge(width, depth) {
  const z = Math.floor(depth / 2);
  const result = [];
  for (let x = 1; x < width - 1; x++) result.push(point(x, z, 0, 0));
  const cx = Math.floor(width / 2);
  for (let dz = -1; dz <= 1; dz++) {
    if (dz !== 0) result.push(point(cx, z + dz, 1, 90));
  }
  return result;
}

export function getDominoEnvironment(key) {
  const environment = ENVIRONMENTS[key];
  if (!environment) throw new RangeError(`Unknown domino environment: ${key}`);
  return Object.freeze({ key, ...environment });
}

export function getDominoLayoutKinds() {
  return Object.freeze(Object.keys(LAYOUTS));
}

export function createHermitLayout(key, { width = 12, depth = 8, maximumLevels = 3 } = {}) {
  if (!LAYOUTS[key]) throw new RangeError(`Unknown domino layout: ${key}`);
  if (!Number.isInteger(width) || width < 5 || width > 64) throw new RangeError("Width must be an integer from 5 through 64.");
  if (!Number.isInteger(depth) || depth < 5 || depth > 64) throw new RangeError("Depth must be an integer from 5 through 64.");
  if (!Number.isInteger(maximumLevels) || maximumLevels < 1 || maximumLevels > 64) throw new RangeError("Maximum levels must be from 1 through 64.");

  const builders = { cascade, wave, spiral, branching, bridge };
  const raw = builders[key](width, depth);
  const seen = new Set();
  const tiles = [];
  for (const tile of raw) {
    if (tile.x < 0 || tile.x >= width || tile.z < 0 || tile.z >= depth || tile.level >= maximumLevels) continue;
    const identity = `${tile.x}:${tile.z}:${tile.level}`;
    if (seen.has(identity)) continue;
    seen.add(identity);
    tiles.push(tile);
  }
  if (tiles.length === 0) throw new Error("The layout generator produced no dominoes.");
  return Object.freeze({
    schema: "singularity.hermit-domino-layout.v1",
    key,
    title: LAYOUTS[key].title,
    intent: LAYOUTS[key].intent,
    width,
    depth,
    maximumLevels,
    tiles: Object.freeze(tiles),
  });
}

export function createHermitComposition(layoutKey, environmentKey, dimensions = {}) {
  const layout = createHermitLayout(layoutKey, dimensions);
  const environment = getDominoEnvironment(environmentKey);
  return Object.freeze({
    schema: "singularity.hermit-domino-composition.v1",
    creator: "hermit-local-layout-planner",
    layout,
    environment,
    note: `I chose ${layout.title.toLowerCase()} for ${environment.title.toLowerCase()}. ${layout.intent}`,
    executionBoundary: "procedural layout proposal only; no rigid-body simulation or toppling result is claimed",
  });
}

export function exportDominoGrid(layout, { cellWidthMeters = 0.05, cellDepthMeters = 0.05 } = {}) {
  if (!layout || !Array.isArray(layout.tiles)) throw new TypeError("A generated domino layout is required.");
  const masks = Array(layout.width * layout.depth).fill(0n);
  const orientations = Array(layout.width * layout.depth * layout.maximumLevels).fill(0);
  const radians = ORIENTATIONS.map(degrees => degrees * Math.PI / 180);
  for (const tile of layout.tiles) {
    const cell = tile.z * layout.width + tile.x;
    masks[cell] |= 1n << BigInt(tile.level);
    orientations[cell * layout.maximumLevels + tile.level] = ORIENTATIONS.indexOf(tile.angle) + 1;
  }
  return Object.freeze({
    schema: "singularity.domino-layout.v1",
    width: layout.width,
    depth: layout.depth,
    maximumLevels: layout.maximumLevels,
    cellWidthMeters,
    cellDepthMeters,
    orientationRadians: radians,
    occupancyMasks: masks.map(mask => mask.toString()),
    orientations,
    interpretation: "Hermit-generated procedural top-down layout",
    coordinateFrameId: "domino-studio-grid-v1",
    units: "meters",
    validationScope: "authoring data only; no 3D collision, support, or physics proof",
  });
}
