![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# The Singularity Workshop — Experiences

[![Experiences Observatory](https://img.shields.io/badge/Explore-Experiences%20Observatory-68e2f2?style=for-the-badge)](https://trentbest.github.io/TheSingularityWorkshop.Experiences/) [![Pages](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/workflows/pages.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/workflows/pages.yml)


[![Sith Policy](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Experiences/master/assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/workflows/sith-policy.yml)
> **A home for independently authored Workshop Experiences and publishable MicroBundle artifacts.**

An Experience defines what is being experienced; WebApp, AnyApp, and VR are different manifestations of that shared experience—not separate definitions of it.

```mermaid
flowchart TD
  E[Experience definition] --> M[Manifest + configuration]
  M --> C[FSM_COS composition]
  C --> W[WebApp]
  C --> A[AnyApp]
  C --> V[VR manifestation]
```

## 🟦 01 What

An Experience defines what is being experienced; WebApp, AnyApp, and VR are different manifestations of that shared experience—not separate definitions of it.

### Featured: Holiday Sudoku — Experiences Observatory

[Play Christmas Sudoku](docs/site/sudoku/index.html) · [Logic Puzzles domain contract](src/LogicPuzzles/README.md) · [FSM_API semantic-group adapter](src/LogicPuzzles.FsmApi/README.md)

Holiday Sudoku is the featured browser manifestation of the Logic Puzzles Experience. The Observatory's `docs/site/sudoku/index.html` is a lightweight handoff to the WebPage-hosted primary player at `/experiences/observatory/sudoku/play/`. That player adapts this repository's C# `SudokuGame` domain for board snapshots, legal-candidate lookup, entry/erase results, and conflict projection; its host service does not duplicate Sudoku rules. The companion [C# Domain Lab](https://github.com/TrentBest/WebPage/blob/development/TheSingularityWorkshop/Pages/SudokuDomainLab.razor), hosted by WebPage at `/experiences/observatory/sudoku/domain/`, is a separate view over `SudokuPuzzleDefinition` and `SudokuDeductionSession`, with explainable single-step deductions and immutable history. The primary player and Domain Lab consume the same host-independent LogicPuzzles project, but they are distinct host sessions/views. The C# project remains the source for validated puzzle definitions, Sudoku-preserving variants, uniqueness checks, player-entry rules, derived candidates, independent pencil marks, and explainable naked/hidden-single deductions with explicit apply/preview history.

The optional FSM_API adapter projects the nine-symbol semantic-group cycle into an integer-backed state machine. It does not own puzzle rules, browser timing, or rendering. The primary Observatory board's animated grouping cue remains browser-local; the companion C# Domain Lab currently exercises the deduction session, not the FSM_API adapter. Passing domain or adapter tests must not be presented as proof that the primary board invokes those implementations.

The boundary and remaining integration work are tracked in [the WebPage Christmas Sudoku showcase contract](https://github.com/TrentBest/WebPage/blob/development/docs/WEBPAGE_HOLIDAY_SUDOKU_SHOWCASE.md).

### Featured: Model Railway — warehouse and mounted operator console

[Open the Model Railway warehouse](docs/site/model-railway/index.html) · [Mounted console interaction boundary](docs/MODEL_RAILWAY_MOUNTED_CONSOLE.md)

Three physical HO table installations share one warehouse scene. The selected table's authored console controls can now be picked in the rendered scene and mapped by the browser host to its Physics-owned train controller. This is a first pointer-driven interaction slice—not yet avatar proximity, a walk-up VR interaction, or a .NET FSM_UserIO runtime dispatch. The host boundary and remaining work are explicit in the interaction contract. A static three-leg HO turnout demonstrator is now exported into the warehouse scene; its common approach, straight route, and diverging route are real rail/sleeper meshes, but it is deliberately not connected to train routing yet. See the [turnout geometry milestone and remaining operating work](docs/MODEL_RAILWAY_TURNOUT_GEOMETRY.md).

## Workshop visitor journey and structural drift

The canonical [Visitor Passport and Structural Drift contract](docs/VISITOR_PASSPORT_AND_STRUCTURAL_DRIFT.md) defines a visitor-controlled local journey signal that can let independently authored Experiences develop subtle, coherent traces of one another without creating a global tracking system or changing their baseline worlds. Its implementation is tracked in [issue #87](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/87).

## 🟣 02 Why

An Experience should survive changes in presentation. Keeping the Experience and its artifacts independent lets browser, desktop, and VR hosts share identity and semantics while each host remains responsible for its own interaction and rendering.

## 🔺 03 How

Keep Experience semantics and artifact identity here; let hosts own presentation, FSM_COS own composition, and the repository own durable artifact delivery.

## 🟢 04 See it in a minute

Start with the MVP vertical slice and publication path documented below; use the listed tests and artifact checks before treating an Experience as publishable.

### A living economy prototype

![A living casino floor with an inspectable virtual economy](docs/assets/casino-floor.svg)

[Open the interactive casino-floor demonstration](docs/demos/casino-floor.html)

This browser-side teaching model makes buy-in, wagers, returns, cash-out, the event journal, and reconciliation visible. It uses illustrative virtual data; it is not connected to the C# ledger and does not handle real-money redemption.

## 🟪 05 Documentation and theory


[Authored content discovery contract](docs/AUTHORED_CONTENT_DISCOVERY.md) · [Read Little Lenny and the Big Ocean Problem](experiences/Lenny/README.md) · [Chemistry Laboratory — department floor and experiment journey](experiences/ChemistryLaboratory/README.md) · [Fluid Dynamics Laboratory — water, waves, terrain, and coupled-world roadmap](experiences/FluidDynamicsLaboratory/README.md) · [Singularity Exploratorium — playful discovery and first exhibits](experiences/SingularityExploratorium/README.md) · [Exploratorium exhibit directory](experiences/EXPERIENCE_DIRECTORY.md) · [Singularity University learning philosophy](docs/SINGULARITY_UNIVERSITY_LEARNING_PHILOSOPHY.md) · [GitHub Learning Studio](experiences/GitHubLearningStudio/README.md) · [Issues journey theory](experiences/GitHubLearningStudio/IssuesJourney/README.md) · [Pull Request Collaboration Journey](experiences/GitHubLearningStudio/PullRequestJourney/README.md) · [SingularityBunnies Experience definition](experiences/SingularityBunnies/EXPERIENCE.md) · [ConstructorBots Experience definition](experiences/ConstructorBots/EXPERIENCE.md) · [Experiences theory learning path](docs/THEORY/README.md) · [Build to Illuminate](docs/BUILD_TO_ILLUMINATE.md) · [MVP vertical slice](#the-mvp-vertical-slice) · [Diegetic institutions and war games](experiences/DIEGETIC_INSTITUTIONS_DESIGN.md) · [History Museum preforge](experiences/HistoryMuseum/README.md) · [Siege Wing design](experiences/HistoryMuseum/SIEGE_WING_DESIGN.md) · [Castle Sieges booth design](experiences/HistoryMuseum/exhibits/CastleSieges/EXHIBIT_DESIGN.md) · [Castle Siege preforge home](experiences/CastleSiege/README.md) · [Galactic War — far-future science-fantasy Experience preforge](experiences/GalacticWar/README.md) · [Elemental Weaving Academy](experiences/ElementalWeavingAcademy/README.md) · [Spellcraft design](docs/ELEMENTAL_WEAVING_ACADEMY_DESIGN.md) · [Sound Experiences and MicroBundles](experiences/Sound/README.md) · [Castle Siege Experience](experiences/CastleSiege/design/EXPERIENCE.md) · [Tabletop siege vertical slice](experiences/CastleSiege/design/TABLETOP_VERTICAL_SLICE.md) · [Castle Siege manifest](experiences/CastleSiege/manifest/MANIFEST.md) · [Celestial Mechanics Laboratory](experiences/CelestialMechanics/README.md) · [Drone Construction](experiences/DroneConstruction/README.md) · [Marble Run](experiences/MarbleRun/README.md) · [Capsule Clinic](experiences/CapsuleClinic/README.md) · [Capsule Clinic contract](experiences/CapsuleClinic/design/EXPERIENCE.md) · [Semantic interaction requirements contract](docs/contracts/SEMANTIC_INTERACTION_REQUIREMENTS.md) · [Generic Experience manifest contract](docs/contracts/experience-manifest.schema.json) · [Minesweeper domain pilot](experiences/Minesweeper/README.md) · [Domino Studio](experiences/DominoStudio/README.md) · [Experience composition model](docs/EXPERIENCE_COMPOSITION_MODEL.md) · [FPS Holodeck Experience destination contract](docs/HOLODECK_EXPERIENCE_CONTRACT.md) · [Experiences Observatory Pages experience](docs/PAGES_EXPERIENCE.md) · [Physics/MicroBundle boundary](docs/MARBLE_RUN_AND_DOMINO_MICROBUNDLE_BOUNDARY.md) · [Publication](#publication) · [Artifact identity](#artifact-identity) · [Architectural rules](#architectural-rules) · [Engineering quality standard](docs/ENGINEERING_QUALITY_STANDARD.md)

---

## Detailed guide

This repository contains preforge Experience definitions, independent publishable Experiences, and MicroBundle artifacts for The Singularity Workshop. Each substantial Experience starts with its own authored home under `experiences/`; buildable projects under `src/` are implementation artifacts, not the Experience's source of truth.

It is deliberately separate from WebApp/WebPage, AnyApp, FSM_COS, MicroBundleRepository, GUI, and FSM_API.

## StoryBuilder authors; Experiences define; AnyApp hosts

[StoryBuilder](https://github.com/TrentBest/StoryBuilder) is the authoring workbench for constructing an Experience's story: characters, world claims, scenes, timeline branches, event placement, observer knowledge, and manuscript portrayals. It coordinates those authoring records and compiles a validated composition package; it does not replace the Experience domain or the host runtime.

The ownership path is:

```mermaid
flowchart TD
  SB[StoryBuilder authoring and plot composition] --> PK[Validated composition package]
  PK --> EX[Experience identity and MicroBundle artifacts]
  EX --> MF[Manifest and resolved configuration]
  MF --> COS[FSM_COS composition at host boundary]
  COS --> AA[AnyApp native manifestation]
  COS --> WA[WebApp / WebPage manifestation]
```

An Experience remains host-independent, while each domain capability belongs in its proper repository. StoryBuilder owns story semantics and Story Forge (including temporal queries, chronology, provenance, and publication coverage); this repository owns reusable Experience definitions, MicroBundle lifecycle/CRUD, manifests, and publishable artifacts. AnyApp is a host that can run a selected Experience. The source-mode StoryBuilder launch in AnyApp is an early authoring integration proof, not yet proof that the complete package-to-manifest-to-FSM_COS path is finished. The former `src/StoryForge` implementation and tests have been removed from this repository; the directory contains only a migration pointer.

Do not make the Experiences repository depend on StoryBuilder, and do not move the general composition kernel into either project. Connect them through stable domain/package contracts and the existing MicroBundle manifest conventions.

See [StoryBuilder → Experiences → AnyApp: first runnable milestone](docs/STORYBUILDER_ANYAPP_FIRST_RUN.md) for the vertical-slice contract and the verified gaps between authoring, captured package, manifest, artifact resolution, FSM_COS composition, and native presentation.

## Experience composition: activities, worlds, and journeys

The [Experience Composition Model](docs/EXPERIENCE_COMPOSITION_MODEL.md) distinguishes embeddable activities and tools from environment-bound worlds, and separates embedding, connection, and continuation. It defines the target architecture for portable games, editors, instruments, and cross-Experience journeys.

The shared FPS Holodeck direction is documented in the [Holodeck Experience destination contract](docs/HOLODECK_EXPERIENCE_CONTRACT.md). Experiences supplies canonical destination identity, content, capability requirements, and maturity/evidence; the host owns first-person movement, the visible construct, in-world doors, and transitions. The current Pages Observatory is a discovery surface, not yet that FPS runtime. [Track the contract in issue #79](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/79).

## The central idea

![One Experience, multiple manifestations](docs/assets/experience-manifestations.svg)

An Experience is not a WebApp, not a desktop window, and not a VR scene.

An Experience can have multiple manifestations.

## Digitens populate the universe

Digitens are the Workshop's digital citizens and belong to the world across institutions and experiences—not to one isolated page or demo. They arrive and depart, occupy roles, work at places, and provide the familiar human-scale interactions through which visitors use the world: a bank teller at a bank, a shopkeeper at a store, a technician in a laboratory, or a guide in the Exploratorium.

Treat citizen identity, role, lifecycle, workplace/service association, and interaction contracts as meaningful state. Browser, desktop, and VR hosts may render the same citizen differently, but must not invent unrelated populations for each manifestation. A role is not a functioning service until its underlying capability exists and is verified; design previews and current population visuals must be labelled honestly.

The Experience layer describes the citizen and authored intent; FSM_COS composes the needed capabilities; domain systems own authoritative work and state; hosts present the encounter. Digitens should make the universe feel inhabited everywhere, while their actual jobs give the visitor a reason to engage.

    EXPERIENCE
        |
        +-------------+-------------+
        |             |             |
      WebApp        AnyApp       VR Client
      browser       Windows       headset
        |             |             |
        +-------------+-------------+
                      |
               shared identity
               shared session
               shared state

The WebApp is good at distribution, discovery, browser interaction, visualization, and WebXR.

AnyApp is good at local CPU/GPU resources, desktop-native services, local persistence, artifact caching, and heavier computation.

A future VR client can focus on tracking, rendering, input, and low-latency interaction while using AnyApp for suitable heavier local computation.

## Co-entangled manifestations

“Co-entangled” is our architectural shorthand for multiple manifestations participating in the same Experience context. It does not imply quantum entanglement.

Connected manifestations may share:

- Experience identity
- immutable artifact identity
- protocol version
- session identity
- capability information
- lifecycle state
- selected objects
- explicit user events
- derived state
- synchronization sequence numbers
- health/heartbeat information

Shared identity does not mean shared implementation.

The browser does not become WPF. The VR client does not become AnyApp. AnyApp does not become the WebApp.

They communicate through explicit contracts.

## The deployment path

The desired user journey is:

    WebApp
      |
      | user chooses an Experience
      v
    published Experience identity
      |
      | explicit request to open desktop companion
      v
    anyapp://experience/{id}/{version}/{contentHash}?token=...
      |
      v
    AnyApp
      |
      | verify request and resolve immutable identity
      v
    FSM_COS
      |
      v
    Experience running locally

The custom URI scheme is a launch mechanism, not an authority mechanism.

Opening AnyApp must never mean that the browser supplied executable code to the desktop. It means the browser requested that the desktop resolve an immutable Experience identity.

## The bridge

The first bridge is intentionally small:

    WebApp
      |
      | loopback WebSocket
      v
    AnyApp Bridge

Messages are versioned envelopes containing protocol version, message type, session ID, sequence number, timestamp, and payload.

Initial vocabulary:

- hello
- welcome
- experience.request
- experience.state
- heartbeat
- event
- error

The bridge is a communication boundary, not a remote shell.

It must never become arbitrary command execution, arbitrary filesystem access, arbitrary assembly loading from browser input, or an unrestricted localhost API.

## Security is part of the architecture

The WebApp-to-AnyApp relationship crosses a trust boundary.

The initial model is:

    PUBLIC WEB
        |
        v
    BROWSER
        |
        | constrained, authenticated bridge
        v
    ANYAPP
        |
        | verified artifacts
        v
    LOCAL RUNTIME

The bridge should establish origin policy, launch authentication, session binding, sequence validation, message limits, capability negotiation, command allowlisting, artifact verification, least privilege, and auditable significant events.

The desktop should assume browser input is untrusted until validated.

See docs/SECURITY_MODEL.md.

## VR is another manifestation

VR should not become a separate architecture.

    EXPERIENCE
        |
        +----------+----------+
        |          |          |
      WebApp     AnyApp     VR Client
                              |
                              v
                         headset/browser

WebXR is a useful browser-side manifestation boundary. The shared architectural concepts should remain above the renderer:

- Experience identity
- semantic intent
- observer
- capability
- interaction
- state
- synchronization

A VR camera implementation must not leak into GUI.Core or Experience semantics.

## Observer

A useful common abstraction is:

    Observer
      - position
      - orientation
      - viewport
      - visible extent
      - detail horizon
      - interaction horizon

WPF, browser rendering, WebXR, and future native VR can realize this differently.

The semantic layer describes what is observable and interactive. The renderer decides how to realize it.

## Publication

See [`docs/PUBLICATION.md`](docs/PUBLICATION.md) for the artifact boundary from Experience build output to repository-backed composition.

## Workshop Showcase — WebApp-hosted Experience

The initial repository-owned showcase definition lives in [`experiences/WorkshopShowcase`](experiences/WorkshopShowcase/README.md). It contains the versioned Experience manifest and the complete current six-entry demonstration catalog. This is the start of migrating showcase content out of WebPage; the WebPage host does not yet load these files through the repository at runtime.

The intended boundary is Experience-owned identity, journeys, content, and MicroBundle requirements, resolved by the host through the repository path and composed by FSM_COS. WebPage remains responsible for browser lifecycle, host manifest selection, and presentation adapters.

## Independent package seeds

The first independently buildable Experience payloads now live here rather than inside a host:

- `TheSingularityWorkshop.Experiences.Forge` — Forge MicroBundle, Experience 3201.
- `TheSingularityWorkshop.Experiences.Moniker` — static Moniker content MicroBundle, Bundle 3101, and the shared motion contract.
- `TheSingularityWorkshop.Experiences.Moniker.Motion.Wave` — independent wave presentation MicroBundle, Bundle 3102, composed by a Moniker Experience when desired.
- `TheSingularityWorkshop.Games.Slots` — host-neutral single-line slot outcome evaluator with exact rational RTP for its documented rule set; simulation-only and not yet a MicroBundle artifact. See [slot contracts and probability](docs/GAMES_SLOTS_DESIGN.md).
- `TheSingularityWorkshop.Games.CasinoLedger` — host-neutral simulation ledger with atomic balanced postings, per-currency reconciliation, and tested buy-in/cash-out/wager-settlement builders; not yet an `IMicroBundle` artifact.

They reference the published domain/composition/GUI contracts; they do not reference AnyApp source. AnyApp remains a host and consumer of published Experience artifacts.

The first executable casino accounting slice is documented in [Casino ledger design](docs/GAMES_CASINO_LEDGER_DESIGN.md); it remains simulation-only and does not process real money.

## Game Economy MicroBundles

The temporary source plan for reusable RPG shops, card games, blackjack, slots, prize wheels, race markets, competitions, and tournaments is documented in [Game Economy MicroBundles](docs/GAME_ECONOMY_MICROBUNDLES.md). These remain independent, simulation-first capabilities; Economy provides neutral economic primitives, and Forge is the intended long-term authoring/publication surface.

## Atomic ontology corpus

The next test corpus is intentionally made from small semantic things:

- **Elements** — atomic element data with multiple possible presentations.
- **Digital Logic** — composable physical, combinational, sequential, modular, timing, programmable, and visualization bundles.
- **Software Design Patterns** — individually addressable patterns that can compose into larger pattern collections.

The repository should let these atoms remain independent while larger Experiences compose them. See issue #3 for the working extraction and test plan.

## Castle Siege — physical experiment and competitive play

Castle Siege is the planned physics-based build-and-destroy Experience: first a single-player, inspectable siege experiment, then an equal-kit construction duel with locked builds and alternating attacks. Its design contract assigns Experience identity and match rules here, physical outcomes to Physics, and scene/input/presentation to WebPage. The design is documented; a playable Castle Siege artifact and complete Physics-backed trajectory/impact loop are **not yet implemented**.

See [Castle Siege Experience design and implementation contract](experiences/CastleSiege/design/EXPERIENCE.md) and the [Physics experiment catalog](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/CASTLE_SIEGE_EXPERIMENT_CATALOG.md).

## Story Forge — StoryBuilder-owned capability

![Story Forge temporal model](docs/assets/story-forge-temporal-model.svg)

Story Forge belongs to [StoryBuilder](https://github.com/TrentBest/StoryBuilder), where its renderer-independent temporal model and query engine project from canonical StoryBuilder workspace records. Experiences does not own or build the story-domain engine. This repository may still contain Experience-authored content or MicroBundles that StoryBuilder authors against, but it must not duplicate story facts, timelines, provenance, or publication semantics.

The temporal-model concept art and historical architecture notes remain here as reference material; active implementation and tests are maintained in StoryBuilder. See the [StoryBuilder Story Forge project](https://github.com/TrentBest/StoryBuilder/tree/development/src/StoryBuilder.StoryForge) and [ownership/migration record](https://github.com/TrentBest/StoryBuilder/blob/development/docs/STORY_FORGE_OWNERSHIP_AND_MIGRATION.md).

## What belongs here?

This repository should contain things that can be independently built, versioned, published, and addressed as Experiences.

An Experience project should be able to:

1. build independently;
2. produce a deterministic artifact;
3. calculate an immutable content hash;
4. publish to MicroBundleRepository;
5. be referenced by an Experience manifest;
6. be retrieved by AnyApp;
7. be composed by FSM_COS;
8. be manifested by one or more hosts.

This repository should not become a copy of AnyApp, WebApp, FSM_COS, or the repository server.

## Artifact identity

An Experience manifest must eventually identify each required MicroBundle by immutable artifact identity:

    BundleId
    Version
    ContentHash

The hash is part of the identity of the consumed artifact.

That gives us:

    Experience
       |
       v
    Manifest
       |
       v
    BundleId + Version + ContentHash
       |
       v
    Repository
       |
       v
    verified bytes
       |
       v
    materialization
       |
       v
    FSM_COS

This is the seam that removes the temporary host-compiled MicroBundle catalog.

## Architectural rules

1. Identity before manifestation.
2. Manifest before execution.
3. Published artifacts are immutable.
4. Verify at every trust boundary.
5. WebApp, AnyApp, and VR communicate through versioned contracts.
6. A manifestation exposes only capabilities it actually has.
7. Local computation is an explicit capability.
8. Experience semantics remain renderer-independent.
9. Security comes before bridge convenience.
10. Keep the MVP small.

## The MVP vertical slice

The first complete path should be:

    Forge
      |
      v
    published Experience
      |
      v
    WebApp
      |
      | Open in AnyApp
      v
    AnyApp
      |
      | secure bridge
      v
    WebApp <----> AnyApp
      |
      +-- shared Experience identity
      +-- capability exchange
      +-- heartbeat
      +-- explicit events

Then, and only then:

    WebApp / AnyApp
           |
           v
       WebXR capable
           |
           v
        VR client

The Workshop is not building three unrelated applications.

It is building one Experience system with multiple doors into it.

See:

- docs/MANIFESTATION_ARCHITECTURE.md
- docs/SECURITY_MODEL.md
- docs/ROADMAP.md
- docs/STORY_FORGE_ARCHITECTURE.md

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
