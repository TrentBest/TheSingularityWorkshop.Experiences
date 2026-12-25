const RESEARCH_SOURCES = Object.freeze([
  Object.freeze({ sourceId:"scarm-layout-archive", title:"SCARM model train layouts and track plans", uri:"https://www.scarm.info/layouts/track_plans.php", kind:"public-plan-index", use:"Searchable design inspiration by scale, size, track type, traffic and scenery.", limitation:"Individual published plans remain their authors' work; this catalogue authors new designs and does not reproduce plan drawings." }),
  Object.freeze({ sourceId:"mrh-track-plan-database", title:"Model Railroad Hobbyist community track plan database", uri:"https://forum.mrhmag.com/post/track-plan-database-index-12199953", kind:"community-plan-index", use:"Community examples and sortable plan index; January 2026 MRH article describes approximately 450 plans.", limitation:"Use for research and idea classification, not copying protected diagrams or article text." }),
  Object.freeze({ sourceId:"nmra-layout-planning", title:"NMRA Beginner’s Guide — Part 2: Layout Planning", uri:"https://www.nmra.org/beginners-guide-part-2-layout-planning", kind:"standards-and-guidance", use:"Planning workflow, modular benchwork concepts, layout design elements, grades, clearance, switching and operations.", limitation:"Guidance is a starting point; each generated layout still needs dimensional and operating validation." }),
  Object.freeze({ sourceId:"ldsig-layout-design", title:"Layout Design Special Interest Group", uri:"https://ldsig.net/", kind:"design-community", use:"Layout design aids, terminology, clinics and design publications.", limitation:"Use as research discovery, not as permission to reproduce member-only publications." }),
  Object.freeze({ sourceId:"crcml-model-railroad-books", title:"C. Robert Craig Memorial Library model railroading book catalogue", uri:"https://www.crcml.org/books.php", kind:"library-catalogue", use:"Bibliographic discovery for track-plan and model-railroading books.", limitation:"Bibliographic discovery only; no book pages or copyrighted plan content are copied." })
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
    if(!plan.scenery?.terrain || !plan.scenery?.tags?.length) errors.push(plan.layoutId+": scenery identity is incomplete.");
    if(!plan.provenance?.researchSourceIds?.length || plan.provenance.kind!=="original-workshop-design") errors.push(plan.layoutId+": provenance is incomplete.");
  }
  if(catalog.planCount!==catalog.plans?.length) errors.push("Declared plan count does not match the generated batch.");
  return {valid:errors.length===0,errors};
}
