import { mkdir, readFile, writeFile } from "node:fs/promises";
import { dirname, resolve } from "node:path";
import { createStarterRailwaySimulation } from "./model-railway-starter-layout.mjs";
import { createRailwayBenchworkAssembly } from "./model-railway-benchwork.mjs";
import { createRailwayBenchworkRenderParts } from "./model-railway-benchwork-render.mjs";
import { createRailwayRetailDisplayParts } from "./model-railway-retail-display.mjs";
import { createHoTurnoutMesh } from "./model-railway-turnout-mesh.mjs";
import { compileSacramentoOgdenTableWindows } from "../geography/sacramento-ogden-table-windows.mjs";
import { createGeographicTerrainReliefMesh } from "../geography/model-railway-geographic-terrain-mesh.mjs";

const [inputPath, manifestPath, selectedLayoutId = "oval", selectedTableId] = process.argv.slice(2);
if (!inputPath || !manifestPath) {
  throw new Error("Usage: node create-model-railway-showcase-input.mjs <frame-input.json> <railway-manifest.json> [oval|figure-eight|over-under] [table-preset]");
}
const defaults = [
  { layoutId:"oval", tableId:"home-compact" },
  { layoutId:"figure-eight", tableId:"intermediate-scenic" },
  { layoutId:"over-under", tableId:"freight-yard" },
];
const geographicPlan = JSON.parse(await readFile(
  new URL("../geography/sacramento-ogden-corridor.v1.json", import.meta.url),
  "utf8"
));
if (geographicPlan.schema !== "singularity.model-railway-geographic-corridor.v1") {
  throw new Error("The Sacramento–Ogden geographic corridor manifest has an unsupported schema.");
}
const geographicAssignments = new Map(
  geographicPlan.tableAssignments.map(assignment => [assignment.tableId, assignment])
);
const sourceRoute = JSON.parse(await readFile(
  new URL("../../../../TheSingularityWorkshop.FSM_REST/data/rail/sacramento-ogden-up-freight-candidate.v1.json", import.meta.url),
  "utf8"
));
const geographicWindows = compileSacramentoOgdenTableWindows({
  route: sourceRoute,
  corridorPlan: geographicPlan
});
const geographicWindowsByTableId = new Map(
  geographicWindows.windows.map(window => [window.tableId, window])
);
const sourceTerrain = JSON.parse(await readFile(
  new URL("../../../../TheSingularityWorkshop.FSM_REST/data/terrain/donner-summit-heightfield.v2.json", import.meta.url),
  "utf8"
));
const geographicTerrainMesh = createGeographicTerrainReliefMesh({
  heightFieldSource: sourceTerrain,
  widthMetres: 1.25,
  depthMetres: 1.25,
  displayReliefHeightMetres: 0.18,
  sampleStep: 4,
  edgeMarginMetres: 0.04,
  baseOffsetMetres: 0.004
});
if (geographicAssignments.size !== defaults.length
  || defaults.some(item => !geographicAssignments.has(item.tableId))) {
  throw new Error("Every physical railway table must have exactly one Sacramento–Ogden route-window assignment.");
}
const selected = defaults.find(item=>item.layoutId===selectedLayoutId);
if(!selected) throw new RangeError("Unknown selected railway layout: "+selectedLayoutId);
if (selectedTableId && !geographicAssignments.has(selectedTableId)) {
  throw new RangeError(
    "Unknown geographic railway table preset: " + selectedTableId
    + ". Choose one of: " + [...geographicAssignments.keys()].join(", ")
  );
}
const installations = defaults.map(item=>({
  ...item,
  tableId:item.layoutId===selectedLayoutId ? (selectedTableId ?? item.tableId) : item.tableId,
  active:item.layoutId===selectedLayoutId
}));
const installationTableIds = installations.map(item=>item.tableId);
if (new Set(installationTableIds).size !== installations.length) {
  throw new Error("Each warehouse installation must use a distinct physical table preset; selected table overrides cannot alias another installation.");
}
const gapMetres=1.5;
const totalTableWidth=installations.reduce((sum,item)=>sum+createRailwayBenchworkAssembly(item.tableId).table.widthMetres,0);
const maximumTableDepth=Math.max(...installations.map(item=>createRailwayBenchworkAssembly(item.tableId).table.depthMetres));
const warehouse={widthMetres:totalTableWidth+gapMetres*(installations.length-1)+4,depthMetres:maximumTableDepth+8,heightMetres:5.2};
let cursorX=2;
for(const installation of installations){
  const benchwork=createRailwayBenchworkAssembly(installation.tableId);
  installation.simulation=createStarterRailwaySimulation({layoutId:installation.layoutId,tableId:installation.tableId});
  const geographicAssignment = geographicAssignments.get(installation.tableId);
  const geographicWindow = geographicWindowsByTableId.get(installation.tableId);
  if (!geographicWindow) {
    throw new Error("No compiled FRA geographic route window exists for " + installation.tableId + ".");
  }
  installation.geographicRouteWindow = {
    corridorId: geographicPlan.corridorId,
    segmentId: geographicAssignment.segmentId,
    coordinateFrameId: geographicAssignment.coordinateFrameId ?? null,
    terrainTileId: geographicAssignment.terrainTileId ?? null,
    ...geographicWindow
  };
  installation.benchwork=benchwork;
  installation.origin={x:cursorX,y:0,z:(warehouse.depthMetres-benchwork.table.depthMetres)/2};
  cursorX+=benchwork.table.widthMetres+gapMetres;
}
const activeInstallation=installations.find(item=>item.active);
const simulation=activeInstallation.simulation;
const benchwork=activeInstallation.benchwork;
const initial=simulation.controller.getState();

