import assert from "node:assert/strict";
import test from "node:test";
import {createRuneLayout} from "./academy-layout.mjs";

test("Spirit and Soul are mutually exclusive vertical anchors",()=>{
 const spirit=createRuneLayout(42n,"Spirit"),soul=createRuneLayout(42n,"Soul");
 assert.equal(spirit.placements.length,5);assert.equal(soul.placements.length,5);
 assert.equal(spirit.placements[0].element,"Spirit");assert.equal(soul.placements[0].element,"Soul");
 assert.ok(spirit.placements.slice(1).every(p=>p.y<spirit.placements[0].y));
 assert.ok(soul.placements.slice(1).every(p=>p.y>soul.placements[0].y));
 assert.equal(spirit.placements.some(p=>p.element==="Soul"),false);
 assert.equal(soul.placements.some(p=>p.element==="Spirit"),false);
});
test("Seed zero matches the C# domain golden vector",()=>{
 const layout=createRuneLayout(0n,"Spirit");
 assert.deepEqual(layout.placements.map(p=>p.element),["Spirit","Air","Water","Earth","Fire"]);
});
test("Same seed and inputs reproduce the same ordered layout",()=>{
 assert.deepEqual(createRuneLayout(20261213n,"Soul","academy-forward",0.42),createRuneLayout(20261213n,"Soul","academy-forward",0.42));
});
test("All vertices have equal radius",()=>{
 const layout=createRuneLayout(17n,"Spirit","academy-forward",0.42);
 for(const p of layout.placements)assert.ok(Math.abs(Math.hypot(p.x,p.y,p.z)-0.42)<1e-9);
});
test("Invalid alignment, seed, frame, and radius are rejected",()=>{
 assert.throws(()=>createRuneLayout(1n,"Darkness"));
 assert.throws(()=>createRuneLayout(-1n,"Spirit"));
 assert.throws(()=>createRuneLayout(1n,"Spirit"," "));
 assert.throws(()=>createRuneLayout(1n,"Spirit","forward",0));
});
