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

FSM_REST acquired a bounded USGS 3DEP elevation raster:

https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/actions/runs/52223784244

The source raster is 512 × 550 Float32 in EPSG:26910 with approximately 10.4248 m square output pixels. The Physics repository now contains a 64 × 64 coarse sample at `samples/DonnerSummitTerrain/donner-summit-heightfield.v1.json`. It is constructed through the existing Physics `TerrainHeightField2D` contract and has passing sample/bounds/normal tests.

The vertical datum is intentionally marked unverified because the dynamic export TIFF does not embed its source vertical CRS or source-tile lineage. The sample is a coarse preview, not final terrain resolution. The Physics tests now decompress this source-derived fixture, verify its hash, construct the existing `TerrainHeightField2D`, and exercise sampling/bounds/normals.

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