const materialIds = new Map([
  ["track-rail", 201], ["track-sleeper", 202],
  ["painted-metal", 203], ["dark-metal", 204], ["roof-finish", 205],
  ["glass", 206], ["steel", 207], ["emissive-lens", 208],
  ["benchwork-lumber", 209], ["benchwork-plywood", 210],
  ["warehouse-concrete", 211], ["warehouse-steel", 212], ["warehouse-cladding", 213],
  ["retail-box-cardboard", 214], ["retail-csx-blue", 215], ["retail-up-yellow", 216], ["retail-box-label", 217],
  ["route-sacramento", 218], ["route-donner", 219], ["route-ogden", 220],
  ["geographic-terrain-surface", 221],
]);
const colors = {
  "track-rail": [0.62, 0.69, 0.75, 1],
  "track-sleeper": [0.24, 0.17, 0.12, 1],
  "painted-metal": [0.72, 0.16, 0.09, 1],
  "dark-metal": [0.12, 0.15, 0.18, 1],
  "roof-finish": [0.2, 0.23, 0.26, 1],
  "glass": [0.12, 0.48, 0.62, 1],
  "steel": [0.48, 0.53, 0.58, 1],
  "emissive-lens": [1, 0.78, 0.32, 1],
  "benchwork-lumber": [0.42, 0.25, 0.12, 1],
  "benchwork-plywood": [0.56, 0.37, 0.19, 1],
  "warehouse-concrete": [0.24, 0.28, 0.3, 1],
  "warehouse-steel": [0.18, 0.23, 0.27, 1],
  "warehouse-cladding": [0.3, 0.36, 0.39, 1],
  "retail-box-cardboard": [0.11, 0.14, 0.18, 1],
  "retail-csx-blue": [0.035, 0.16, 0.39, 1],
  "retail-up-yellow": [0.86, 0.66, 0.12, 1],
  "retail-box-label": [0.86, 0.85, 0.78, 1],
  "route-sacramento": [0.95, 0.45, 0.12, 1],
  "route-donner": [0.25, 0.85, 0.84, 1],
  "route-ogden": [0.88, 0.75, 0.35, 1],
  "geographic-terrain-surface": [0.28, 0.38, 0.28, 1],
};
const parts=[];
let geometryId=1000;
// Entity IDs are host-owned, but each semantic source entity must have exactly one
// numeric identity across the complete warehouse scene. Resolve IDs by entity key
// here so newly added installations/parts cannot accidentally alias another entity.
const entityIdentityByKey = new Map();
const entityKeyByIdentity = new Map();
let nextEntityIdentity = 100000;
function resolveEntityIdentity(entityKey, preferredIdentity) {
  const existing = entityIdentityByKey.get(entityKey);
  if (existing !== undefined) return existing;
  let identity = preferredIdentity;
  if (entityKeyByIdentity.has(identity) && entityKeyByIdentity.get(identity) !== entityKey) {
    while (entityKeyByIdentity.has(nextEntityIdentity)) nextEntityIdentity++;
    identity = nextEntityIdentity++;
  }
  entityIdentityByKey.set(entityKey, identity);
  entityKeyByIdentity.set(identity, entityKey);
  return identity;
}
function addPart({entityKey,entityIdentity,partKey,partIdentity,semanticRole,materialKey,positions,indices,worldTransform,detailTiers}){
  const resolvedEntityIdentity = resolveEntityIdentity(entityKey, entityIdentity);
  parts.push({
    entityKey,entityIdentity:resolvedEntityIdentity,partKey,partIdentity,semanticRole,
    geometryResourceIdentity:geometryId++,
    materialResourceIdentity:materialIds.get(materialKey),
    materialColorLinear:colors[materialKey],
    positions:[...positions],indices:[...indices],worldTransform,
    detailTiers:[...detailTiers],
  });
}
function translated(transform,origin){
  const result=[...transform];
  result[12]+=origin.x;
  result[13]+=origin.y;
  result[14]+=origin.z;
  return result;
}
function poseMatrix(pose,origin){
  const angle=pose.headingRadians+Math.PI/2;
  const c=Math.cos(angle),s=Math.sin(angle);
  return [c,0,-s,0,0,1,0,0,s,0,c,0,pose.position.x+origin.x,pose.position.y+origin.y,pose.position.z+origin.z,1];
}
const everyTier=["near","mid","far"];
function box(size){
  const x=size.x/2,y=size.y/2,z=size.z/2;
  return {
    positions:[-x,-y,-z,x,-y,-z,x,y,-z,-x,y,-z,-x,-y,z,x,-y,z,x,y,z,-x,y,z],
    indices:[0,2,1,0,3,2,4,5,6,4,6,7,0,1,5,0,5,4,1,2,6,1,6,5,2,3,7,2,7,6,3,0,4,3,4,7]
  };
}

