# Model Railway — Visual-first Experience Contract

**Status:** first playable HO oval is deployed on GitHub Pages with live controls driven by the Physics-owned HO electric stepper compiled to .NET 10 WebAssembly. The browser player submits throttle/brake/direction commands and maps Physics-integrated route distance through Visualize.  
**Owner:** Experiences owns the railway world, automatic showcase composition, rolling-stock/track semantics, player journey, jobs, catalogue, progression, and presentation.  
**First proving ground:** a 2.4 m × 1.2 m HO starter table with a closed oval, parametric track, diesel + boxcar + caboose, and a Workshop Visualize/WebGPU browser player. Track-plan selection, richer terrain, and first-person/cab exploration are being expanded in sibling issues.

## The promise

This is a railway the player can inhabit and operate, not a static diorama. The deployed player lets a visitor start, stop, throttle and reverse the three-vehicle consist on the oval. Its browser controls call the Physics-owned `HoElectricTrainStepper` through .NET WebAssembly; the Visualize runtime only presents the resulting integrated route distance. The current solver is longitudinal and reduced-order, with explicitly illustrative parameters. It does not yet model articulated bogies, per-car coupler dynamics, derailment, collision response, or deformation. The next increments add selectable layouts, trackside/cab exploration, richer terrain, and deeper vehicle/track physics.

The visitor journey begins in a walkable model-railway hobby shop attached to rentable hobby bays. The store is a physical gateway into the railway: browse the shelves, inspect historic and contemporary stock, pick up components, carry them in a basket, rent a workspace, pass the access scanner, and bring the parts into the bay to build. The generic shop/rental venue pattern should be reusable by other hobby Experiences; railway-specific catalogue, parts compatibility, layout and operations remain here.

## Hobby shop, physical inventory, and rented bay

The shop is a diegetic, walkable environment with physical shelves and racks for locomotives, engines, tenders, passenger and freight cars, couplers, track sections, turnouts, crossings, signals, wiring, controllers, buildings, stations, sheds, bridges, trestles, tunnels, scenery, tools, fuel and maintenance supplies.

- A selected product is physically held in one avatar hand; the other hand carries a basket.
- Physics owns gravity, contact, collision and basket containment. If an item misses the basket, it falls, can collide with the floor, and can be recovered. Do not teleport an item into a basket or inventory to fake the interaction.
- Product identity, scale/gauge compatibility, part number, price/offer, stock, purchase settlement, receipt and physical custody are distinct facts.
- Economy owns price, stock, offer, fictional currency, purchase/rent settlement, receipts and inventory custody. No railway wallet, shadow ledger, real-money purchase, cash-out or redeemable value.
- A hobby bay is rented workspace. Economy owns rental terms, account effects and the access entitlement. Experiences presents the bay and enforces the declared access decision; it does not create a local rent ledger.
- A diegetic scanner at the shop/bay threshold checks the declared item custody evidence and workspace entitlement. It is a simulation gate, not a claim of real-world security, theft prevention or identity verification.
- The visitor carries the starter components into the bay and places them physically on the work surface. Purchase, delivery, placement, assembly and commissioning are separate state transitions.
- The generic venue/shop/bay contract must not assume all future shops sell trains. Future hobby Experiences may sell boats, aircraft, tools or model-engineering parts while reusing the Economy and host boundaries.

## Historical rolling-stock and parts catalogue

The first data contract is now in [`catalog/model-railway-catalog.schema.json`](../catalog/model-railway-catalog.schema.json), with a deliberately incomplete, non-purchasable starter fixture in [`catalog/model-railway-catalog.example.json`](../catalog/model-railway-catalog.example.json). These records are research seeds, not validated historical facts or real stocked products. The scale/simulation boundary is documented in [`catalog/scale-and-simulation.md`](../catalog/scale-and-simulation.md): scale describes representation, while model-specific electrical/mechanical parameters determine how an HO, N, Z, or future 1:1 vehicle operates.


The catalogue may grow into a broad historical lineage of locomotives, engines, tenders, passenger stock, freight stock, track systems and accessories. It is a curated research collection, not a declaration that every historical record is complete or authoritative.

Every catalogue record should preserve, where available:
- Stable Workshop item identity and record revision.
- Prototype name/class/designation, builder/manufacturer, country/railway, date or service period, gauge/scale, and known variants.
- Manufacturer and hobby-part number for actual purchasable hobby components, where known.
- Source title/URL or archival reference, source date, retrieval date, and the exact claim(s) supported.
- Competing values, disputed attribution, missing fields, estimate status and uncertainty notes.
- Separation between prototype historical claims, scale-model manufacturer specifications, and the parameters actually used by our simulation.

Do not fabricate expert provenance, silently resolve disagreements, or turn a guessed value into a fact. Mark entries as sourced, conflicting, estimated, incomplete or unverified. Preserve the source record so future researchers can improve it. A prototype's published horsepower or top speed is historical metadata; it is not a magic speed multiplier in our simulation.

## First-person and cab operation

