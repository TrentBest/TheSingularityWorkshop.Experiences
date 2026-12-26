const RESEARCH_SOURCES = Object.freeze([
  Object.freeze({ sourceId:"scarm-layout-archive", title:"SCARM model train layouts and track plans", uri:"https://www.scarm.info/layouts/track_plans.php", kind:"public-plan-index", use:"Searchable design inspiration by scale, size, track type, traffic and scenery.", limitation:"Individual published plans remain their authors' work; this catalogue authors new designs and does not reproduce plan drawings." }),
  Object.freeze({ sourceId:"mrh-track-plan-database", title:"Model Railroad Hobbyist community track plan database", uri:"https://forum.mrhmag.com/post/track-plan-database-index-12199953", kind:"community-plan-index", use:"Community examples and sortable plan index; January 2026 MRH article describes approximately 450 plans.", limitation:"Use for research and idea classification, not copying protected diagrams or article text." }),
  Object.freeze({ sourceId:"nmra-layout-planning", title:"NMRA Beginner’s Guide — Part 2: Layout Planning", uri:"https://www.nmra.org/beginners-guide-part-2-layout-planning", kind:"standards-and-guidance", use:"Planning workflow, modular benchwork concepts, layout design elements, grades, clearance, switching and operations.", limitation:"Guidance is a starting point; each generated layout still needs dimensional and operating validation." }),
  Object.freeze({ sourceId:"ldsig-layout-design", title:"Layout Design Special Interest Group", uri:"https://ldsig.net/", kind:"design-community", use:"Layout design aids, terminology, clinics and design publications.", limitation:"Use as research discovery, not as permission to reproduce member-only publications." }),
  Object.freeze({ sourceId:"crcml-model-railroad-books", title:"C. Robert Craig Memorial Library model railroading book catalogue", uri:"https://www.crcml.org/books.php", kind:"library-catalogue", use:"Bibliographic discovery for track-plan and model-railroading books.", limitation:"Bibliographic discovery only; no book pages or copyrighted plan content are copied." }),
  Object.freeze({ sourceId:"model-railroad-planning-2026", title:"Model Railroad Planning 2026", uri:"https://shop.trains.com/products/model-railroad-planning-2026", kind:"magazine-issue", use:"Current issue description lists 11 planning features, more than 100 photographs, and complete track plans.", limitation:"Issue descriptions are discovery metadata; obtain authorized access for detailed articles and plans." }),
  Object.freeze({ sourceId:"model-railroader-archive-2010-2019", title:"Model Railroader 10-Year Archive 2010–2019", uri:"https://shop.trains.com/collections/dvds/products/model-railroader-10-year-archive-2010-2019-dvd-rom", kind:"magazine-archive", use:"Searchable issue archive covering track plans, operations, scenery and construction features.", limitation:"Archive access and copyright terms govern use; retain citations and author original geometry." }),
  Object.freeze({ sourceId:"denver-railroad-track-plan-bibliography", title:"Denver's Railroads — model railroad track-plan book bibliography", uri:"https://denversrailroads.com/Modelling-books.htm", kind:"book-bibliography", use:"Discovery of classic plan collections and prototype-inspired design books.", limitation:"Bibliographic summaries only; do not reproduce copyrighted book diagrams or text." })
]);

const LANDSCAPES = Object.freeze([
  Object.freeze({ id:"cascade-foothills", label:"Cascade Foothills", terrain:"glaciated foothills, conifer forest, ravines, rivers and timber grades", sceneryTags:["forest","river","bridge","cutting"] }),
  Object.freeze({ id:"high-plains", label:"High Plains", terrain:"open prairie, rolling grassland, grain fields, dry creek beds and distant mesas", sceneryTags:["prairie","grain","dry-creek","mesa"] }),
  Object.freeze({ id:"industrial-riverfront", label:"Industrial Riverfront", terrain:"working waterfront, rail-served factories, retaining walls, sidings and urban streets", sceneryTags:["industrial","waterfront","urban","warehouse"] })
]);