function createPolylineRibbon(points,width,y){
  if(!Array.isArray(points)||points.length<2||!Number.isFinite(width)||width<=0||!Number.isFinite(y)){
    throw new TypeError("Geographic route ribbon requires at least two points and a finite positive width.");
  }
  const positions=[];
  const indices=[];
  for(let index=0;index<points.length;index++){
    const previous=points[Math.max(0,index-1)];
    const next=points[Math.min(points.length-1,index+1)];
    const dx=next.x-previous.x;
    const dz=next.z-previous.z;
    const length=Math.hypot(dx,dz);
    if(!Number.isFinite(length)||length<=1e-9){
      throw new TypeError("Geographic route ribbon contains a degenerate tangent.");
    }
    const normalX=-dz/length;
    const normalZ=dx/length;
    const halfWidth=width/2;
    const point=points[index];
    positions.push(
      point.x+normalX*halfWidth,y,point.z+normalZ*halfWidth,
      point.x-normalX*halfWidth,y,point.z-normalZ*halfWidth
    );
    if(index>0){
      const previousBase=(index-1)*2;
      const currentBase=index*2;
      indices.push(
        previousBase,currentBase,previousBase+1,
        previousBase+1,currentBase,currentBase+1
      );
    }
  }
  return {positions,indices};
}
let warehousePart=1;
function addWarehouseBox(partKey,role,materialKey,center,size){
  const geometry=box(size);
  addPart({
    entityKey:"model-railway-warehouse",entityIdentity:5,partKey,partIdentity:warehousePart++,
    semanticRole:role,materialKey,positions:geometry.positions,indices:geometry.indices,
    worldTransform:[1,0,0,0,0,1,0,0,0,0,1,0,center.x,center.y,center.z,1],
    detailTiers:everyTier
  });
}

function addInstallationBox(installation,partKey,role,materialKey,center,size,partIdentity){
  const geometry=box(size);
  addPart({
    entityKey:"railway-installation:"+installation.layoutId,
    entityIdentity:installation.entityBase+40,
    partKey,partIdentity,semanticRole:role,materialKey,
    positions:geometry.positions,indices:geometry.indices,
    worldTransform:[1,0,0,0,0,1,0,0,0,0,1,0,center.x,center.y,center.z,1],
    detailTiers:everyTier
  });
}

