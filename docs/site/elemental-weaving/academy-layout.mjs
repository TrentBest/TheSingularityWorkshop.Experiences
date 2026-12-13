const MASK_64=(1n<<64n)-1n;
const COMMON=["Earth","Water","Air","Fire"];
const VERTICES=[[0,1],[-0.5877852522924731,0.8090169943749475],[-0.9510565162951535,-0.3090169943749474],[0.9510565162951535,-0.3090169943749474],[0.5877852522924731,0.8090169943749475]];
function nextSplitMix64(state){
 const next=(state+0x9E3779B97F4A7C15n)&MASK_64;let value=next;
 value=((value^(value>>30n))*0xBF58476D1CE4E5B9n)&MASK_64;
 value=((value^(value>>27n))*0x94D049BB133111EBn)&MASK_64;
 return {state:next,value:value^(value>>31n)};
}
export function createRuneLayout(seed,alignmentAspect="Spirit",coordinateFrameId="viewer-forward",radiusMeters=0.35){
 const value=typeof seed==="bigint"?seed:BigInt(seed);
 if(value<0n||value>MASK_64)throw new RangeError("Seed must be an unsigned 64-bit integer.");
 if(alignmentAspect!=="Spirit"&&alignmentAspect!=="Soul")throw new RangeError("Alignment aspect must be Spirit or Soul.");
 if(typeof coordinateFrameId!=="string"||!coordinateFrameId.trim())throw new TypeError("Coordinate frame is required.");
 if(!Number.isFinite(radiusMeters)||radiusMeters<=0)throw new RangeError("Radius must be finite and positive.");
 const common=[...COMMON];let state=value;
 for(let i=common.length-1;i>0;i--){const n=nextSplitMix64(state);state=n.state;const j=Number(n.value%BigInt(i+1));[common[i],common[j]]=[common[j],common[i]];}
 const orientation=alignmentAspect==="Spirit"?1:-1;
 const placements=VERTICES.map((v,i)=>Object.freeze({vertexIndex:i,aspect:i===0?alignmentAspect:common[i-1],x:v[0]*radiusMeters*orientation,y:v[1]*radiusMeters*orientation,z:0}));
 return Object.freeze({schemaVersion:1,seed:value.toString(),coordinateFrameId:coordinateFrameId.trim(),radiusMeters,alignmentAspect,placements:Object.freeze(placements)});
}
