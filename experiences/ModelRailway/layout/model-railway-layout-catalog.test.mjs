import test from "node:test";
import assert from "node:assert/strict";
import {createModelRailwayLayoutCatalog,validateModelRailwayLayoutCatalog} from "./model-railway-layout-catalog.mjs";

test("deterministic research-informed catalogue contains 24 uniquely identified designs",()=>{
  const first=createModelRailwayLayoutCatalog();
  const second=createModelRailwayLayoutCatalog();
  assert.equal(first.planCount,24);
  assert.deepEqual(first,second);
  assert.equal(new Set(first.plans.map(plan=>plan.layoutId)).size,24);
  assert.equal(validateModelRailwayLayoutCatalog(first).valid,true);
});

test("every design is built from one or more physical plywood table modules",()=>{
  const catalog=createModelRailwayLayoutCatalog();
  for(const plan of catalog.plans) {
    assert.ok(plan.modules.length>=1);
    assert.equal(plan.footprint.moduleCount,plan.modules.length);
    assert.ok(plan.modules.every(module=>module.widthMetres===2.4384 && module.depthMetres===1.2192));
    assert.ok(plan.footprint.widthMetres>=2.4384);
    assert.ok(plan.footprint.depthMetres>=1.2192);
  }
  assert.ok(catalog.plans.some(plan=>plan.modules.length===4));
});

test("all 24 designs have bounded schematic track centerlines and industry sites",()=>{
  const catalog=createModelRailwayLayoutCatalog();
  const trackIds=new Set();
  for(const plan of catalog.plans) {
    assert.ok(plan.trackTopology.tracks.length>=3);
    for(const track of plan.trackTopology.tracks) {
      assert.ok(track.trackId);
      assert.ok(track.points.length>=2);
      for(const point of track.points) {
        assert.ok(point.x>=0 && point.x<=plan.footprint.widthMetres);
        assert.ok(point.z>=0 && point.z<=plan.footprint.depthMetres);
        assert.ok(Number.isFinite(point.y));
      }
    }
    assert.equal(plan.industrySites.length,plan.industries.length);
    assert.ok(plan.industrySites.every(site=>site.positionMetres.x>=0 && site.positionMetres.x<=plan.footprint.widthMetres && site.positionMetres.z>=0 && site.positionMetres.z<=plan.footprint.depthMetres));
    trackIds.add(plan.trackTopology.tracks.map(track=>track.trackId).join("|"));
  }
  assert.ok(trackIds.size>=8);
});

test("each landscape gets its own reproducible track geometry and aligned industry placement",()=>{
  const catalog=createModelRailwayLayoutCatalog();
  const signatures=catalog.plans.map(plan=>JSON.stringify(plan.trackTopology.tracks));
  assert.equal(new Set(signatures).size,24,"all 24 plan records must carry distinct track centerline geometry");
  for(const plan of catalog.plans) {
    const transform=plan.scenery.landscapeId==="cascade-foothills"?"identity"
      :plan.scenery.landscapeId==="high-plains"?"mirror-x":"mirror-z";
    assert.equal(plan.trackTopology.variantTransform,transform);
    for(const site of plan.industrySites) {
      assert.ok(site.positionMetres.x>=0 && site.positionMetres.x<=plan.footprint.widthMetres);
      assert.ok(site.positionMetres.z>=0 && site.positionMetres.z<=plan.footprint.depthMetres);
    }
  }
});

test("catalogue stress batch spans freight operations and distinct scenic terrain",()=>{
  const catalog=createModelRailwayLayoutCatalog();
  assert.equal(new Set(catalog.plans.map(plan=>plan.operatingConcept.operationId)).size,8);
  assert.equal(new Set(catalog.plans.map(plan=>plan.scenery.landscapeId)).size,3);
  assert.ok(catalog.plans.some(plan=>plan.cargo.includes("livestock")));
  assert.ok(catalog.plans.some(plan=>plan.cargo.includes("milk-crates")));
  assert.ok(catalog.plans.some(plan=>plan.cargo.includes("containers")));
  assert.ok(catalog.plans.some(plan=>plan.cargo.includes("grain")));
});

test("invalid duplicate identities and incomplete freight designs are rejected",()=>{
  const catalog=structuredClone(createModelRailwayLayoutCatalog());
  catalog.plans[1].layoutId=catalog.plans[0].layoutId;
  catalog.plans[2].industries=[];
  const result=validateModelRailwayLayoutCatalog(catalog);
  assert.equal(result.valid,false);
  assert.ok(result.errors.some(error=>error.includes("unique")));
  assert.ok(result.errors.some(error=>error.includes("freight operations")));
});

test("research references remain provenance metadata rather than copied plan content",()=>{
  const catalog=createModelRailwayLayoutCatalog();
  assert.ok(catalog.researchSources.some(source=>source.sourceId==="scarm-layout-archive"));
  assert.ok(catalog.researchSources.some(source=>source.sourceId==="mrh-track-plan-database"));
  assert.ok(catalog.plans.every(plan=>plan.provenance.statement.includes("Original operating concept")));
});
