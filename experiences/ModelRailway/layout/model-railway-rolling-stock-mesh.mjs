const finite = Number.isFinite;

function positive(value, name) {
  if (!finite(value) || value <= 0) throw new RangeError(`${name} must be finite and positive.`);
}

function mesh() { return { positions: [], indices: [] }; }

function appendBox(target, center, size) {
  const [hx, hy, hz] = size.map(value => value / 2);
  const base = target.positions.length / 3;
  for (const [x, y, z] of [
    [-1,-1,-1],[1,-1,-1],[1,-1,1],[-1,-1,1],
    [-1,1,-1],[1,1,-1],[1,1,1],[-1,1,1],
  ]) target.positions.push(center.x+x*hx, center.y+y*hy, center.z+z*hz);
  for (const index of [
    0,2,1,0,3,2,4,5,6,4,6,7,0,1,5,0,5,4,
    1,2,6,1,6,5,2,3,7,2,7,6,3,0,4,3,4,7,
  ]) target.indices.push(base+index);
}

function appendWheel(target, center, radius, thickness, segments = 12) {
  const base = target.positions.length / 3;
  for (const z of [-thickness/2, thickness/2]) {
    for (let i=0;i<segments;i++) {
      const angle = 2*Math.PI*i/segments;
      target.positions.push(center.x+Math.cos(angle)*radius, center.y+Math.sin(angle)*radius, center.z+z);
    }
  }
  const front = base, back = base+segments;
  for (let i=0;i<segments;i++) {
    const next=(i+1)%segments;
    target.indices.push(front+i,front+next,back+next,front+i,back+next,back+i);
    target.indices.push(base+2*segments,front+next,front+i);
    target.indices.push(base+2*segments+1,back+i,back+next);
  }
  target.positions.push(center.x,center.y,center.z-thickness/2,center.x,center.y,center.z+thickness/2);
}

function addPart(parts, id, role, materialKey, lods, build) {
  const geometry=mesh();
  build(geometry);
  if (!geometry.indices.length) throw new Error(`Part ${id} produced no triangles.`);
  parts.push(Object.freeze({
    partId:id, semanticRole:role, materialKey, lods:Object.freeze(lods),
    positions:Object.freeze(geometry.positions), indices:Object.freeze(geometry.indices),
  }));
}

/**
 * Builds a deterministic, metre-based HO rolling-stock asset from explicit dimensions.
 * Geometry is separated by semantic part and detail tier so Renderer can select work
 * without changing the asset identity. It is parametric showcase geometry, not a
 * manufacturer-specific model or a claim about a particular prototype.
 */
