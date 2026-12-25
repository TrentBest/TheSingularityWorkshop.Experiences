const everyTier = Object.freeze(["near", "mid", "far"]);

function boxGeometry(size) {
  const x = size.x / 2, y = size.y / 2, z = size.z / 2;
  return {
    positions: [
      -x,-y,-z, x,-y,-z, x,y,-z, -x,y,-z,
      -x,-y,z, x,-y,z, x,y,z, -x,y,z,
    ],
    indices: [
      0,2,1, 0,3,2, 4,5,6, 4,6,7,
      0,1,5, 0,5,4, 1,2,6, 1,6,5,
      2,3,7, 2,7,6, 3,0,4, 3,4,7,
    ],
  };
}

function translated(center) {
  return [1,0,0,0, 0,1,0,0, 0,0,1,0, center.x,center.y,center.z,1];
}

/**
 * Converts the parametric benchwork assembly into ordinary Renderer parts.
 * Each joist, rail, leg, and plywood panel remains independently inspectable.
 */
export function createRailwayBenchworkRenderParts(assembly) {
  if (!assembly || assembly.schema !== "singularity.model-railway-benchwork.v1") {
    throw new TypeError("A validated Model Railway benchwork assembly is required.");
  }
  const components = [
    ...assembly.members.map(item => ({
      id: item.memberId,
      role: item.kind === "table-leg" ? "benchwork-leg" :
        item.kind === "cross-joist" ? "benchwork-joist" : "benchwork-perimeter-rail",
      materialKey: "benchwork-lumber",
      center: item.center,
      size: item.size,
    })),
    ...assembly.plywoodPanels.map(item => ({
      id: item.panelId,
      role: "benchwork-plywood-deck",
      materialKey: "benchwork-plywood",
      center: item.center,
      size: item.size,
    })),
  ];
  return Object.freeze(components.map((item, index) => {
    const geometry = boxGeometry(item.size);
    return Object.freeze({
      entityKey: "railway-benchwork-" + assembly.table.tableId,
      entityIdentity: 50,
      partKey: item.id,
      partIdentity: index + 1,
      semanticRole: item.role,
      materialKey: item.materialKey,
      positions: Object.freeze(geometry.positions),
      indices: Object.freeze(geometry.indices),
      worldTransform: Object.freeze(translated(item.center)),
      detailTiers: everyTier,
    });
  }));
}
