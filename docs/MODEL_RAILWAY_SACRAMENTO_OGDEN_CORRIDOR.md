# Sacramento–Ogden geographic corridor

## Full source-backed Sacramento–Ogden freight candidate

The FRA North American Rail Network pipeline now compiles the full Sacramento → Donner Summit → Truckee → Reno → Winnemucca → Elko → Wells → Ogden UP mainline approach. Successful seven-AOI workflow run:

https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/actions/runs/52227052485

The candidate contains 341 connected nodes, 340 primary-owner UP edges, 14,551 source polyline vertices, 1,100.196 km of NARN network length and 1,098.986 km of geometry. Seven bounded AOIs returned 4,140 unique features without transfer-limit truncation. Sacramento snaps 0.447 km to its NARN node; the Ogden UP mainline endpoint snaps exactly to node 333226.

The route uses `RROWNER1=UP`. This is an infrastructure responsibility/ownership-field candidate, not proof of dispatch authority, a timetable, current scheduled service or operating authority. A separate optional 0.856 km terminal extension adds three UTF-owned FRONTRUNNER NORTH edges where UP appears in trackage-rights fields; it is explicitly not part of the freight mainline route.

The current committed plan is `experiences/ModelRailway/geography/sacramento-ogden-corridor.v1.json`. Its validator is `sacramento-ogden-corridor.mjs`; the tests verify source metadata, endpoint snaps, route measures and unique table-to-region assignments.

## Physical table assignments

| Existing table ID | Geographic region | Intended content |
|---|---|---|
| `freight-yard` | Sacramento / Roseville terminal approaches | Classification, yard switching, freight industries |
| `intermediate-scenic` | Donner Summit / Sierra Nevada | Mountain grades, curves, tunnels, bridges and terrain |
| `home-compact` | Lakeside subdivision / Ogden UP mainline terminal approach | Ogden terminal operations, eastern yard staging and route handoff |

These are geographic assignments only. They are not yet bound to route geometry or a Physics terrain surface in the playable table scenes.

## Full Sacramento–Ogden extension

The first wide Elko–Ogden NARN query exceeded the provider transfer limit. That workflow correctly rejected partial data. The replacement workflow splits the corridor into seven overlapping AOIs, deduplicates FRAARCIDs, rejects conflicting geometry/attributes, and compiles only a connected path:

https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/actions/workflows/sacramento-ogden-narn-corridor.yml

The compiler now recognizes UP as primary or secondary owner, or as a trackage-rights holder. Every selected edge retains the reason it qualified. If the candidate graph remains disconnected, the workflow retains AOI evidence and writes network ownership/connectivity diagnostics instead of inventing a bridge.

The target route landmarks are Sacramento, Donner Summit, Truckee, Reno, Winnemucca, Elko, Wells, Wendover, Salt Lake City and Ogden. The full path is compiled; its geometry is retained in the FSM_REST workflow artifact.

## Real Donner Summit terrain

FSM_REST now performs a bounded live USGS 3DEP ImageServer acquisition for the Donner route window and retains the original GeoTIFF, response evidence, and Physics-ready compressed heightfield in its `development` data tree.

Successful acquisition and conversion workflow:
https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/actions/runs/52237580978

Durable source files in FSM_REST:
- `data/terrain/donner-summit-3dep-dem.tif` — original 512 × 550 Float32 GeoTIFF export, 1,312,058 bytes;
- `data/terrain/donner-summit-terrain-evidence.json` — request URL, response metadata, retrieval time and raster SHA-256;
- `data/terrain/donner-summit-heightfield.v2.json` — zlib-compressed Float32 grid consumed by Physics.

The raster is EPSG:26910 with approximately 10.4248 m horizontal pixels. Its original SHA-256 is `c79611e80b293952a3667f0bab32fb19c82439cad029453462e940af533d07a6`. The 512 × 550 grid is south-to-north row ordered and uses cell-centre sample bounds matching the projected Donner route overlay.

Crucially, the GeoTIFF does not declare its vertical unit or vertical datum. The v2 Physics source contract therefore records horizontal unit `metre`, vertical unit `unknown`, vertical direction `unverified-up`, and an explicit `UNVERIFIED:` datum. No elevation is silently relabelled NAVD88 or treated as authoritative rail grade. Physics now supports independent horizontal and vertical units, and its route draper preserves both.

The browser calls the Physics `TerrainPolylineDraper` against this real Float32 source grid, samples the projected FRA route at no more than half a raster cell spacing (about 5.21 m), and draws the sampled elevation profile. The previous 64 × 64 Physics fixture remains a coarse test/preview sample; the Model Railway browser now uses the FSM_REST v2 source grid.

This is real terrain-derived visual evidence, but still not a 3D terrain mesh, surveyed railhead profile, or geographic FPS ride. The next step is to realize the same v2 heightfield through Renderer/Visualize and bind the projected track trace to that surface.

## First-person and scene ownership

The Model Railway page now offers Orbit, Trackside FPS and Locomotive Cab camera modes. The corridor panel loads the committed route plan and displays the geographic assignments. These controls are the first-person control proof over the existing table scene; they are not yet a geographic ride.

Next integration sequence:
1. Complete and review the full Sacramento–Ogden source route.
2. Transform the relevant WGS84 route segment into the Donner tile's EPSG:26910 frame through an explicit Physics-owned coordinate transform.
3. Have Physics own terrain sampling/datum semantics and Visualize manifest the real heightfield surface.
4. Bind the corresponding table installation to the route/terrain slice.
5. Ground the Trackside FPS camera against that surface and add collision/reachability.
6. Expand the same pipeline eastward across Nevada and Utah, then expose the full Sacramento–Ogden journey.

