import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { validateModelRailwayCatalogue } from "../catalog/model-railway-catalog.mjs";

const catalogueUrl = new URL("../catalog/model-railway-catalog.example.json", import.meta.url);
const sceneryUrl = new URL("./sacramento-ogden-historic-scenery.v1.json", import.meta.url);
const catalogue = JSON.parse(await readFile(catalogueUrl, "utf8"));
const scenery = JSON.parse(await readFile(sceneryUrl, "utf8"));

test("historic Golden Spike locomotive prototypes are source-backed and distinct from retail models", () => {
  const result = validateModelRailwayCatalogue(catalogue);
  assert.equal(result.valid, true, JSON.stringify(result.errors));

  const jupiter = catalogue.items.find(item => item.itemId === "prototype.central-pacific.no-60.jupiter");
  const no119 = catalogue.items.find(item => item.itemId === "prototype.union-pacific.no-119");
  assert.ok(jupiter);
  assert.ok(no119);
  for (const item of [jupiter, no119]) {
    assert.equal(item.recordStatus, "sourced");
    assert.deepEqual(item.scaleCompatibility, ["FULL_SIZE"]);
    assert.deepEqual(item.manufacturerPartNumbers, []);
    assert.equal(item.simulationProfile, null);
    assert.ok(item.sources.some(source => source.uri.includes("nps.gov/gosp/")));
    assert.ok(item.claims.every(claim => claim.sourceIds.length > 0));
    assert.ok(item.claims.every(claim => claim.sourceIds.every(id => item.sources.some(source => source.sourceId === id))));
  }
  assert.notEqual(jupiter.prototype.builder, no119.prototype.builder);
  assert.equal(jupiter.claims.find(claim => claim.property === "wheelArrangement").value, "4-4-0");
  assert.equal(no119.claims.find(claim => claim.property === "wheelArrangement").value, "4-4-0");
  assert.ok(catalogue.items.some(item => item.itemId === "starter.ho.scenery.snow-shed-01" && item.recordStatus === "research-seed"));
  assert.ok(catalogue.items.some(item => item.itemId === "starter.ho.bridge.trestle-01" && item.recordStatus === "research-seed"));
  assert.ok(catalogue.items.filter(item => item.itemId.startsWith("starter.ho.scenery.") || item.itemId.startsWith("starter.ho.tunnel.") || item.itemId.startsWith("starter.ho.bridge.") || item.itemId.startsWith("starter.ho.building.")).every(item => item.manufacturerPartNumbers.length === 0 && item.sources.length === 0));
  assert.equal(jupiter.prototype.railwayOrOperator, "Central Pacific Railroad");
  assert.equal(no119.prototype.railwayOrOperator, "Union Pacific Railroad");
});

test("historic scenery research has unique identities and resolvable source provenance", () => {
  assert.equal(scenery.schema, "singularity.model-railway-historic-scenery.v1");
  const sourceIds = new Set(scenery.sources.map(source => source.sourceId));
  assert.equal(sourceIds.size, scenery.sources.length);

  const regionIds = new Set();
  const featureIds = new Set();
  for (const region of scenery.sceneryRegions) {
    assert.ok(!regionIds.has(region.regionId), region.regionId);
    regionIds.add(region.regionId);
    assert.equal(region.routeMeasureHintKm.length, 2);
    assert.ok(region.routeMeasureHintKm[0] < region.routeMeasureHintKm[1]);
    for (const feature of region.motifs) {
      assert.ok(!featureIds.has(feature.featureId), feature.featureId);
      featureIds.add(feature.featureId);
      assert.ok(feature.sourceIds.length > 0, feature.featureId);
      for (const sourceId of feature.sourceIds) assert.ok(sourceIds.has(sourceId), sourceId);
    }
  }
  assert.ok(scenery.historicalTimeline.some(event => event.eventId === "promontory-connection" && event.date === "1869-05-10"));
  assert.ok(scenery.historicalTimeline.some(event => event.eventId === "ogden-junction" && event.date === "1870"));
  for (const event of scenery.historicalTimeline) {
    assert.ok(event.sourceIds.length > 0, event.eventId);
    for (const sourceId of event.sourceIds) assert.ok(sourceIds.has(sourceId), sourceId);
  }
  assert.ok(scenery.sceneryRegions.some(region => region.regionId === "donner-sierra"));
  assert.ok(scenery.sceneryRegions.find(region => region.regionId === "donner-sierra").motifs.some(feature => feature.featureId === "snow-sheds"));
  assert.ok(scenery.implementationRules.some(rule => rule.includes("Workshop Renderer/Visualize")));
});