const manifestInstallations=[];
const manifestFreightVisuals=[];
for(let index=0;index<installations.length;index++){
  const installation=installations[index];
  const entityBase=1000+index*100;
  installation.entityBase=entityBase;
  const origin=installation.origin;
  const current=installation.simulation;
  const state=current.controller.getState();
  const trackKey="main-line-"+installation.layoutId;
  addPart({
    entityKey:trackKey,entityIdentity:entityBase,partKey:"rails",partIdentity:1,
    semanticRole:"track-rails",materialKey:"track-rail",
    positions:current.layout.track.mesh.rails.positions,indices:current.layout.track.mesh.rails.indices,
    worldTransform:translated([1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],origin),detailTiers:everyTier
  });
  addPart({
    entityKey:trackKey,entityIdentity:entityBase,partKey:"sleepers",partIdentity:2,
    semanticRole:"track-sleepers",materialKey:"track-sleeper",
    positions:current.layout.track.mesh.sleepers.positions,indices:current.layout.track.mesh.sleepers.indices,
    worldTransform:translated([1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],origin),detailTiers:everyTier
  });
  for(const part of createRailwayBenchworkRenderParts(installation.benchwork)){
    // Each physical table owns one stable semantic benchwork entity. The renderer
    // rejects reuse of one numeric entity identity for multiple source entities.
    addPart({...part,entityIdentity:entityBase+1,worldTransform:translated(part.worldTransform,origin)});
  }
  const routeWindow=installation.geographicRouteWindow;
  const routeMaterialKey=installation.tableId==="freight-yard"
    ?"route-sacramento":installation.tableId==="intermediate-scenic"?"route-donner":"route-ogden";
  const routeRibbon=createPolylineRibbon(
    routeWindow.localPoints,
    0.006,
    installation.benchwork.deckTopElevationMetres+0.014
  );
  addPart({
    entityKey:"geographic-route-window:"+installation.tableId,
    entityIdentity:entityBase+80,
    partKey:"compressed-route-reference-ribbon",
    partIdentity:1,
    semanticRole:"geographic-route-window-reference",
    materialKey:routeMaterialKey,
    positions:routeRibbon.positions,
    indices:routeRibbon.indices,
    worldTransform:translated([1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],origin),
    detailTiers:everyTier
  });
  for(let vehicleIndex=0;vehicleIndex<state.vehicles.length;vehicleIndex++){
    const vehicle=state.vehicles[vehicleIndex];
    const stock=current.rollingStock.find(item=>item.stockId===vehicle.carId);
    if(!stock)throw new Error("Vehicle is missing from the authored consist: "+vehicle.carId);
    let partIdentity=1;
    for(const part of stock.parts){
      addPart({
        entityKey:installation.layoutId+"."+vehicle.carId,
        entityIdentity:entityBase+10+vehicleIndex,
        partKey:part.partId,partIdentity:partIdentity++,semanticRole:part.semanticRole,
        materialKey:part.materialKey,positions:part.positions,indices:part.indices,
        worldTransform:poseMatrix(vehicle.pose,origin),detailTiers:part.lods
      });
    }
  }
  // Four independently addressable lumber bundles are authored as Renderer geometry.
  // The live freight snapshot controls their transforms; empty cars keep them hidden.
  if(installation.active){
    const freightCar=state.vehicles.find(vehicle=>vehicle.carId==="starter-boxcar-01");
    if(!freightCar)throw new Error("The active consist is missing its freight flatcar.");
    for(let bundleIndex=0;bundleIndex<4;bundleIndex++){
      const geometry=box({x:0.048,y:0.008,z:0.013});
      const entityIdentity=entityBase+70+bundleIndex;
      const localPosition={
        x:bundleIndex%2===0?-0.026:0.026,
        y:0.029,
        z:bundleIndex<2?-0.0065:0.0065
      };
      addPart({
        entityKey:"freight-cargo:"+installation.layoutId+":"+freightCar.carId+":lumber:"+bundleIndex,
        entityIdentity,partKey:"lumber-bundle",partIdentity:1,
        semanticRole:"freight-cargo-lumber",materialKey:"benchwork-lumber",
        positions:geometry.positions,indices:geometry.indices,
        worldTransform:[1,0,0,0,0,1,0,0,0,0,1,0,0,-10,0,1],
        detailTiers:["near","mid"]
      });
      manifestFreightVisuals.push({
        carId:freightCar.carId,entityIdentity,bundleIndex,localPosition,
        cargoType:"lumber",unitName:"bundle"
      });
    }
  }

  // A walk-up control console is physically attached to the visitor-facing edge
  // of every table. These are authored Renderer parts; the host binds their
  // semantic controls to FSM_UserIO and the Physics controller at runtime.
  const consoleX=origin.x+current.layout.table.widthMetres/2;
  const consoleZ=origin.z-0.42;
  addInstallationBox(installation,"controller-pedestal","railway-controller-mount","painted-metal",
    {x:consoleX,y:0.53,z:consoleZ},{x:0.46,y:0.92,z:0.42},1);
  addInstallationBox(installation,"controller-console-body","railway-controller-console","dark-metal",
    {x:consoleX,y:1.02,z:consoleZ},{x:0.72,y:0.24,z:0.5},2);
  addInstallationBox(installation,"controller-console-face","railway-controller-face","glass",
    {x:consoleX,y:1.16,z:consoleZ-0.015},{x:0.64,y:0.045,z:0.38},3);
  const consoleControls=[
    {controlId:"transport-toggle",action:"transport-toggle",intentName:"railway.transport.toggle",xOffset:-0.27,materialKey:"emissive-lens"},
    {controlId:"throttle-decrease",action:"throttle-decrease",intentName:"railway.throttle.set",xOffset:-0.09,materialKey:"painted-metal"},
    {controlId:"throttle-increase",action:"throttle-increase",intentName:"railway.throttle.set",xOffset:0.09,materialKey:"painted-metal"},
    {controlId:"direction-reverse",action:"direction-reverse",intentName:"railway.direction.reverse",xOffset:0.27,materialKey:"steel"}
  ];
  for(const [buttonIndex,control] of consoleControls.entries()){
    addInstallationBox(installation,"controller-control-"+control.controlId,"railway-controller-control",control.materialKey,
      {x:consoleX+control.xOffset,y:1.205,z:consoleZ-0.02},{x:0.105,y:0.055,z:0.105},4+buttonIndex);
  }

  // A floor-mounted, walk-up turnout demonstrator makes the three-leg rail
  // geometry visible in the warehouse while the mainline controller remains
  // deliberately independent. It is not yet a connected siding or route choice.
  let turnoutDemonstrator = null;
  if(installation.layoutId==="over-under"){
    const turnoutOrigin={
      x:origin.x+current.layout.table.widthMetres/2-0.275,
      y:0.121,
      z:origin.z-0.82
    };
    const turnout=createHoTurnoutMesh({
      approachCenterline:[{x:0,z:0},{x:0.2,z:0}],
      straightCenterline:[{x:0.2,z:0},{x:0.55,z:0}],
      divergingCenterline:[{x:0.2,z:0},{x:0.38,z:0.04},{x:0.55,z:0.14}],
      gaugeMetres:0.0165,railHeadWidthMetres:0.0012,railHeightMetres:0.002,
      tieLengthMetres:0.034,tieWidthMetres:0.0032,tieHeightMetres:0.002,
      tieSpacingMetres:0.018
    });
    const displayBase=box({x:0.82,y:0.12,z:0.34});
    addPart({
      entityKey:"turnout-display-base:"+installation.layoutId,
      entityIdentity:entityBase+51,partKey:"display-plinth",partIdentity:1,
      semanticRole:"railway-turnout-demonstrator-base",materialKey:"benchwork-plywood",
      positions:displayBase.positions,indices:displayBase.indices,
      worldTransform:[1,0,0,0,0,1,0,0,0,0,1,0,
        turnoutOrigin.x+0.275,0.06,turnoutOrigin.z+0.07,1],
      detailTiers:everyTier
    });
    const turnoutIdentity=entityBase+50;
    let turnoutPartIdentity=1;
    for(const leg of turnout.legs){
      for(const [partName,mesh,materialKey,role] of [
        ["rails",leg.mesh.rails,"track-rail","railway-turnout-rails"],
        ["sleepers",leg.mesh.sleepers,"track-sleeper","railway-turnout-sleepers"]
      ]){
        addPart({
          entityKey:"turnout-demonstrator:"+installation.layoutId,
          entityIdentity:turnoutIdentity,
          partKey:leg.role+"-"+partName,partIdentity:turnoutPartIdentity++,
          semanticRole:role,materialKey,
          positions:mesh.positions,indices:mesh.indices,
          worldTransform:translated([1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],turnoutOrigin),
          detailTiers:everyTier
        });
      }
    }
    turnoutDemonstrator={
      entityKey:"turnout-demonstrator:"+installation.layoutId,
      geometrySchema:turnout.schema,
      legRoles:turnout.legs.map(leg=>leg.role),
      gaugeMetres:turnout.gaugeMetres,
      routeSeparationMetres:turnout.routeSeparationMetres,
      placement:"freestanding-warehouse-floor-display-in-front-of-freight-yard",
      operatingStatus:"static-geometry-only-not-connected-to-train-routing",
      evidenceClass:turnout.evidenceClass
    };
  }
  manifestInstallations.push({
    layoutId:current.layout.layoutId,
    displayName:installation.layoutId==="oval"?"Compact home railroad":installation.layoutId==="figure-eight"?"Intermediate scenic railroad":"Freight yard railroad",
    tableId:installation.tableId,
    geographicRouteWindow: installation.geographicRouteWindow,
    originMetres:origin,
    widthMetres:current.layout.table.widthMetres,
    depthMetres:current.layout.table.depthMetres,
    active:installation.active,
    turnoutDemonstrator,
    controllerMount:{
      controllerId:"railway-console:"+installation.layoutId,
      entityKey:"railway-installation:"+installation.layoutId,
      positionMetres:{x:consoleX,y:1.2,z:consoleZ},
      facing:"toward-warehouse-walkway",
      attachedTo:"benchwork-front-edge",
      interactionSurface:"in-world-mounted-console",
      semanticIntents:["railway.throttle.set","railway.transport.toggle","railway.direction.reverse","railway.layout.inspect"],
      controls:consoleControls.map(control=>({
        controlId:control.controlId,
        action:control.action,
        intentName:control.intentName,
        positionMetres:{x:consoleX+control.xOffset,y:1.205,z:consoleZ-0.02}
      })),
      interactionBoundary:"experience-host-maps-physical-console-control-to-FSM_UserIO-SemanticInteraction;host-validates-and-applies-Physics-controller-command"
    }
  });
}
const bayCenterX=warehouse.widthMetres/2;
const bayCenterZ=warehouse.depthMetres/2;
addWarehouseBox("warehouse:concrete-floor","warehouse-floor","warehouse-concrete",
  {x:bayCenterX,y:-0.08,z:bayCenterZ},{x:warehouse.widthMetres,y:0.16,z:warehouse.depthMetres});