No Three.js or parallel rendering/GIS authority is introduced. Renderer and Visualize remain the scene manifestation stack; Physics owns terrain semantics; Experiences owns the player camera, controls, interaction and table experience.


## Three physical tables are now assigned to the corridor

The generated browser manifest now joins the three physical table installations to the geographic route windows in `sacramento-ogden-corridor.v1.json`:
- `freight-yard`: Sacramento / Roseville, route measure 0–35 km;
- `intermediate-scenic`: Donner Summit / Sierra Nevada, 140–190 km;
- `home-compact`: Lakeside subdivision / Ogden terminal approach, 1,050–1,098.986 km.

This is now a validated table-instance-to-route-window binding in each generated scene manifest, enforced by the Pages workflow. It is not yet a claim that the existing local table track has been transformed into the corresponding real-world rail geometry: `trackGeometryBindingStatus` remains `pending-source-centreline-to-local-layout-transform`. The table assignments are real and testable; the physical track geometry still needs to be compiled from the geographic route and checked for grade, curvature, clearance, and infrastructure.

The browser now invokes the Physics `TerrainPolylineDraper` against the Donner 3DEP heightfield and renders a visible sampled elevation profile. It displays the source vertical datum as unverified. This is the first terrain-derived visual evidence in the Model Railway page, not yet the 3D surface mesh. The next step is to turn the validated heightfield into a Renderer/Visualize terrain resource and place it under the geographic rail trace in the Trackside FPS world.

FSM_REST coordination:
- [Issue #24](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/issues/24) now tracks Sacramento–Ogden as a second geospatial proving corridor and the TNM product-discovery handoff.
- [Issue #13](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/issues/13) now has the concrete bounded GeoTIFF/LAZ streaming requirement. The current string-bodied REST response remains inappropriate for raster and point-cloud payloads.


## Source route windows now compile into the three physical tables

FSM_REST now commits the complete FRA route geometry to `data/rail/sacramento-ogden-up-freight-candidate.v1.json` (340 edges, 341 connected nodes, 14,551 source vertices, 1,098.986 km). The optional UP-rights terminal extension and projected Donner segment remain separate data files.

`sacramento-ogden-table-windows.mjs` extracts each physical table's route-measure interval from the full FRA geometry, interpolates the interval endpoints, projects the WGS84 window into a local equirectangular reference frame, and fits it into that table's physical footprint with an explicit geographic compression ratio. The generated scene manifest retains both source coordinates and local points, plus transform parameters and the non-survey-grade evidence class.

The Renderer scene now contains one colored geographic reference ribbon on each of the three tables:
- Sacramento/Roseville: amber;
- Donner Summit: cyan;
- Ogden/Lakeside: gold.

These are compressed route-reference overlays, not HO-scale rails, not replacements for the authored local track plan, and not survey-grade railhead geometry. Their purpose is to put the real route shape onto the actual physical table instances in the first-person warehouse experience while preserving the scale transform and evidence limitations. The route-window compiler has offline tests for interpolation, bounds, repeated vertices, connected graph checks and distinct table assignments. Both the catalogue integrity workflow and Pages workflow assert that all three table ribbons are rendered.

The next step is to use the Donner heightfield to create the terrain surface resource under the Donner route ribbon, then establish the rail-profile/grade/clearance contract before treating any geographic reference as playable track.


## Donner 3DEP relief is now a walk-up FPS scene object

The Model Railway scene exporter now decodes the committed FSM_REST Float32 heightfield, verifies both compressed and uncompressed SHA-256 digests, and creates a decimated Renderer mesh for a physical walk-up topographic relief display in the warehouse. The panel is placed in the front aisle aligned with the Donner table installation. It is not a fourth railway table.

The render mesh uses a 4× sample step from the 512×550 source grid (edge samples are retained), producing a 129×139 surface grid with 17,931 vertices and 35,328 triangles. The display footprint is 1.25×1.25 m. Horizontal coordinates are uniformly fitted to the panel; the original source elevation values are retained in provenance. Because vertical unit and datum are unknown, the renderer normalizes the source elevation range to a 0.18 m display relief. The manifest marks `physicalScaleValidated=false`; this display transform must never be used for Physics, collision, rail grades, clearance, or surveyed elevation.

The FPS warehouse now contains:
- three physical tables with compressed geographic route-reference ribbons;
- a full Sacramento–Ogden geographic overview;
- a Physics-sampled Donner elevation profile;
- a real-source Donner 3DEP topographic relief mesh on a walk-up display.

The next step is to bind the projected Donner FRA route trace to this terrain surface in the Renderer scene, then replace presentation-only relief scaling only after USGS vertical metadata is independently established. Railhead profile, grade, curve, clearance and track-to-terrain alignment remain unverified.


## FPS navigation now traverses the warehouse, not one table

The first-person camera now starts in the front aisle at the Donner relief display and uses the complete warehouse width/depth as its movement bounds. The three table footprints and terrain display panel are axis-aligned collision obstacles, with axis sliding so the player can walk around them. The camera stays grounded at human eye height. This replaces the earlier single-table movement clamp and makes the route ribbons, walk-up terrain relief and in-world installation consoles reachable from the same FPS scene.