test("manufacturer-backed HO shop stock carries product identity and compatibility evidence", () => {
  const result = validateModelRailwayCatalogue(catalogue);
  assert.equal(result.valid, true, JSON.stringify(result.errors));
  const expected = [
    ["bachmann.ho.gp38-2.csx-2640.61720", "61720", "bachmanntrains.com"],
    ["bachmann.ho.gp38-2.wisconsin-central-2001.61712", "61712", "bachmanntrains.com"],
    ["bachmann.ho.gp40.western-pacific-3508.63541", "63541", "bachmanntrains.com"],
    ["atlas.ho.code83.track.straight-9in.0520", "0520", "atlasrr.com"],
    ["atlas.ho.code83.turnout.left-6.0505", "0505", "atlasrr.com"],
    ["atlas.ho.roundhouse.0709", "0709", "atlasrr.com"],
    ["bachmann.ho.freight.40ft-boxcar.drgw-68968.16006", "16006", "bachmanntrains.com"],
    ["bachmann.ho.caboose.wide-vision.union-pacific-25743.17701", "17701", "bachmanntrains.com"],
    ["bachmann.ho.passenger.1900s-68ft.southern-pacific-1133.12806", "12806", "bachmanntrains.com"]
  ];
  for (const [itemId, partNumber, domain] of expected) {
    const item = catalogue.items.find(candidate => candidate.itemId === itemId);
    assert.ok(item, itemId);
    assert.equal(item.recordStatus, "sourced");
    assert.deepEqual(item.scaleCompatibility, ["HO"]);
    assert.equal(item.manufacturerPartNumbers[0].partNumber, partNumber);
    assert.ok(item.sources.some(source => new URL(source.uri).hostname.endsWith(domain)));
    assert.ok(item.claims.length > 0);
    assert.ok(item.claims.every(claim => claim.status === "sourced"));
    assert.ok(item.claims.every(claim => claim.sourceIds.length > 0));
    assert.ok(item.claims.every(claim => claim.sourceIds.every(sourceId => item.sources.some(source => source.sourceId === sourceId))));
  }
  const turnout = catalogue.items.find(item => item.itemId === "atlas.ho.code83.turnout.left-6.0505");
  assert.equal(turnout.claims.find(claim => claim.property === "frogNumber").value, 6);
  const track = catalogue.items.find(item => item.itemId === "atlas.ho.code83.track.straight-9in.0520");
  assert.equal(track.claims.find(claim => claim.property === "piecesPerPackage").value, 6);
  const roundhouse = catalogue.items.find(item => item.itemId === "atlas.ho.roundhouse.0709");
  assert.equal(roundhouse.claims.find(claim => claim.property === "stallCount").value, 3);
  const boxcar = catalogue.items.find(item => item.itemId === "bachmann.ho.freight.40ft-boxcar.drgw-68968.16006");
  assert.equal(boxcar.claims.find(claim => claim.property === "prototypeCarType").value, "40-foot boxcar");
  const caboose = catalogue.items.find(item => item.itemId === "bachmann.ho.caboose.wide-vision.union-pacific-25743.17701");
  assert.equal(caboose.claims.find(claim => claim.property === "prototypeCarType").value, "36-foot wide-vision caboose");
  const passenger = catalogue.items.find(item => item.itemId === "bachmann.ho.passenger.1900s-68ft.southern-pacific-1133.12806");
  assert.equal(passenger.claims.find(claim => claim.property === "prototypeCarType").value, "68-foot passenger car");
});