const OPERATIONS = Object.freeze([
  Object.freeze({ id:"farm-and-dairy", label:"Farm & Dairy Branch", topology:"branch-and-loop", modules:1, operation:"local-freight", industries:["livestock-loading-pen","dairy-platform","feed-store"], cargo:["livestock","milk-crates","feed"], story:"Collect livestock and dairy products from rural shippers; deliver them to the town market." }),
  Object.freeze({ id:"coal-and-mineral", label:"Coal & Mineral District", topology:"mountain-branch-switchback", modules:2, operation:"mine-to-interchange", industries:["coal-mine-tippler","ore-bin","coaling-stage"], cargo:["coal","ore"], story:"Spot empties at the mine, load bulk cars, and assemble heavy outbound cuts." }),
  Object.freeze({ id:"timber-and-sawmill", label:"Timber & Sawmill Line", topology:"logging-branch-and-mill", modules:2, operation:"resource-to-industry", industries:["logging-landing","sawmill","lumber-loading-rack"], cargo:["logs","lumber"], story:"Move logs from the forest landing to the mill, then ship finished lumber." }),
  Object.freeze({ id:"harbor-intermodal", label:"Harbor Intermodal Terminal", topology:"dockside-ladder-and-runaround", modules:4, operation:"port-transfer", industries:["container-crane","container-yard","ship-berth","customs-warehouse"], cargo:["containers","automobiles"], story:"Transfer containers between ship, yard, and rail; build outbound intermodal trains." }),
  Object.freeze({ id:"classification-yard", label:"Regional Classification Yard", topology:"arrival-ladder-classification-departure", modules:4, operation:"car-classification", industries:["arrival-yard","classification-bowl","repair-track","departure-yard"], cargo:["mixed-freight","coal","lumber","containers"], story:"Receive trains, classify cars by destination, service them, and dispatch outbound blocks." }),
  Object.freeze({ id:"city-switching", label:"Urban Switching District", topology:"point-to-point-industrial-spurs", modules:1, operation:"switching-puzzle", industries:["team-track","brewery-dock","warehouse-dock","scrap-dealer"], cargo:["box-goods","scrap","pallets"], story:"Work a compact switching puzzle with limited runaround space and ordered customer spots." }),
  Object.freeze({ id:"passenger-junction", label:"Passenger Junction & Interchange", topology:"junction-loop-with-staging", modules:2, operation:"passenger-and-transfer", industries:["union-station","interchange-yard","engine-terminal"], cargo:["mail","express-parcels"], story:"Coordinate passenger meets, mail transfers, and connecting freight movements." }),
  Object.freeze({ id:"grain-elevator", label:"Grain Elevator District", topology:"branch-loop-with-elevator-sidings", modules:2, operation:"seasonal-bulk-export", industries:["country-elevator","grain-dump","fertilizer-dealer"], cargo:["grain","fertilizer"], story:"Collect grain from country elevators, stage covered hoppers, and dispatch export blocks." })
]);

const MODULE = Object.freeze({ widthMetres:2.4384, depthMetres:1.2192, deckHeightMetres:0.762, nominalPlywood:"4x8-ft module deck", framing:"inspectable 2x4 perimeter and cross-joist benchwork" });

function freeze(value) {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
}