const donnerInstallation=installations.find(item=>item.tableId==="intermediate-scenic");
if(!donnerInstallation) throw new Error("The Donner Summit geographic table installation is missing.");
const terrainDisplayCenter={
  x:donnerInstallation.origin.x+(donnerInstallation.benchwork.table.widthMetres/2),
  z:1.7
};
addWarehouseBox("geographic-terrain-display:pedestal","geographic-terrain-display-pedestal","warehouse-steel",
  {x:terrainDisplayCenter.x,y:0.42,z:terrainDisplayCenter.z},{x:0.42,y:0.8,z:0.42});
addWarehouseBox("geographic-terrain-display:baseboard","geographic-terrain-display-baseboard","benchwork-plywood",
  {x:terrainDisplayCenter.x,y:0.86,z:terrainDisplayCenter.z},{x:1.25,y:0.08,z:1.25});
addPart({
  entityKey:"geographic-terrain-display:donner-summit",
  entityIdentity:6,
  partKey:"source-backed-3dep-relief-surface",
  partIdentity:1,
  semanticRole:"geographic-terrain-surface",
  materialKey:"geographic-terrain-surface",
  positions:geographicTerrainMesh.positions,
  indices:geographicTerrainMesh.indices,
  worldTransform:[1,0,0,0,0,1,0,0,0,0,1,0,terrainDisplayCenter.x,0.9,terrainDisplayCenter.z,1],
  detailTiers:everyTier
});
const geographicTerrainDisplay={
  entityKey:"geographic-terrain-display:donner-summit",
  entityIdentity:6,
  sourceTileId:geographicTerrainMesh.tileId,
  sourceRasterSha256:geographicTerrainMesh.sourceRasterSha256,
  sourceDataSha256:geographicTerrainMesh.sourceDataSha256,
  sourceDimensions:geographicTerrainMesh.sourceDimensions,
  sourceSampleBounds:geographicTerrainMesh.sourceSampleBounds,
  sourceOriginIsCellCentre:geographicTerrainMesh.sourceOriginIsCellCentre,
  sourceCoordinateFrameId:geographicTerrainMesh.sourceCoordinateFrameId,
  horizontalUnit:geographicTerrainMesh.horizontalUnit,
  verticalUnit:geographicTerrainMesh.verticalUnit,
  verticalDatum:geographicTerrainMesh.verticalDatum,
  positiveVerticalDirection:geographicTerrainMesh.positiveVerticalDirection,
  sourceElevationRange:geographicTerrainMesh.sourceElevationRange,
  displayTransform:geographicTerrainMesh.displayTransform,
  horizontalTransform:geographicTerrainMesh.horizontalTransform,
  decimation:geographicTerrainMesh.decimation,
  displayPositionMetres:{x:terrainDisplayCenter.x,y:0.9,z:terrainDisplayCenter.z},
  panelSizeMetres:{width:1.25,depth:1.25},
  evidenceClass:"source-backed-3dep-topographic-relief-preview-display-only-not-survey-grade"
};
const columnXs=[0.35,warehouse.widthMetres-0.35];
const columnZs=[0.35,warehouse.depthMetres-0.35];
for(const x of columnXs)for(const z of columnZs){
  addWarehouseBox("warehouse:column:"+warehousePart,"warehouse-steel-column","warehouse-steel",
    {x,y:warehouse.heightMetres/2,z},{x:0.28,y:warehouse.heightMetres,z:0.28});
}
addWarehouseBox("warehouse:rear-girder","warehouse-roof-girder","warehouse-steel",
  {x:bayCenterX,y:warehouse.heightMetres-0.35,z:warehouse.depthMetres-0.35},{x:warehouse.widthMetres,y:0.32,z:0.32});
