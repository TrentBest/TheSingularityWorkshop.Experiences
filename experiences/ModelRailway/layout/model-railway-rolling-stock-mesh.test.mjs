import test from "node:test";
import assert from "node:assert/strict";
import { createHoRollingStockMesh } from "./model-railway-rolling-stock-mesh.mjs";

const dimensions = {
  stockId:"showcase.ho.boxcar-01",
  kind:"freight-car",
  lengthMetres:0.12,
  widthMetres:0.035,
  heightMetres:0.045,
  wheelRadiusMetres:0.005,
  wheelThicknessMetres:0.002,
  gaugeMetres:0.0165,
  axleInsetMetres:0.022,
  windowCount:4,
};

test("HO freight car contains separate semantic body, glazing, doors, bogies, wheels and couplers",()=>{
  const stock=createHoRollingStockMesh(dimensions);
  assert.equal(stock.schema,"singularity.model-railway-rolling-stock-mesh.v1");
  assert.equal(stock.representationScale,"HO");
  assert.equal(stock.spatialUnit,"metres");
  for(const id of ["body-shell","roof","windows","doors","bogies","wheelsets","couplers"])
    assert.ok(stock.parts.some(part=>part.partId===id),`missing ${id}`);
  for(const part of stock.parts){
    assert.ok(part.positions.length>0);
    assert.ok(part.indices.length>0);
    assert.equal(part.indices.length%3,0);
    assert.ok(part.positions.every(Number.isFinite));
    assert.ok(part.indices.every(index=>Number.isInteger(index)&&index>=0&&index<part.positions.length/3));
  }
});

test("locomotive adds a cab, hood and headlights with distance tiers",()=>{
  const stock=createHoRollingStockMesh({...dimensions,stockId:"showcase.ho.locomotive-01",kind:"locomotive",windowCount:3});
  for(const id of ["cab","hood","headlights"]) assert.ok(stock.parts.some(part=>part.partId===id));
  assert.ok(stock.detailTiers.near.length>stock.detailTiers.mid.length);
  assert.ok(stock.detailTiers.mid.length>stock.detailTiers.far.length);
  assert.ok(stock.detailTiers.far.includes("body-shell"));
  assert.ok(!stock.detailTiers.far.includes("windows"));
});

test("detail tiers preserve stable semantic identities while reducing far-field parts",()=>{
  const stock=createHoRollingStockMesh(dimensions);
  assert.ok(stock.detailTiers.near.includes("wheelsets"));
  assert.ok(stock.detailTiers.mid.includes("wheelsets"));
  assert.ok(stock.detailTiers.far.includes("wheelsets"));
  assert.ok(stock.detailTiers.near.includes("couplers"));
  assert.ok(!stock.detailTiers.far.includes("couplers"));
  assert.ok(stock.detailTiers.near.length>stock.detailTiers.mid.length);
  assert.ok(stock.detailTiers.mid.length>stock.detailTiers.far.length);
});

test("invalid identities, dimensions, kinds and window counts fail closed",()=>{
  assert.throws(()=>createHoRollingStockMesh({...dimensions,stockId:"BAD ID"}),/stable normalized slug/);
  assert.throws(()=>createHoRollingStockMesh({...dimensions,lengthMetres:0}),/Length must be finite and positive/);
  assert.throws(()=>createHoRollingStockMesh({...dimensions,kind:"ship"}),/Unsupported rolling-stock kind/);
  assert.throws(()=>createHoRollingStockMesh({...dimensions,windowCount:65}),/Window count/);
  assert.throws(()=>createHoRollingStockMesh({...dimensions,widthMetres:0.01}),/wheel clearance/);
});

test("open flatcar exposes a deck and stake pockets instead of an enclosed body",()=>{
  const stock=createHoRollingStockMesh({...dimensions,freightCarStyle:"flatcar"});
  assert.equal(stock.freightCarStyle,"flatcar");
  assert.ok(stock.parts.some(part=>part.partId==="deck"));
  assert.ok(stock.parts.some(part=>part.partId==="stake-pockets"));
  assert.ok(!stock.parts.some(part=>part.partId==="body-shell"));
  assert.ok(!stock.parts.some(part=>part.partId==="roof"));
  assert.ok(!stock.parts.some(part=>part.partId==="doors"));
});