The player walks around the table at model scale, inspects track and facilities, approaches a locomotive, and enters its cab through an explicit interaction. The cab is a real operating station, not a decorative camera.

- Throttle / power demand.
- Brake control as supported by the chosen locomotive model.
- Direction selection with safe stationary/reversal rules.
- Horn, bell, and lights where modeled.
- Speed, direction, traction/brake state, current block, next route restriction, fuel/energy state, and basic instrument feedback.
- External chase and trackside cameras remain complementary views.

The Experience validates player commands and sends them to locomotive FSM_API contracts. Physics owns supported motion, propulsion and vehicle-track interaction. FSM_Execution orchestrates state machines. A camera or UI animation never decides train position.

Desktop keyboard/mouse, mobile adaptations, and MyVR input mappings are declared host capabilities, not railway physics.

## Freight yard as the gameplay heart

1. Receive a freight order with origin, destination, cargo, quantity, and completion conditions.
2. Inspect the yard and identify required cars.
3. Switch the locomotive and cars through the siding and turnout.
4. Couple/uncouple through explicit compatibility and proximity checks.
5. Assemble the required consist.
6. Move cars to the loading facility.
7. Load/unload with cargo custody, quantity, and facility-capacity evidence.
8. Reserve a route and deliver the consist.
9. Complete the job only after accepted delivery evidence exists.

The first slice needs one cargo type and one loading/unloading facility. Later expansions add commodities, industries, schedules, passenger service, maintenance, and supply chains.

## Track circuits, wiring, and scheduling

The player should eventually wire the railway rather than receive a magically powered layout. Track sections, feeders, bus wires, connectors, switches, power districts, controllers, detection sections, signals and turnout actuators should be physical catalogue/build items with compatibility and connection rules.

- The Experience owns the authored electrical installation task and its diegetic tools/instructions.
- Physics/electrical capabilities own validated voltage/current/power/thermal behavior where modeled; a visual wire is not proof of a functioning circuit.
- GameSystems may own reusable deterministic circuit/power-district and dispatch recipes only after the contract is defined and does not duplicate Physics or FSM runtime semantics.
- FSM_API owns state-machine semantics; FSM_Execution coordinates turnout, block, train and job lifecycles.
- A railway scheduler coordinates circuits, crossovers, turnout alignment, block reservations, occupancy evidence, signal aspects, train priority and timetable windows. It must not issue conflicting clearances or infer physical occupancy from a schedule.
- Scheduling, interlocking and physical motion remain distinct: a scheduled movement is not proof of a clear route, and a signal aspect is not proof that the train can physically stop within the available distance unless braking/distance evidence is modeled.

Start with a simple manually wired loop and one power district; expand to isolated districts, crossovers, occupancy detection, signals and multiple scheduled trains only as the underlying evidence contracts mature.

## Build and collection progression

Start with an affordable starter railway that is fun immediately. The catalogue can grow to include track, turnouts, crossings, buffers, signals, locomotives, tenders, freight/passenger cars, couplers, stations, sheds, yards, industries, bridges, tunnels, terrain, scenery, water features, tools, and upgrades.

A museum-quality layout is an aspirational project: plan it, earn resources, procure components, receive the simulated inventory, and assemble it. Catalogue states distinguish owned, available, affordable, ordered, in-transit, delivered, installed, and commissioned. A purchase never silently places an item on the table.

## Shared virtual economy

Use the Workshop Economy domain. No railway wallet, shadow ledger, real-money dependency, cash-out, or redeemable currency.

- Currency is fictional and non-redeemable.
- Early freight/switching jobs provide accessible earning opportunities.
- The Experience defines work, eligibility, success criteria, and completion evidence.
- Economy owns issuance/rewards, balances, transfers, offers, settlement, receipts, and idempotent operation handling.
- Physical inventory and cargo custody remain distinct from payment.
- Reward requests arise only from accepted job-completion evidence and settle once through Economy.
- Content acquisition uses canonical offers and settlement; availability and balance are revalidated at settlement.
- Cross-Experience work opportunities are discoverable, not a forced grind or paywall.
- Workspace rent is a recurring or term-bound Economy-owned service/entitlement; access must be checked against current entitlement state.

For major layout projects, use Economy's reusable project-finance contracts for scope/charter, budget baseline, procurement packages, commitments, schedule/milestone references, variance, and closeout. The Experience owns railway project meaning and schedule policy; Economy owns reusable financial records and invariants.

## System ownership

| Concern | Authority |
|---|---|
| Table geometry, track placement, layout editing, jobs, railway catalogue, progression, presentation | Experiences |
| Shop/rental settlement, stock, offers, balances, receipts, access entitlements | Economy |
| Terrain, elevation/grade evidence, vehicle-track interaction, propulsion, forces, environmental effects | Physics |
| Reusable topology, consist, reservation, signal, cargo custody, dispatch recipe contracts | GameSystems |
| Domain state-machine contracts and FSM semantics | FSM_API |
| State-machine orchestration and execution | FSM_Execution |
| Narrative, onboarding, diegetic scene flow | StoryBuilder |
| Drawing, detail prioritization, visual effects | Renderer / Visualize |
| Host input, windowing, device adaptation, local compute | AnyApp / WebApp / MyVR / ServerApp / ConsoleApp as capabilities permit |

