import assert from "node:assert/strict";
import test from "node:test";
import {createRuneLayout} from "./academy-layout.mjs";
test("Spirit and Soul are mutually exclusive vertical anchors",()=>{
 const spirit=createRuneLayout(42n,"Spirit"),soul=createRuneLayout(42n,"Soul");
 assert.equal(spirit.placements.length,5);assert.equal(soul.placements.length,5);
 assert.equal(spirit.placements[0].aspect,"Spirit");assert.equal(soul.placements[0].aspect,"Soul");
 assert.ok(spirit.placements.slice(1).every(p=>p.y<spirit.placements[0].y));
 assert.ok(soul.placements.slice(1).every(p=>p.y>soul.placements[0].y));
 assert.equal(spirit.placements.some(p=>p.aspect==="Soul"),false);
 assert.equal(soul.placements.some(p=>p.aspect==="Spirit"),false);
});
test("Seed zero matches the C# domain golden vector",()=>{
 assert.deepEqual(createRuneLayout(0n,"Spirit").placements.map(p=>p.aspect),["Spirit","Air","Water","Earth","Fire"]);
 assert.deepEqual(createRuneLayout(0n,"Soul").placements.map(p=>p.aspect),["Soul","Air","Water","Earth","Fire"]);
});
test("Same seed and inputs reproduce the same ordered layout",()=>{
 assert.deepEqual(createRuneLayout(20261213n,"Soul","academy-forward",.42),createRuneLayout(20261213n,"Soul","academy-forward",.42));
});
test("All vertices have equal radius",()=>{
 for(const alignment of ["Spirit","Soul"]){
  const layout=createRuneLayout(17n,alignment,"academy-forward",.42);
  for(const p of layout.placements)assert.ok(Math.abs(Math.hypot(p.x,p.y,p.z)-.42)<1e-9);
 }
});
test("Invalid alignment, seed, frame and radius are rejected",()=>{
 assert.throws(()=>createRuneLayout(1n,"Darkness"));
 assert.throws(()=>createRuneLayout(-1n,"Spirit"));
 assert.throws(()=>createRuneLayout(1n,"Spirit"," "));
 assert.throws(()=>createRuneLayout(1n,"Spirit","forward",0));
});

test("Unsigned 64-bit boundary seeds are accepted and overflow is rejected",()=>{
 const maximum=(1n<<64n)-1n;
 assert.equal(createRuneLayout(maximum,"Spirit").seed,maximum.toString());
 assert.throws(()=>createRuneLayout(maximum+1n,"Spirit"),RangeError);
});
