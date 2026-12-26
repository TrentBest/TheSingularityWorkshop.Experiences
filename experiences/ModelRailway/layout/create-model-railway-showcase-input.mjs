import { mkdir, writeFile } from "node:fs/promises";
import { dirname, resolve } from "node:path";
import { createStarterRailwaySimulation } from "./model-railway-starter-layout.mjs";
import { createRailwayBenchworkAssembly } from "./model-railway-benchwork.mjs";
import { createRailwayBenchworkRenderParts } from "./model-railway-benchwork-render.mjs";

const [inputPath, manifestPath, selectedLayoutId = "oval", selectedTableId] = process.argv.slice(2);
if (!inputPath || !manifestPath) {
  throw new Error("Usage: node create-model-railway-showcase-input.mjs <frame-input.json> <railway-manifest.json> [oval|figure-eight|over-under] [table-preset]");
}
const defaults = [
  { layoutId:"oval", tableId:"home-compact" },
  { layoutId:"figure-eight", tableId:"intermediate-scenic" },
  { layoutId:"over-under", tableId:"freight-yard" },
];
const selected = defaults.find(item=>item.layoutId===selectedLayoutId);
if(!selected) throw new RangeError("Unknown selected railway layout: "+selectedLayoutId);
const installations = defaults.map(item=>({
  ...item,
  tableId:item.layoutId===selectedLayoutId ? (selectedTableId ?? item.tableId) : item.tableId,
  active:item.layoutId===selectedLayoutId
}));
const gapMetres=1.5;
const totalTableWidth=installations.reduce((sum,item)=>sum+createRailwayBenchworkAssembly(item.tableId).table.widthMetres,0);
const maximumTableDepth=Math.max(...installations.map(item=>createRailwayBenchworkAssembly(item.tableId).table.depthMetres));
const warehouse={widthMetres:totalTableWidth+gapMetres*(installations.length-1)+4,depthMetres:maximumTableDepth+8,heightMetres:5.2};
let cursorX=2;
for(const installation of installations){
  const benchwork=createRailwayBenchworkAssembly(installation.tableId);
  installation.simulation=createStarterRailwaySimulation({layoutId:installation.layoutId,tableId:installation.tableId});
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

const manifestInstallations=[];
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
  manifestInstallations.push({
    layoutId:current.layout.layoutId,
    displayName:installation.layoutId==="oval"?"Compact home railroad":installation.layoutId==="figure-eight"?"Intermediate scenic railroad":"Freight yard railroad",
    tableId:installation.tableId,
    originMetres:origin,
    widthMetres:current.layout.table.widthMetres,
    depthMetres:current.layout.table.depthMetres,
    active:installation.active
  });
}
const bayCenterX=warehouse.widthMetres/2;
const bayCenterZ=warehouse.depthMetres/2;
addWarehouseBox("warehouse:concrete-floor","warehouse-floor","warehouse-concrete",
  {x:bayCenterX,y:-0.08,z:bayCenterZ},{x:warehouse.widthMetres,y:0.16,z:warehouse.depthMetres});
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
  benchwork:{
    schema:benchwork.schema,tableId:benchwork.table.tableId,
    framingMemberCount:benchwork.members.length,plywoodPanelCount:benchwork.plywoodPanels.length,
    moduleBoundariesMetres:benchwork.moduleBoundariesMetres,evidenceClass:benchwork.evidenceClass
  },
  route:simulation.layout.route.map(point=>({...point,x:point.x+activeOrigin.x,z:point.z+activeOrigin.z})),
  consist:simulation.layout.consist.map(item=>{const entityIdentity=entityIdentityByKey.get(activeInstallation.layoutId+"."+item.stockId);if(entityIdentity===undefined)throw new Error("Consist car has no exported semantic entity identity: "+item.carId);return {...item,entityIdentity};}),
  trainId:initial.trainId,
  physics:{
    fixedStepSeconds:1/60,supplyVoltageVolts:12,supplyCurrentLimitAmperes:0.5,gradeRadians:0,
    parameterSetId:"illustrative-ho-electric-v1",parameterMaturity:"Illustrative",
    evidenceClass:"Physics-owned-HoElectricTrainStepper-via-dotnet-webassembly"
  },
  evidenceClass:"three-physical-railway-installations-in-one-warehouse;active-train-uses-Physics-integrated-motion;Renderer-exports-benchwork-and-warehouse-geometry"
};
await mkdir(dirname(resolve(inputPath)),{recursive:true});
await mkdir(dirname(resolve(manifestPath)),{recursive:true});
await writeFile(inputPath,JSON.stringify(input));
await writeFile(manifestPath,JSON.stringify(manifest));
console.log("MODEL_RAILWAY_WAREHOUSE_INSTALLATIONS="+manifestInstallations.length);
console.log("MODEL_RAILWAY_INPUT_PARTS="+parts.length);
console.log("MODEL_RAILWAY_ACTIVE_TABLE="+benchwork.table.tableId);