export function createHoRollingStockMesh({
  stockId,
  kind = "freight-car",
  lengthMetres = 0.12,
  widthMetres = 0.035,
  heightMetres = 0.045,
  wheelRadiusMetres = 0.005,
  wheelThicknessMetres = 0.002,
  gaugeMetres = 0.0165,
  axleInsetMetres = 0.022,
  windowCount = 4,
  freightCarStyle = "boxcar",
}) {
  if (typeof stockId !== "string" || !/^[a-z0-9][a-z0-9._-]+$/.test(stockId)) {
    throw new TypeError("Stock identity must be a stable normalized slug.");
  }
  if (!["locomotive","freight-car","passenger-car"].includes(kind)) throw new RangeError("Unsupported rolling-stock kind.");
  if (!["boxcar", "flatcar"].includes(freightCarStyle)) throw new RangeError("Unsupported freight-car style.");
  if (kind !== "freight-car" && freightCarStyle !== "boxcar") throw new RangeError("Freight-car style applies only to freight cars.");
  for (const [value,name] of [
    [lengthMetres,"Length"],[widthMetres,"Width"],[heightMetres,"Height"],
    [wheelRadiusMetres,"Wheel radius"],[wheelThicknessMetres,"Wheel thickness"],
    [gaugeMetres,"Gauge"],[axleInsetMetres,"Axle inset"],
  ]) positive(value,name);
  if (lengthMetres <= axleInsetMetres*2 || widthMetres <= gaugeMetres+wheelThicknessMetres) {
    throw new RangeError("Rolling-stock dimensions do not leave valid axle and wheel clearance.");
  }
  if (!Number.isInteger(windowCount) || windowCount < 0 || windowCount > 64) {
    throw new RangeError("Window count must be an integer from 0 through 64.");
  }
  const halfL=lengthMetres/2, halfW=widthMetres/2;
  const wheelY=wheelRadiusMetres;
  const bodyBottom=wheelRadiusMetres*2.2;
  const bodyHeight=heightMetres*0.72;
  const bodyCenterY=bodyBottom+bodyHeight/2;
  const parts=[];
  addPart(parts,"underframe","underframe","dark-metal",["near","mid"],g=>appendBox(g,{x:0,y:bodyBottom,z:0},[lengthMetres*0.82,heightMetres*0.12,widthMetres*0.82]));
  if (kind === "freight-car" && freightCarStyle === "flatcar") {
    addPart(parts,"deck","freight-deck","benchwork-lumber",["near","mid","far"],g=>{
      for(let index=0;index<5;index++) appendBox(g,{x:0,y:bodyBottom+heightMetres*0.12,z:-halfW*0.72+index*(widthMetres*0.36)},[lengthMetres*0.94,heightMetres*0.12,widthMetres*0.19]);
    });
    addPart(parts,"stake-pockets","freight-stake-pocket","dark-metal",["near","mid"],g=>{
      for(const x of [-halfL*0.34,0,halfL*0.34]) for(const side of [-1,1])
        appendBox(g,{x,y:bodyBottom+heightMetres*0.18,z:side*halfW*0.86},[lengthMetres*0.035,heightMetres*0.35,heightMetres*0.09]);
    });
  } else {
    addPart(parts,"body-shell","car-body","painted-metal",["near","mid","far"],g=>appendBox(g,{x:0,y:bodyCenterY,z:0},[lengthMetres*0.94,bodyHeight,widthMetres*0.94]));
    addPart(parts,"roof","roof","roof-finish",["near","mid","far"],g=>appendBox(g,{x:0,y:bodyBottom+bodyHeight+heightMetres*0.025,z:0},[lengthMetres*0.96,heightMetres*0.05,widthMetres*0.96]));
  }
  if (kind==="locomotive") {
    addPart(parts,"cab","locomotive-cab","painted-metal",["near","mid","far"],g=>{
      appendBox(g,{x:halfL*0.53,y:bodyCenterY+bodyHeight*0.47,z:0},[lengthMetres*0.28,bodyHeight*0.9,widthMetres*0.92]);
    });
    addPart(parts,"hood","locomotive-hood","painted-metal",["near","mid"],g=>{
      appendBox(g,{x:-halfL*0.22,y:bodyCenterY+bodyHeight*0.16,z:0},[lengthMetres*0.48,bodyHeight*0.55,widthMetres*0.88]);
    });
    addPart(parts,"headlights","headlight","emissive-lens",["near","mid"],g=>{
      appendBox(g,{x:-halfL*0.48,y:bodyCenterY,z:0},[lengthMetres*0.035,heightMetres*0.08,widthMetres*0.3]);
    });
  }
  if (windowCount>0) {
    addPart(parts,"windows","glazing","glass",["near","mid"],g=>{
      const usable=lengthMetres*0.72;
      for(let i=0;i<windowCount;i++){
        const x=-usable/2+usable*(i+0.5)/windowCount;
        for(const side of [-1,1]) appendBox(g,{x,y:bodyCenterY+bodyHeight*0.08,z:side*halfW*0.951},[usable/windowCount*0.58,bodyHeight*0.34,heightMetres*0.012]);
      }
    });
  }
  if (!(kind === "freight-car" && freightCarStyle === "flatcar")) {
    addPart(parts,"doors","door","painted-metal",["near"],g=>{
      for(const x of [-halfL*0.66,halfL*0.66]) for(const side of [-1,1]) {
        appendBox(g,{x,y:bodyCenterY,z:side*halfW*0.952},[lengthMetres*0.1,bodyHeight*0.72,heightMetres*0.014]);
      }
    });
  }
  addPart(parts,"bogies","bogie-frame","dark-metal",["near","mid"],g=>{
    for(const x of [-halfL+axleInsetMetres,halfL-axleInsetMetres])
      appendBox(g,{x,y:wheelY,z:0},[lengthMetres*0.22,wheelRadiusMetres*0.8,gaugeMetres+wheelThicknessMetres*2]);
  });
  addPart(parts,"wheelsets","wheel","steel",["near","mid","far"],g=>{
    for(const x of [-halfL+axleInsetMetres,halfL-axleInsetMetres]) for(const side of [-1,1])
      appendWheel(g,{x,y:wheelY,z:side*(gaugeMetres/2+wheelThicknessMetres/2)},wheelRadiusMetres,wheelThicknessMetres);
  });
  addPart(parts,"couplers","coupler","dark-metal",["near","mid"],g=>{
    for(const side of [-1,1]) appendBox(g,{x:side*(halfL+lengthMetres*0.035),y:bodyBottom*0.8,z:0},[lengthMetres*0.09,wheelRadiusMetres*0.34,wheelRadiusMetres*0.34]);
  });
  const tiers={near:[],mid:[],far:[]};
  for(const part of parts) for(const tier of part.lods) tiers[tier].push(part.partId);
  return Object.freeze({
    schema:"singularity.model-railway-rolling-stock-mesh.v1",
    stockId,kind,freightCarStyle:kind === "freight-car" ? freightCarStyle : null,representationScale:"HO",coordinateFrame:"rolling-stock-local",spatialUnit:"metres",
    dimensions:Object.freeze({lengthMetres,widthMetres,heightMetres,gaugeMetres,wheelRadiusMetres}),
    parts:Object.freeze(parts),
    detailTiers:Object.freeze(Object.fromEntries(Object.entries(tiers).map(([key,value])=>[key,Object.freeze(value)]))),
    evidenceClass:"parametric-showcase-geometry-not-manufacturer-product-model",
  });
}
