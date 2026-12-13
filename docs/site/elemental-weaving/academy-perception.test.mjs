import assert from "node:assert/strict";
import test from "node:test";
import {resolveAcademyPerception} from "./academy-perception.mjs";
const ALL=["Earth","Water","Air","Fire","Spirit","Soul"];
test("caster sees every in-progress aspect, hand positions and sphere",()=>{
 const p=resolveAcademyPerception("caster");
 assert.deepEqual(p.visibleAspects,ALL);assert.equal(p.handPositions,true);assert.equal(p.inProgressFilaments,true);assert.equal(p.inProgressSphere,true);assert.equal(p.completedManifestation,false);
});
test("good-aligned observer cannot see Soul runes or filaments",()=>{
 const p=resolveAcademyPerception("good-mage");
 assert.ok(!p.visibleAspects.includes("Soul"));assert.deepEqual(p.visibleAspects,["Earth","Water","Air","Fire","Spirit"]);assert.equal(p.handPositions,true);assert.equal(p.inProgressSphere,true);
});
test("evil-aligned observer cannot see Spirit runes or filaments",()=>{
 const p=resolveAcademyPerception("evil-mage");
 assert.ok(!p.visibleAspects.includes("Spirit"));assert.deepEqual(p.visibleAspects,["Earth","Water","Air","Fire","Soul"]);assert.equal(p.handPositions,true);assert.equal(p.inProgressSphere,true);
});
test("non-mage sees no in-progress magical layer but casting remains audible",()=>{
 const p=resolveAcademyPerception("non-mage");
 assert.deepEqual(p.visibleAspects,[]);assert.equal(p.handPositions,false);assert.equal(p.inProgressFilaments,false);assert.equal(p.inProgressSphere,false);assert.equal(p.audibleToObserver,true);
});
test("completed manifestation is visible to every observer and has no active teaching layers",()=>{
 const p=resolveAcademyPerception("completed");
 assert.deepEqual(p.visibleAspects,ALL);assert.equal(p.completedManifestation,true);assert.equal(p.inProgressFilaments,false);assert.equal(p.handPositions,false);assert.equal(p.inProgressSphere,true);assert.equal(p.audibleToObserver,true);
});
test("unknown observer modes fail closed",()=>assert.throws(()=>resolveAcademyPerception("spectator"),RangeError));

test("aligned magic-user sees an in-progress sphere only when it contains a visible contribution",()=>{
 const spirit=resolveAcademyPerception("good-mage",["Soul"]);
 const soul=resolveAcademyPerception("evil-mage",["Spirit"]);
 const visible=resolveAcademyPerception("good-mage",["Fire"]);
 assert.equal(spirit.inProgressSphere,false);assert.equal(soul.inProgressSphere,false);assert.equal(visible.inProgressSphere,true);
});
test("caster retains own sphere visibility without a contribution and invalid contributions fail closed",()=>{
 assert.equal(resolveAcademyPerception("caster").inProgressSphere,true);
 assert.throws(()=>resolveAcademyPerception("good-mage",["Lightning"]),TypeError);
});