addWarehouseBox("warehouse:front-girder","warehouse-roof-girder","warehouse-steel",
  {x:bayCenterX,y:warehouse.heightMetres-0.35,z:0.35},{x:warehouse.widthMetres,y:0.32,z:0.32});
addWarehouseBox("warehouse:rear-cladding","warehouse-rear-wall","warehouse-cladding",
  {x:bayCenterX,y:warehouse.heightMetres/2-0.25,z:warehouse.depthMetres-0.18},{x:warehouse.widthMetres,y:warehouse.heightMetres-0.5,z:0.12});

// Full-width Singularity Hobby Shop frontage on the wall shared with the warehouse.
// Economy remains the source of truth for stock, parts and catalogue content.
const shopWallZ=warehouse.depthMetres-0.27; // interior-facing side of the rear wall
const shopFacadeParts=[];
let shopPart=1;
function addShopFacadeBox(key,role,materialKey,center,size){
  const geometry=box(size);
  addPart({
    entityKey:"singularity-hobby-shop-facade",entityIdentity:6,
    partKey:key,partIdentity:shopPart++,semanticRole:role,materialKey,
    positions:geometry.positions,indices:geometry.indices,
    worldTransform:[1,0,0,0,0,1,0,0,0,0,1,0,center.x,center.y,center.z,1],
    detailTiers:everyTier
  });
  shopFacadeParts.push(key);
}
addShopFacadeBox("shop-sign-band","hobby-shop-signage","painted-metal",
  {x:bayCenterX,y:warehouse.heightMetres-0.9,z:shopWallZ},{x:warehouse.widthMetres-0.5,y:0.72,z:0.18});
