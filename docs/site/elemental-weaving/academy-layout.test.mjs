import assert from "node:assert/strict";
import test from "node:test";
import {createRuneLayout} from "./academy-layout.mjs";
test("Five emblems have Spirit fixed at the upper vertex",()=>{
 const layout=createRuneLayout(42n);
 assert.equal(layout.placements.length,5);
 assert.equal(layout.placements[0].aspect,"Spirit");
 assert.equal(new Set(layout.placements.map(x=>x.aspect)).size,5);
 assert.ok(layout.placements.slice(1).every(x=>x.y<layout.placements[0].y));
 assert.deepEqual(layout.placements.slice(1).map(x=>x.aspect).sort(),["Air","Earth","Fire","Water"]);
});
test("Seed zero matches the C# domain golden vector",()=>{
 assert.deepEqual(createRuneLayout(0n).placements.map(x=>x.aspect),["Spirit","Air","Water","Earth","Fire"]);
});
test("Same seed and inputs reproduce the same ordered layout",()=>{
 assert.deepEqual(createRuneLayout(20261213n,"academy-forward",.42),createRuneLayout(20261213n,"academy-forward",.42));
});
test("All vertices have equal radius",()=>{
 const layout=createRuneLayout(17n,"academy-forward",.42);
 for(const p of layout.placements)assert.ok(Math.abs(Math.hypot(p.x,p.y,p.z)-.42)<1e-9);
});
test("Invalid seed, frame and radius are rejected",()=>{
 assert.throws(()=>createRuneLayout(-1n));
 assert.throws(()=>createRuneLayout(1n," "));
 assert.throws(()=>createRuneLayout(1n,"forward",0));
});