GameSystems is a recipe library, not a second FSM runtime or economy. Physics does not depend on presentation. Payment does not teleport inventory.

## First deterministic vertical slice

The first implementation sequence is visual-first. Build and display a real railway scene before investing in player-facing construction workflows.

- An automatically composed HO showcase railway with visible rails, sleepers, ballast, one detailed locomotive and multiple cars.
- Close-up rolling-stock parts include body, cab, glazing, doors, bogies, wheelsets, couplers, underframe, lighting and material/marking details.
- Near/mid/far tiers preserve stable semantic identities while reducing geometry/material/update work at distance.
- An observer-driven Renderer selection and Visualize resource/submit path preserves exact source and observer provenance.
- A declared scale ambition is tracked through footprint, track length, rolling-stock count and scene complexity; do not claim two-times-world-record scale until a defensible HO benchmark and comparison metric are documented.

The earlier hobby-shop and first-table activities remain later Experience features, not gates for the first visual proof.

- A small walkable hobby shop with a modest, source-labelled starter catalogue.
- One rentable hobby bay with a declared access entitlement and scanner decision.
- A physical basket interaction: pick up a small object, place it successfully, miss it and recover it.
- One bounded loop, one turnout, one siding, two identified blocks.
- One small freight yard and one industry/loading point.
- One locomotive, two freight cars, one cargo lot, one delivery contract.
- Walk the table; enter the cab; start, accelerate, brake, stop, reverse under validated rules.
- Move through the turnout into the siding; couple/uncouple a compatible car.
- Load/unload cargo with custody evidence; reserve and traverse the route.
- Deliver the cargo and complete the freight job.
- Receive one Economy reward request; settle it exactly once.
- Use earned balance to acquire one additional catalogue item; order, settlement, delivery, and installation are separate states.

## Deterministic test evidence

Catalogue identity/provenance and compatibility; topology identity/connectivity; conflicting block reservations; turnout reservation safety; derived signal aspects; cab command movement constraints; Physics-owned train motion and fuel/energy evidence; coupling compatibility/proximity; cargo custody transitions; incomplete-job reward rejection; idempotent reward retries; purchase revalidation and separate delivery; basket collision/custody; rental entitlement and scanner decisions; circuit connectivity and power-district isolation as those capabilities are implemented.

## Implementation sequence

1. Build the shop-to-rented-bay visitor journey and physical object/basket interaction using Workshop-native technology.
2. Define the starter catalogue with stable part identities, scale/gauge compatibility and explicit historical provenance/uncertainty.
3. Carry a starter kit into one bounded HO table: loop, siding, turnout, two blocks, yard and industry.
4. Adopt the GameSystems rail-operations recipe and Physics terrain/grade evidence references.
5. Define stable segment, turnout, block, facility, train, car, cargo and job identities.
6. Define locomotive, turnout, block, signal, consist, yard-job, freight-custody and dispatch FSM_API contracts; orchestrate with FSM_Execution.
7. Integrate Physics grade profiles and supported vehicle/track interaction. If not implemented, label motion a bounded kinematic prototype, not validated rail physics.
8. Build first-person table navigation, cab controls/instruments, and trackside views from the same accepted state.
9. Implement coupling, loading/unloading, delivery, and evidence.
10. Integrate one Economy reward, one rent entitlement, and one content purchase through shared settlement.
11. Add the physical wiring/circuit build task and scheduler only against validated electrical/dispatch evidence.
12. Verify each host independently; an authored manifest is not proof that all five hosts work.

## Explicit non-goals

No unbounded open world, thousands of trains, complete prototype operating rulebook, real-money purchase, railway wallet, hand-authored signal authority, camera-driven train movement, fake cargo delivery, duplicate rewards, or unsupported claims of deployed Pages, published MicroBundles, or runtime-loadable host composition.

## Current truth

The first runnable HO oval is already a public railway manifestation: a 2.4 m × 1.2 m starter table, closed route, diesel + boxcar + caboose, and live browser start/stop/throttle/reverse controls. Its browser motion is still deterministic host-side kinematics. The separately tested C# Physics integration produces Physics-owned observations, but no browser or native host currently invokes that adapter as the player’s motion authority. The current Pages workflow is verifying the latest development head; do not treat a pending run as a deployed update. The hobby shop, rental gate, basket handling, train cab, yard operations, wiring and Economy loop remain future slices. Keep public claims tied to the exact runnable artifact.

## Delivery issues

- Umbrella Experience: [#89](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/89).
- First playable railway scene: [#90](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/90).
- Physical hobby shop, rental bay, basket handling and historical catalogue: [#91](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/91).
- Physics-owned locomotive propulsion: [Physics #85](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/85).
