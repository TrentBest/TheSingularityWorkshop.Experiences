const INCHES_TO_METRES = 0.0254;
const EVERY_TIER = Object.freeze(["near", "mid", "far"]);

function boxGeometry(size) {
  const x=size.x/2, y=size.y/2, z=size.z/2;
  return {
    positions:[-x,-y,-z,x,-y,-z,x,y,-z,-x,y,-z,-x,-y,z,x,-y,z,x,y,z,-x,y,z],
    indices:[0,2,1,0,3,2,4,5,6,4,6,7,0,1,5,0,5,4,1,2,6,1,6,5,2,3,7,2,7,6,3,0,4,3,4,7]
  };
}

function dimensionsInMetres(dimensions, label) {
  for (const key of ["length", "width", "height"]) {
    if (!Number.isFinite(dimensions?.[key]) || dimensions[key] <= 0) {
      throw new RangeError(label + " " + key + " must be finite and positive.");
    }
  }
  return {
    length: dimensions.length * INCHES_TO_METRES,
    width: dimensions.width * INCHES_TO_METRES,
    height: dimensions.height * INCHES_TO_METRES
  };
}

/**
 * Compiles sourced retail package records into inspectable Renderer parts.
 * Package artwork is deliberately a Workshop proxy; Economy remains authoritative
 * for commercial identity, offers, prices, stock, and purchases.
 */