function topologyPaths(topology,width,depth) {
  const paths=[];
  const point=(x,z)=>({x:x*width,y:0,z:z*depth});
  const add=(trackId,role,coordinates,{closed=false}={})=>paths.push({trackId,role,closed,points:coordinates.map(([x,z])=>point(x,z))});
  const line=(trackId,role,coordinates)=>add(trackId,role,coordinates);
  const ellipse=(trackId,role,cx,cz,rx,rz)=>add(trackId,role,Array.from({length:64},(_,i)=>{const a=i/64*Math.PI*2;return[cx+rx*Math.cos(a),cz+rz*Math.sin(a)];}),{closed:true});
  if(topology==="branch-and-loop"){
    ellipse("main-loop","mainline",0.5,0.5,0.41,0.35);
    line("farm-branch","industry-branch",[[0.5,0.15],[0.5,0.3],[0.66,0.3],[0.78,0.22]]);
    line("dairy-siding","industry-siding",[[0.5,0.5],[0.31,0.5],[0.2,0.42]]);
  }else if(topology==="mountain-branch-switchback"){
    line("valley-main","mainline",[[0.08,0.78],[0.32,0.78],[0.55,0.72],[0.92,0.72]]);
    line("mine-switchback-a","switchback-lead",[[0.2,0.78],[0.2,0.56],[0.72,0.56]]);
    line("mine-switchback-b","switchback-lead",[[0.72,0.56],[0.72,0.36],[0.3,0.36]]);
    line("ore-tip","industry-siding",[[0.3,0.36],[0.16,0.22]]);
  }else if(topology==="logging-branch-and-mill"){
    ellipse("mill-loop","mainline",0.5,0.56,0.41,0.3);
    line("logging-branch","branchline",[[0.12,0.56],[0.12,0.3],[0.35,0.22],[0.72,0.22]]);
    line("lumber-loading-track","industry-siding",[[0.5,0.56],[0.5,0.78],[0.82,0.78]]);
  }else if(topology==="dockside-ladder-and-runaround"){
    for(let i=0;i<5;i++)line("dock-track-"+(i+1),"port-track",[[0.1,0.18+i*0.15],[0.9,0.18+i*0.15]]);
    line("west-ladder","turnout-ladder",[[0.1,0.18],[0.2,0.33],[0.1,0.48],[0.2,0.63],[0.1,0.78]]);
    line("east-runaround","runaround",[[0.78,0.18],[0.88,0.33],[0.78,0.48],[0.88,0.63],[0.78,0.78]]);
  }else if(topology==="arrival-ladder-classification-departure"){
    line("arrival-track","arrival-track",[[0.08,0.16],[0.92,0.16]]);
    for(let i=0;i<4;i++)line("classification-"+(i+1),"classification-track",[[0.2,0.3+i*0.13],[0.88,0.3+i*0.13]]);
    line("departure-track","departure-track",[[0.08,0.84],[0.92,0.84]]);
    line("yard-ladder","turnout-ladder",[[0.08,0.16],[0.18,0.3],[0.08,0.43],[0.18,0.56],[0.08,0.69],[0.18,0.84]]);
    line("switching-lead","switching-lead",[[0.18,0.84],[0.35,0.92],[0.72,0.92]]);
  }else if(topology==="point-to-point-industrial-spurs"){
    line("district-main","mainline",[[0.08,0.5],[0.92,0.5]]);
    for(let i=0;i<4;i++){const x=0.22+i*0.19,z=i%2===0?0.2:0.8;line("customer-spur-"+(i+1),"industry-siding",[[x,0.5],[x,z],[Math.min(0.92,x+0.13),z]]);}
    line("runaround","runaround",[[0.42,0.5],[0.48,0.34],[0.74,0.34],[0.8,0.5]]);
  }else if(topology==="junction-loop-with-staging"){
    ellipse("junction-loop","mainline",0.5,0.54,0.39,0.32);
    line("branchline","branchline",[[0.5,0.22],[0.5,0.1],[0.84,0.1]]);
    line("staging-track","staging-track",[[0.12,0.82],[0.88,0.82]]);
    line("interchange-siding","interchange-track",[[0.5,0.54],[0.72,0.68],[0.88,0.68]]);
  }else if(topology==="branch-loop-with-elevator-sidings"){
    ellipse("grain-loop","mainline",0.5,0.5,0.4,0.34);
    line("elevator-track-a","industry-siding",[[0.24,0.5],[0.24,0.22],[0.82,0.22]]);
    line("elevator-track-b","industry-siding",[[0.4,0.5],[0.4,0.34],[0.82,0.34]]);
    line("grain-dump-track","industry-siding",[[0.6,0.5],[0.6,0.72],[0.86,0.72]]);
  }else throw new RangeError("Unsupported railway topology: "+topology);
  return paths;
}

function landscapeVariantPoint(point, landscapeId, width, depth) {
  // Keep each landscape's industry sites attached to its own original track geometry.
  if (landscapeId === "high-plains") return { ...point, x: width - point.x };
  if (landscapeId === "industrial-riverfront") return { ...point, z: depth - point.z };
  return { ...point };
}

function landscapeVariantTransform(landscapeId) {
  if (landscapeId === "high-plains") return "mirror-x";
  if (landscapeId === "industrial-riverfront") return "mirror-z";
  return "identity";
}

function modulesFor(layoutId, count) {
  const columns = count === 1 ? 1 : count === 2 ? 2 : 2;
  const rows = Math.ceil(count / columns);
  return Array.from({length:count},(_,index)=>({
    moduleId:layoutId+".module-"+String(index+1).padStart(2,"0"),
    column:index%columns,
    row:Math.floor(index/columns),
    originMetres:{x:(index%columns)*MODULE.widthMetres,y:0,z:Math.floor(index/columns)*MODULE.depthMetres},
    widthMetres:MODULE.widthMetres,
    depthMetres:MODULE.depthMetres,
    deckHeightMetres:MODULE.deckHeightMetres,
    joinEdges:["north","south","east","west"].filter(edge=>
      edge==="east" ? index%columns<columns-1 && index+1<count :
      edge==="west" ? index%columns>0 :
      edge==="south" ? Math.floor(index/columns)<rows-1 && index+columns<count :
      Math.floor(index/columns)>0)
  }));
}

/**
 * Builds an original, deterministic plan-concept stress batch. Public archives
 * inform the taxonomy only; geometry is authored independently by this project.
 * These are named design studies, not copied or manufacturer-certified track plans.
 */
