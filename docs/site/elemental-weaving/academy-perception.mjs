const ASPECTS=Object.freeze(["Earth","Water","Air","Fire","Spirit","Soul"]);
const MODES=Object.freeze(["caster","good-mage","evil-mage","non-mage","completed"]);
/** Resolve the browser exhibit's observer presentation without changing spell state or audio audibility. */
export function resolveAcademyPerception(mode){
 if(!MODES.includes(mode))throw new RangeError("Unknown Academy observer mode.");
 const completedManifestation=mode==="completed";
 const visibleAspects=mode==="non-mage"?[]:mode==="good-mage"?ASPECTS.filter(aspect=>aspect!=="Soul"):mode==="evil-mage"?ASPECTS.filter(aspect=>aspect!=="Spirit"):[...ASPECTS];
 const handPositions=mode!=="non-mage"&&!completedManifestation;
 const inProgressFilaments=!completedManifestation&&mode!=="non-mage";
 const inProgressSphere=completedManifestation||mode==="caster"||mode==="good-mage"||mode==="evil-mage";
 return Object.freeze({mode,visibleAspects:Object.freeze(visibleAspects),handPositions,inProgressFilaments,inProgressSphere,completedManifestation,audibleToObserver:true});
}
