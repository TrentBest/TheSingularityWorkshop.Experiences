const ASPECTS=Object.freeze(["Earth","Water","Air","Fire","Spirit","Soul"]);
const MODES=Object.freeze(["caster","good-mage","evil-mage","non-mage","completed"]);
/** Resolve the browser exhibit's observer presentation without changing spell state or audio audibility. */
export function resolveAcademyPerception(mode,postElbowContributions){
 if(postElbowContributions!==undefined&&(!Array.isArray(postElbowContributions)||postElbowContributions.some(aspect=>!ASPECTS.includes(aspect))))throw new TypeError("Post-elbow contributions must be known elemental aspects.");
 if(!MODES.includes(mode))throw new RangeError("Unknown Academy observer mode.");
 const completedManifestation=mode==="completed";
 const visibleAspects=mode==="non-mage"?[]:mode==="good-mage"?ASPECTS.filter(aspect=>aspect!=="Soul"):mode==="evil-mage"?ASPECTS.filter(aspect=>aspect!=="Spirit"):[...ASPECTS];
 const handPositions=mode!=="non-mage"&&!completedManifestation;
 const inProgressFilaments=!completedManifestation&&mode!=="non-mage";
 // An omitted contribution snapshot preserves the exhibit's legacy visible-sphere behavior.
 // Once an explicit snapshot is supplied, visibility is derived only from contributions
 // the observer is permitted to see.
 const inProgressSphere=completedManifestation||mode==="caster"||(mode!=="non-mage"&&(postElbowContributions===undefined||visibleAspects.some(aspect=>postElbowContributions.includes(aspect))));
 return Object.freeze({mode,visibleAspects:Object.freeze(visibleAspects),handPositions,inProgressFilaments,inProgressSphere,completedManifestation,audibleToObserver:true});
}