export function createModelRailwayLayoutCatalog() {
  const plans=[];
  for(const operation of OPERATIONS) for(const landscape of LANDSCAPES) {
    const layoutId="workshop."+operation.id+"."+landscape.id;
    const count=operation.modules;
    const modules=modulesFor(layoutId,count);
    const columns=count===1?1:2;
    const rows=Math.ceil(count/columns);
    plans.push({
      layoutId,
      revision:1,
      displayName:operation.label+" — "+landscape.label,
      scaleId:"HO",
      recordStatus:"authored-design-study",
      provenance:{kind:"original-workshop-design",researchSourceIds:RESEARCH_SOURCES.map(source=>source.sourceId),statement:"Original operating concept and module specification; research sources are inspiration and taxonomy references, not copied track plans."},
      footprint:{moduleCount:count,columns,rows,widthMetres:columns*MODULE.widthMetres,depthMetres:rows*MODULE.depthMetres,deckHeightMetres:MODULE.deckHeightMetres,moduleStandard:MODULE},
      modules,
      trackTopology:{schema:"singularity.model-railway-track-topology.v1",geometryStatus:"schematic-centerlines-awaiting-track-asset-compilation",variantTransform:landscapeVariantTransform(landscape.id),tracks:topologyPaths(operation.topology,columns*MODULE.widthMetres,rows*MODULE.depthMetres).map(track=>({...track,points:track.points.map(point=>landscapeVariantPoint(point,landscape.id,columns*MODULE.widthMetres,rows*MODULE.depthMetres))}))},
      industrySites:operation.industries.map((industry,index)=>({industryId:layoutId+".industry-"+String(index+1).padStart(2,"0"),kind:industry,positionMetres:landscapeVariantPoint({x:(0.18+(index%3)*0.3)*columns*MODULE.widthMetres,y:0,z:(0.24+Math.floor(index/3)*0.24)*rows*MODULE.depthMetres},landscape.id,columns*MODULE.widthMetres,rows*MODULE.depthMetres)})),
      operatingConcept:{operationId:operation.id,label:operation.label,mode:operation.operation,topology:operation.topology,story:operation.story},
      scenery:{landscapeId:landscape.id,label:landscape.label,terrain:landscape.terrain,tags:landscape.sceneryTags},
      industries:[...operation.industries],
      cargo:[...operation.cargo],
      stressTags:[operation.operation,operation.topology,landscape.id,"multi-table-ready","freight-handling","physics-terrain"]
    });
  }
  return freeze({
    schema:"singularity.model-railway-layout-catalog.v1",
    revision:1,
    generatedDeterministically:true,
    planCount:plans.length,
    researchSources:RESEARCH_SOURCES,
    moduleStandard:MODULE,
    plans
  });
}

export function validateModelRailwayLayoutCatalog(catalog) {
  const errors=[];
  if(!catalog || catalog.schema!=="singularity.model-railway-layout-catalog.v1") return {valid:false,errors:["Unknown layout catalogue schema."]};
  if(!Array.isArray(catalog.plans) || catalog.plans.length<24) errors.push("Catalogue must contain at least 24 layout design studies.");
  const ids=new Set();
  for(const plan of catalog.plans??[]) {
    if(!plan.layoutId || ids.has(plan.layoutId)) errors.push("Layout identities must be non-empty and unique: "+plan.layoutId);
    ids.add(plan.layoutId);
    if(!plan.modules?.length || plan.footprint.moduleCount!==plan.modules.length) errors.push(plan.layoutId+": physical module count mismatch.");
    if(plan.modules?.some(module=>module.widthMetres!==MODULE.widthMetres || module.depthMetres!==MODULE.depthMetres || !Number.isFinite(module.originMetres.x) || !Number.isFinite(module.originMetres.z))) errors.push(plan.layoutId+": invalid plywood module geometry.");
    if(!plan.industries?.length || !plan.cargo?.length || !plan.operatingConcept?.topology) errors.push(plan.layoutId+": freight operations identity is incomplete.");
    if(plan.trackTopology?.schema!=="singularity.model-railway-track-topology.v1" || !plan.trackTopology.tracks?.length) errors.push(plan.layoutId+": track topology geometry is missing.");
    for(const track of plan.trackTopology?.tracks??[]) {
      if(!track.trackId || !Array.isArray(track.points) || track.points.length<2 || track.points.some(point=>![point.x,point.y,point.z].every(Number.isFinite) || point.x<0 || point.z<0 || point.x>plan.footprint.widthMetres || point.z>plan.footprint.depthMetres)) errors.push(plan.layoutId+": invalid or out-of-bounds track geometry.");
    }
    if(plan.industrySites?.length!==plan.industries?.length) errors.push(plan.layoutId+": industry sites do not match the industry list.");
    if(!plan.scenery?.terrain || !plan.scenery?.tags?.length) errors.push(plan.layoutId+": scenery identity is incomplete.");
    if(!plan.provenance?.researchSourceIds?.length || plan.provenance.kind!=="original-workshop-design") errors.push(plan.layoutId+": provenance is incomplete.");
  }
  if(catalog.planCount!==catalog.plans?.length) errors.push("Declared plan count does not match the generated batch.");
  return {valid:errors.length===0,errors};
}
