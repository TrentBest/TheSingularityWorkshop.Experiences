# Model Railway Table — Experience Contract

**Status:** authored vertical-slice contract; no playable railway scene or runtime integration is claimed yet.  
**Owner:** Experiences owns the table world, player journey, layout authoring, jobs, catalogue, progression, and presentation.  
**First proving ground:** one finite HO-scale table with a loop, siding, turnout, two blocks, one small freight yard, and one industry.

## The promise

This is a railway the player can inhabit and operate, not a static diorama. The player can build a layout, walk around it at model scale, climb into locomotive cabs, drive trains, switch freight cars, load and unload goods, dispatch movements, and gradually acquire a more ambitious railway.

## First-person and cab operation

The player walks around the table at model scale, inspects track and facilities, approaches a locomotive, and enters its cab through an explicit interaction. The cab is a real operating station, not a decorative camera.

- Throttle / power demand.
- Brake control as supported by the chosen locomotive model.
- Direction selection with safe stationary/reversal rules.
- Horn, bell, and lights where modeled.
- Speed, direction, traction/brake state, current block, next route restriction, and basic instrument feedback.
- External chase and trackside cameras remain complementary views.

The Experience validates player commands and sends them to locomotive FSM_API contracts. Physics owns supported motion and vehicle-track interaction. FSM_Execution orchestrates state machines. A camera or UI animation never decides train position.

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

For major layout projects, use Economy's reusable project-finance contracts for scope/charter, budget baseline, procurement packages, commitments, schedule/milestone references, variance, and closeout. The Experience owns railway project meaning and schedule policy; Economy owns reusable financial records and invariants.

## System ownership

| Concern | Authority |
|---|---|
| Table geometry, track placement, layout editing, jobs, catalogue, progression, presentation | Experiences |
| Terrain, elevation/grade evidence, vehicle-track interaction, forces, environmental effects | Physics |
| Reusable topology, consist, reservation, signal, cargo custody, dispatch recipe contracts | GameSystems |
| Domain state-machine contracts and FSM semantics | FSM_API |
| State-machine orchestration and execution | FSM_Execution |
| Currency, balances, rewards, offers, settlement, receipts, project finance | Economy |
| Narrative, onboarding, diegetic scene flow | StoryBuilder |
| Drawing, detail prioritization, visual effects | Renderer / Visualize |
| Host input, windowing, device adaptation, local compute | AnyApp / WebApp / MyVR / ServerApp / ConsoleApp as capabilities permit |

GameSystems is a recipe library, not a second FSM runtime or economy. Physics does not depend on presentation. Payment does not teleport inventory.

## First deterministic vertical slice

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

Topology identity/connectivity; conflicting block reservations; turnout reservation safety; derived signal aspects; cab command movement constraints; Physics-owned train motion evidence; coupling compatibility/proximity; cargo custody transitions; incomplete-job reward rejection; idempotent reward retries; purchase revalidation and separate delivery.

## Implementation sequence

1. Adopt the GameSystems rail-operations recipe and Physics terrain/grade evidence references.
2. Define one deterministic table and stable segment, turnout, block, facility, train, car, cargo, and job identities.
3. Define locomotive, turnout, block, signal, consist, yard-job, freight-custody, and dispatch FSM_API contracts; orchestrate with FSM_Execution.
4. Integrate Physics grade profiles and supported vehicle/track interaction. If not implemented, label motion a bounded kinematic prototype, not validated rail physics.
5. Build first-person table navigation, cab controls/instruments, and trackside views from the same accepted state.
6. Implement coupling, loading/unloading, delivery, and evidence.
7. Integrate one Economy reward and one content purchase through shared settlement.
8. Verify each host independently; an authored manifest is not proof that all five hosts work.

## Explicit non-goals

No unbounded open world, thousands of trains, complete prototype operating rulebook, real-money purchase, railway wallet, hand-authored signal authority, camera-driven train movement, fake cargo delivery, duplicate rewards, or unsupported claims of deployed Pages, published MicroBundles, or runtime-loadable host composition.

## Current truth

This is an authored contract. The first table, train cab, yard operations, and economy loop are not yet implemented. The repository's existing Pages experience is not yet a railway manifestation. Ship a public preview only when it has a real runnable slice, not a static placeholder masquerading as a game.
