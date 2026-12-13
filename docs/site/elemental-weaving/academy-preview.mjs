import {createRuneLayout} from "./academy-layout.mjs";
const glyphs={Earth:"🜃",Water:"🜄",Air:"🜁",Fire:"🜂",Spirit:"✧",Soul:"◈"};
const sounds={Earth:{type:"triangle",from:58,to:42,filter:260},Water:{type:"sine",from:310,to:520,filter:1800},Air:{type:"triangle",from:640,to:920,filter:4200},Fire:{type:"sawtooth",from:130,to:78,filter:760},Spirit:{type:"sine",from:440,to:660,filter:3200},Soul:{type:"square",from:116,to:82,filter:540}};
const field=document.getElementById("rune-field"),observer=document.getElementById("observer"),alignment=document.getElementById("alignment"),seed=document.getElementById("seed");
const left=document.getElementById("trigger-left"),right=document.getElementById("trigger-right"),begin=document.getElementById("begin-cast"),buttons=document.getElementById("rune-buttons");
const status=document.getElementById("academy-status"),perception=document.getElementById("perception-note"),sphere=document.getElementById("casting-sphere");
const soundButton=document.getElementById("hear-cue"),readout=document.getElementById("layout-readout");
let selected="Fire",admitted=false,audio=null;
function updateAdmission(){
 const ready=left.checked&&right.checked;begin.disabled=!ready;
 document.getElementById("admission-state").textContent=ready?"Both triggers held — stance can be admitted.":"Hold both triggers together to enter the casting stance.";
 if(!ready&&admitted){admitted=false;field.classList.remove("casting");status.textContent="A trigger was released. The simulated stance is closed.";}
}
function playCue(aspect){
 const AudioType=window.AudioContext||window.webkitAudioContext;
 if(!AudioType){status.textContent="Web Audio is unavailable; the aspect's authored acoustic identity remains defined.";return;}
 audio??=new AudioType();
 audio.resume().then(()=>{
  const p=sounds[aspect],now=audio.currentTime,osc=audio.createOscillator(),filter=audio.createBiquadFilter(),gain=audio.createGain();
  osc.type=p.type;osc.frequency.setValueAtTime(p.from,now);osc.frequency.exponentialRampToValueAtTime(p.to,now+.62);
  filter.type="lowpass";filter.frequency.setValueAtTime(p.filter,now);
  gain.gain.setValueAtTime(.0001,now);gain.gain.exponentialRampToValueAtTime(.065,now+.06);gain.gain.exponentialRampToValueAtTime(.0001,now+.72);
  osc.connect(filter);filter.connect(gain);gain.connect(audio.destination);osc.start(now);osc.stop(now+.75);
  selected=aspect;soundButton.textContent="Hear "+aspect+" cue";status.textContent="Browser-synthesized "+aspect+" cue preview. Not a spatial audio asset.";
 });
}
function isVisible(aspect,mode){if(mode==="non-mage")return false;if(mode==="good-mage"&&aspect==="Soul")return false;if(mode==="evil-mage"&&aspect==="Spirit")return false;return true;}
function applyPerception(){
 const mode=observer.value,completed=mode==="completed";
 for(const button of buttons.querySelectorAll(".rune"))button.hidden=!(completed||isVisible(button.dataset.aspect,mode));
 sphere.classList.toggle("manifested",completed);sphere.classList.toggle("growing",admitted&&!completed);
 perception.textContent=mode==="non-mage"?"The in-progress emblems are unseen. The cast remains audible: use the cue button below.":mode==="good-mage"?"A good-aligned observer cannot perceive Soul energy. Hand positions and other visible contributions remain clues.":mode==="evil-mage"?"An evil-aligned observer cannot perceive Spirit energy. Hand positions and other visible contributions remain clues.":completed?"The spell has manifested. Its completed effect is visible to every observer class.":"The caster sees their own active emblems and the teaching projection.";
}
function render(){
 const layout=createRuneLayout(BigInt(seed.value||"0"),alignment.value,"academy-forward",.42);buttons.replaceChildren();
 for(const p of layout.placements){
  const b=document.createElement("button");b.type="button";b.className="rune";b.dataset.aspect=p.aspect;
  b.style.left="calc(50% + "+(p.x/layout.radiusMeters*39)+"%)";b.style.top="calc(50% - "+(p.y/layout.radiusMeters*39)+"%)";
  b.setAttribute("aria-label",p.aspect+" emblem. Activate to hear its synthesized sound cue.");
  const glyph=document.createElement("span");glyph.className="rune-glyph";glyph.textContent=glyphs[p.aspect];
  const label=document.createElement("span");label.className="rune-label";label.textContent=p.aspect;b.append(glyph,label);
  b.addEventListener("click",()=>playCue(p.aspect));buttons.append(b);
 }
 readout.textContent="Seed "+layout.seed+" · "+layout.coordinateFrameId+" · "+layout.alignmentAspect+" anchor · "+layout.placements.map(p=>p.aspect).join(" / ");applyPerception();
}
left.addEventListener("change",updateAdmission);right.addEventListener("change",updateAdmission);
alignment.addEventListener("change",render);observer.addEventListener("change",applyPerception);seed.addEventListener("change",render);
document.getElementById("reshuffle").addEventListener("click",()=>{seed.value=String((BigInt(seed.value||"0")+1n)&((1n<<64n)-1n));render();});
begin.addEventListener("click",()=>{if(!left.checked||!right.checked)return;admitted=true;field.classList.add("casting");status.textContent="Dual-trigger gate admitted. Filaments are an illustration, not evaluator output.";applyPerception();});
document.getElementById("reset-lesson").addEventListener("click",()=>{left.checked=false;right.checked=false;admitted=false;field.classList.remove("casting");observer.value="caster";updateAdmission();render();status.textContent="Lesson reset. No spell has been evaluated or completed.";});
soundButton.addEventListener("click",()=>playCue(selected));
render();updateAdmission();