export function createRailwayRetailDisplayParts({
  catalogue,
  presentation,
  shopWallZ,
  shopBayCount,
  shopUsableWidth,
  entryBayIndex = Math.floor(shopBayCount / 2),
  shelfTopY = 0.94,
  packageCenterZ = shopWallZ - 0.32
} = {}) {
  if (!catalogue || !Array.isArray(catalogue.items)
    || !presentation || !Array.isArray(presentation.displayProducts)) {
    throw new TypeError("Retail display compilation requires catalogue items and presentation products.");
  }
  if (!Number.isFinite(shopWallZ) || !Number.isInteger(shopBayCount) || shopBayCount < 2
    || !Number.isFinite(shopUsableWidth) || shopUsableWidth <= 0
    || !Number.isFinite(shelfTopY) || !Number.isFinite(packageCenterZ)) {
    throw new RangeError("Retail display wall, bay, and shelf geometry must be finite and positive.");
  }

  const items = new Map(catalogue.items.map(item => [item.itemId, item]));
  const displayIds = new Set();
  const usedSlots = new Set();
  const availableBays = Array.from({ length: shopBayCount }, (_, index) => index)
    .filter(index => index !== entryBayIndex);
  const bayWidth = shopUsableWidth / shopBayCount;
  const parts = [];
  const displays = [];

  for (const [index, display] of presentation.displayProducts.entries()) {
    if (!display || typeof display.displayId !== "string" || !display.displayId.trim()
      || displayIds.has(display.displayId)) {
      throw new RangeError("Retail display identities must be non-empty and unique.");
    }
    displayIds.add(display.displayId);
    if (typeof display.itemId !== "string" || typeof display.shelfId !== "string") {
      throw new TypeError("Each retail display requires catalogue and shelf identities.");
    }
    const item = items.get(display.itemId);
    if (!item || item.recordStatus !== "sourced") {
      throw new RangeError("Retail display does not resolve to a sourced catalogue item: " + display.itemId);
    }
    const packageClaim = item.claims?.find(claim => claim.property === "retailPackageDimensions");
    if (!packageClaim || packageClaim.status !== "sourced"
      || JSON.stringify(packageClaim.value) !== JSON.stringify(display.presentation?.outerDimensionsInches)) {
      throw new RangeError("Retail package dimensions must match a sourced catalogue claim: " + display.itemId);
    }
    const modelClaim = item.claims?.find(claim => claim.property === "productDimensions");
    if (!modelClaim || modelClaim.status !== "sourced") {
      throw new RangeError("Retail model envelope must be sourced: " + display.itemId);
    }
    const placement = display.presentation.placement;
    if (typeof placement !== "string" || usedSlots.has(placement)) {
      throw new RangeError("Retail shelf placements must be present and unique.");
    }
    usedSlots.add(placement);
    const bay = availableBays[index % availableBays.length];
    const centerX = 0.6 + bayWidth * (bay + 0.5);
    const packageSize = dimensionsInMetres(display.presentation.outerDimensionsInches, "Package dimensions");
    const productSize = dimensionsInMetres(modelClaim.value, "Product dimensions");
    if (productSize.length >= packageSize.length || productSize.width >= packageSize.width
      || productSize.height >= packageSize.height) {
      throw new RangeError("The sourced product envelope must fit inside its retail package: " + display.itemId);
    }

    const entityKey = "hobby-shop-retail-display:" + display.displayId;
    const entityIdentity = 2200 + index;
    let partIdentity = 1;
    const centerY = shelfTopY + packageSize.height / 2 + 0.015;
    const packageDepth = packageSize.width;
    const frontZ = packageCenterZ - packageDepth / 2;
    const productKey = display.presentation.frontLabel?.roadName === "CSX"
      ? "retail-csx-blue" : "retail-up-yellow";
    const modelBodyHeight = productSize.height * 0.34;
    const wheelHeight = Math.max(0.003, productSize.height * 0.13);
    const modelBodyY = centerY - productSize.height * 0.05;
    const modelWidth = productSize.width * 0.78;

    function add(partKey, semanticRole, materialKey, center, size) {
      const geometry = boxGeometry(size);
      parts.push({
        entityKey, entityIdentity, partKey, partIdentity: partIdentity++,
        semanticRole, materialKey,
        positions: geometry.positions,
        indices: geometry.indices,
        worldTransform: [1,0,0,0,0,1,0,0,0,0,1,0,center.x,center.y,center.z,1],
        detailTiers: [...EVERY_TIER]
      });
    }

    // A shelf supports the box at the display-window sill; the package is a
    // framed clear-front proxy, not copied manufacturer artwork.
    add("display-shelf", "hobby-shop-retail-shelf", "dark-metal",
      { x:centerX, y:shelfTopY-0.012, z:packageCenterZ },
      { x:Math.max(0.48,packageSize.length*1.8), y:0.024, z:packageDepth*2.8 });
    add("package-back", "hobby-shop-package-back", "retail-box-cardboard",
      { x:centerX, y:centerY, z:packageCenterZ+packageDepth/2-0.001 },
      { x:packageSize.length, y:packageSize.height, z:0.002 });
    const frame = Math.min(0.006, packageSize.height*0.12, packageSize.length*0.035);
    add("package-top-frame", "hobby-shop-package-frame", "retail-box-cardboard",
      { x:centerX, y:centerY+packageSize.height/2-frame/2, z:packageCenterZ },
      { x:packageSize.length, y:frame, z:packageDepth });
    add("package-bottom-frame", "hobby-shop-package-frame", "retail-box-cardboard",
      { x:centerX, y:centerY-packageSize.height/2+frame/2, z:packageCenterZ },
      { x:packageSize.length, y:frame, z:packageDepth });
    for (const side of [-1,1]) {
      add("package-side-frame-"+(side<0?"left":"right"), "hobby-shop-package-frame", "retail-box-cardboard",
        { x:centerX+side*(packageSize.length/2-frame/2), y:centerY, z:packageCenterZ },
        { x:frame, y:packageSize.height, z:packageDepth });
    }
    add("package-front-label", "hobby-shop-package-label", "retail-box-label",
      { x:centerX-packageSize.length*0.27, y:centerY+packageSize.height*0.32, z:frontZ-0.001 },
      { x:packageSize.length*0.42, y:packageSize.height*0.16, z:0.002 });

    // Simplified HO locomotive silhouette inside the package window.
    add("model-body", "hobby-shop-product-model", productKey,
      { x:centerX, y:modelBodyY, z:packageCenterZ },
      { x:productSize.length*0.84, y:modelBodyHeight, z:modelWidth });
    add("model-cab", "hobby-shop-product-model", productKey,
      { x:centerX+productSize.length*0.27, y:modelBodyY+productSize.height*0.22, z:packageCenterZ },
      { x:productSize.length*0.24, y:productSize.height*0.48, z:modelWidth*0.92 });
    add("model-roof", "hobby-shop-product-model-roof", "dark-metal",
      { x:centerX+productSize.length*0.27, y:modelBodyY+productSize.height*0.46, z:packageCenterZ },
      { x:productSize.length*0.25, y:Math.max(0.002,productSize.height*0.045), z:modelWidth*0.94 });
    for (const axle of [-1,1]) for (const side of [-1,1]) {
      add("model-wheel-"+(axle<0?"a":"b")+"-"+(side<0?"near":"far"), "hobby-shop-product-wheel", "dark-metal",
        { x:centerX+axle*productSize.length*0.29, y:modelBodyY-productSize.height*0.23, z:packageCenterZ+side*modelWidth*0.43 },
        { x:productSize.length*0.075, y:wheelHeight, z:Math.max(0.002,productSize.width*0.11) });
    }

    displays.push(Object.freeze({
      displayId: display.displayId,
      itemId: display.itemId,
      shelfId: display.shelfId,
      placement,
      entityKey,
      entityIdentity,
      bayIndex: bay,
      worldPositionMetres: Object.freeze({ x:centerX, y:centerY, z:packageCenterZ }),
      packageDimensionsMetres: Object.freeze(packageSize),
      productDimensionsMetres: Object.freeze(productSize),
      frontLabel: Object.freeze({ ...display.presentation.frontLabel }),
      artworkStatus: display.presentation.artworkStatus,
      evidenceClass: "sourced-package-envelope-with-original-Workshop-visualization-proxy",
      economyCommercialState: "not-configured"
    }));
  }

  return Object.freeze({
    schema: "singularity.model-railway-retail-display-scene.v1",
    parts: Object.freeze(parts.map(part => Object.freeze(part))),
    displays: Object.freeze(displays),
    displayCount: displays.length,
    entryBayIndex
  });
}
