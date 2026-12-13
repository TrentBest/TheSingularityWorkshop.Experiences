import {createRuneLayout} from "./academy-layout.mjs";
import {resolveAcademyPerception} from "./academy-perception.mjs";
const glyphs={Earth:"🜃",Water:"🜄",Air:"🜁",Fire:"🜂",Spirit:"✧",Soul:"◈"};
const field=document.getElementById("rune-field"),observer=document.getElementById("observer"),alignment=document.getElementById("alignment"),seed=document.getElementById("seed"),filamentLayer=document.getElementById("element-filaments");
const guidanceContext=document.getElementById("guidance-context"),campusGuidance=document.getElementById("campus-guidance"),guidanceStatus=document.getElementById("guidance-status");
const left=document.getElementById("trigger-left"),right=document.getElementById("trigger-right"),begin=document.getElementById("begin-cast"),buttons=document.getElementById("rune-buttons");
const status=document.getElementById("academy-status"),perception=document.getElementById("perception-note"),sphere=document.getElementById("casting-sphere");
const soundButton=document.getElementById("hear-cue"),readout=document.getElementById("layout-readout");
const MAX_SEED=(1n<<64n)-1n;\nlet selected="Fire",admitted=false,activeAspects=new Set();\nfunction readSeed(){\n const raw=seed.value.trim();\n if(!/^[0-9]{1,20}$/.test(raw))throw new RangeError("Enter an unsigned 64-bit integer seed using digits only.");\n const value=BigInt(raw);\n if(value>MAX_SEED)throw new RangeError("Seed must not exceed 18446744073709551615.");\n return value;\n}
function updateAdmission(){
 const ready=left.checked&&right.checked;begin.disabled=!ready;
 document.getElementById("admission-state").textContent=ready?"Both triggers held — stance can be admitted.":"Hold both triggers together to enter the casting stance.";
 if(!ready&&admitted){admitted=false;field.classList.remove("casting");status.textContent="A trigger was released. The simulated stance is closed.";applyPerception();}
}
function playCue(aspect){
 const slug=aspect.toLowerCase();
 const player=new Audio("./audio/"+slug+".wav");
 player.preload="none";player.volume=.72;
 player.play().then(()=>{
  selected=aspect;soundButton.textContent="Hear "+aspect+" cue";
  status.textContent="Original "+aspect+" Academy SFX asset playing. Mono source cue; the host spatializes.";
 }).catch(()=>{
  status.textContent="The "+aspect+" SFX asset could not be played by this browser.";
 });
}

function applyPerception(){
 const mode=observer.value,policy=resolveAcademyPerception(mode,[...activeAspects]);
 const visible=new Set(policy.visibleAspects);
 for(const button of buttons.querySelectorAll(".rune"))button.hidden=!visible.has(button.dataset.aspect);
 for(const filament of field.querySelectorAll(".filament"))filament.classList.toggle("concealed",!admitted||!activeAspects.has(filament.dataset.aspect)||!visible.has(filament.dataset.aspect)||!policy.inProgressFilaments);
 document.getElementById("hand-positions").classList.toggle("concealed",!policy.handPositions);
 const sphereVisible=policy.completedManifestation||(admitted&&policy.inProgressSphere);
 sphere.classList.toggle("manifested",policy.completedManifestation);sphere.classList.toggle("growing",admitted&&!policy.completedManifestation&&policy.inProgressSphere);sphere.classList.toggle("concealed",!sphereVisible);
 perception.textContent=mode==="non-mage"?"The in-progress emblems, filaments, hand positions and sphere are unseen. The cast remains audible: use the cue button below.":mode==="good-mage"?"A good-aligned observer cannot perceive Soul energy. Hand positions and other visible contributions remain clues.":mode==="evil-mage"?"An evil-aligned observer cannot perceive Spirit energy. Hand positions and other visible contributions remain clues.":mode==="completed"?"The spell has manifested. Its completed effect is visible to every observer class.":"The caster sees their own active emblems and the teaching projection.";
}
function applyGuidance(){
 const onCampus=guidanceContext.value==="campus";
 campusGuidance.hidden=!onCampus;
 guidanceStatus.textContent=onCampus
  ?"Campus lesson guidance is active: ghost hands, connection order, cadence, hold and strain warnings are available."
  :"Beyond campus, instructional prompts are absent. The same spell recipe and evaluator remain in force.";
}
function render(){
 let layout;\n try{layout=createRuneLayout(readSeed(),alignment.value,"academy-forward",.42);seed.setCustomValidity("");}\n catch(error){seed.setCustomValidity(error.message);readout.textContent=error.message;status.textContent=error.message;return;}\n buttons.replaceChildren();activeAspects=new Set(layout.placements.map(p=>p.aspect));
 for(const p of layout.placements){
  const path=filamentLayer.querySelector('[data-aspect="'+p.aspect+'"]');
  if(path){
   const x=300+(p.x/layout.radiusMeters)*210,y=300-(p.y/layout.radiusMeters)*210;
   const controlX=(x+300)/2+(x-300)*.08,controlY=(y+300)/2-18;
   path.setAttribute("d","M "+x.toFixed(1)+" "+y.toFixed(1)+" Q "+controlX.toFixed(1)+" "+controlY.toFixed(1)+" 300 300");
  }
 }
 for(const p of layout.placements){
  const b=document.createElement("button");b.type="button";b.className="rune";b.dataset.aspect=p.aspect;
  b.style.left="calc(50% + "+(p.x/layout.radiusMeters*39)+"%)";b.style.top="calc(50% - "+(p.y/layout.radiusMeters*39)+"%)";
  b.setAttribute("aria-label",p.aspect+" emblem. Activate to hear its original mono source sound cue.");
  const glyph=document.createElement("span");glyph.className="rune-glyph";glyph.textContent=glyphs[p.aspect];
  const label=document.createElement("span");label.className="rune-label";label.textContent=p.aspect;b.append(glyph,label);
  b.addEventListener("click",()=>playCue(p.aspect));buttons.append(b);
 }
 readout.textContent="Seed "+layout.seed+" · "+layout.coordinateFrameId+" · "+layout.alignmentAspect+" anchor · "+layout.placements.map(p=>p.aspect).join(" / ");applyPerception();
}
left.addEventListener("change",updateAdmission);right.addEventListener("change",updateAdmission);
alignment.addEventListener("change",render);observer.addEventListener("change",applyPerception);guidanceContext.addEventListener("change",applyGuidance);seed.addEventListener("change",render);
document.getElementById("reshuffle").addEventListener("click",()=>{try{seed.value=String((readSeed()+1n)&MAX_SEED);render();}catch(error){seed.setCustomValidity(error.message);readout.textContent=error.message;status.textContent=error.message;seed.reportValidity();}});
begin.addEventListener("click",()=>{if(!left.checked||!right.checked)return;admitted=true;field.classList.add("casting");status.textContent="Dual-trigger gate admitted. Filaments are an illustration, not evaluator output.";applyPerception();});
document.getElementById("reset-lesson").addEventListener("click",()=>{left.checked=false;right.checked=false;admitted=false;field.classList.remove("casting");observer.value="caster";updateAdmission();render();status.textContent="Lesson reset. No spell has been evaluated or completed.";});
soundButton.addEventListener("click",()=>playCue(selected));
render();updateAdmission();applyGuidance();