addShopFacadeBox("shop-display-base","hobby-shop-display-plinth","dark-metal",
  {x:bayCenterX,y:0.55,z:shopWallZ-0.015},{x:warehouse.widthMetres-0.7,y:0.55,z:0.16});
const shopBayCount= Math.max(3,Math.floor((warehouse.widthMetres-2)/2.2));
const shopUsableWidth=warehouse.widthMetres-1.2;
const shopBayWidth=shopUsableWidth/shopBayCount;
for(let bay=0;bay<shopBayCount;bay++){
  const x=0.6+shopBayWidth*(bay+0.5);
  const isEntry=bay===Math.floor(shopBayCount/2);
  if(isEntry){
    addShopFacadeBox("shop-entry-door-"+bay,"hobby-shop-entry-door","dark-metal",
      {x,y:1.72,z:shopWallZ-0.11},{x:1.0,y:2.34,z:0.10});
    addShopFacadeBox("shop-entry-glass-"+bay,"hobby-shop-entry-glazing","glass",
      {x,y:1.78,z:shopWallZ-0.17},{x:0.76,y:1.72,z:0.035});
  }else{
    addShopFacadeBox("shop-display-window-"+bay,"hobby-shop-display-window","glass",
      {x,y:1.92,z:shopWallZ-0.12},{x:shopBayWidth-0.16,y:2.12,z:0.045});
    addShopFacadeBox("shop-display-sill-"+bay,"hobby-shop-display-sill","painted-metal",
      {x,y:0.82,z:shopWallZ-0.15},{x:shopBayWidth-0.12,y:0.12,z:0.16});
  }
  addShopFacadeBox("shop-mullion-"+bay,"hobby-shop-facade-frame","painted-metal",
    {x:0.6+shopBayWidth*(bay+1),y:1.9,z:shopWallZ-0.16},{x:0.075,y:2.3,z:0.14});
}
addShopFacadeBox("shop-fascia-left","hobby-shop-facade-frame","painted-metal",
  {x:0.38,y:2.0,z:shopWallZ-0.16},{x:0.12,y:2.7,z:0.18});
addShopFacadeBox("shop-fascia-right","hobby-shop-facade-frame","painted-metal",
  {x:warehouse.widthMetres-0.38,y:2.0,z:shopWallZ-0.16},{x:0.12,y:2.7,z:0.18});

// Compile real, sourced HO package envelopes into inspectable display geometry.
// This is a visual shelf presentation only; Economy still owns all commercial state.
const [retailCatalogueText, retailPresentationText] = await Promise.all([
  readFile(new URL("../catalog/model-railway-catalog.example.json", import.meta.url), "utf8"),
  readFile(new URL("../catalog/model-railway-retail-presentation.v1.json", import.meta.url), "utf8")
]);
const retailDisplayScene = createRailwayRetailDisplayParts({
  catalogue: JSON.parse(retailCatalogueText),
  presentation: JSON.parse(retailPresentationText),
  shopWallZ,
  shopBayCount,
  shopUsableWidth,
  entryBayIndex: Math.floor(shopBayCount / 2),
  shelfTopY: 0.94,
  packageCenterZ: shopWallZ - 0.32
});
for (const retailPart of retailDisplayScene.parts) addPart(retailPart);

const activeOrigin=activeInstallation.origin;
const input={
  schema:"singularity.model-railway-render-input.v1",
  sourceId:"experiences.model-railway.warehouse",
  sourceRevision:simulation.layout.revision+1,
  sourceRevisionId:"model-railway-warehouse:"+simulation.layout.revision,
  coordinateFrame:"model-railway-warehouse-world",
  spatialUnit:"metres",
  observerId:"model-railway-warehouse-orbit-camera",
  observerRevision:1,
  parts
};
const manifest={
  schema:"singularity.model-railway-browser-manifest.v1",
  layoutId:simulation.layout.layoutId,
  scaleId:simulation.layout.scaleId,
  table:{...simulation.layout.table,...benchwork.table,originMetres:activeOrigin},
  warehouse:{schema:"singularity.model-railway-warehouse.v1",...warehouse,center:{x:bayCenterX,y:0.9,z:bayCenterZ},installationCount:manifestInstallations.length,installations:manifestInstallations},
  geographicTerrainDisplay,
  hobbyShopFacade:{
    schema:"singularity.model-railway-hobby-shop-facade.v1",
    owner:"Economy",
    wall:"full-rear-warehouse-wall",
    sharedBoundary:"Experiences-renders-facade-and-entry;Economy-owns-stock-parts-and-catalogue",
    entryPositionMetres:{x:bayCenterX,y:0,z:shopWallZ},
    displayBayCount:shopBayCount,
    facadePartCount:shopFacadeParts.length,
    retailDisplayPartCount:retailDisplayScene.parts.length,
    retailDisplayCount:retailDisplayScene.displayCount,
    retailDisplays:retailDisplayScene.displays,
    decorationSurface:"shop-sign-band-and-sourced-boxed-locomotive-displays",
    inventoryIntegration:"consume-Economy-owned-shop-catalogue-and-asset-identities;no-local-duplicate-inventory"
  },
  controllers:{
    schema:"singularity.model-railway-mounted-controllers.v1",
    inputOwner:"FSM_UserIO-semantic-value-carriers",
    sourceAdapterOwner:"experience-host",
    executionOwner:"experience-host-and-Physics-controller",
    mounts:manifestInstallations.map(item=>item.controllerMount),
    cameraGestures:"host-local-and-separate-from-train-operation"
  },
  benchwork:{
    schema:benchwork.schema,tableId:benchwork.table.tableId,
    framingMemberCount:benchwork.members.length,plywoodPanelCount:benchwork.plywoodPanels.length,
    moduleBoundariesMetres:benchwork.moduleBoundariesMetres,evidenceClass:benchwork.evidenceClass
  },
  route:simulation.layout.route.map(point=>({...point,x:point.x+activeOrigin.x,z:point.z+activeOrigin.z})),
  freightVisuals:manifestFreightVisuals,
  consist:simulation.layout.consist.map(item=>{const entityIdentity=entityIdentityByKey.get(activeInstallation.layoutId+"."+item.stockId);if(entityIdentity===undefined)throw new Error("Consist car has no exported semantic entity identity: "+item.carId);return {...item,entityIdentity};}),
  trainId:initial.trainId,
  physics:{
    fixedStepSeconds:1/60,supplyVoltageVolts:12,supplyCurrentLimitAmperes:0.5,gradeRadians:0,
    parameterSetId:"illustrative-ho-electric-v1",parameterMaturity:"Illustrative",
    evidenceClass:"Physics-owned-HoElectricTrainStepper-via-dotnet-webassembly"
  },
  evidenceClass:"three-physical-railway-installations-with-mounted-controller-geometry;full-width-Economy-owned-Hobby-Shop-facade-with-sourced-retail-package-proxies;active-train-uses-Physics-integrated-motion;Renderer-exports-warehouse-geometry"
};
await mkdir(dirname(resolve(inputPath)),{recursive:true});
await mkdir(dirname(resolve(manifestPath)),{recursive:true});
await writeFile(inputPath,JSON.stringify(input));
await writeFile(manifestPath,JSON.stringify(manifest));
console.log("MODEL_RAILWAY_WAREHOUSE_INSTALLATIONS="+manifestInstallations.length);
console.log("MODEL_RAILWAY_INPUT_PARTS="+parts.length);
console.log("MODEL_RAILWAY_ACTIVE_TABLE="+benchwork.table.tableId);
