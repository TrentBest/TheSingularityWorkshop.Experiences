# Experiences Pages — Observatory visitor experience

**Owner:** TheSingularityWorkshop.Experiences
**Narrative coordination:** [StoryBuilder issue #21](https://github.com/TrentBest/StoryBuilder/issues/21) and [shared cinematic contract discussion #26](https://github.com/TrentBest/StoryBuilder/issues/26)
**Root implementation:** `docs/site/index.html`
**Root source checkpoint:** `6b78ff7f5f40f304b01a2ab9f0789f4d9450a595`
**Holiday Sudoku exhibit:** `docs/site/sudoku/index.html` at `f1f855e26fe2a7220db75b79c3113fb8dfbf1b2f`
**Seasonal calendar module/tests:** `docs/site/sudoku/seasonal-calendar.mjs` / `seasonal-calendar.test.mjs`
**Current readiness (2026-12-19):** The Observatory catalogue now includes SingularityBunnies and ConstructorBots under Simulation & Construction, with honest maturity labels and links to their public browser experiences and Experiences-owned definitions. Pushes to `development` now run exact-head build/site verification and, when the checks pass, automatically publish the verified Pages artifact through CiAi. The current development source `41e7981abd357bd3ab94f0842945aedb87017837` has its build and Pages workflows queued; no successful deployment or public-route observation is claimed yet. The older checkpoints below remain historical evidence for their exact source revisions.

**Verified source checkpoint:** `6b78ff7f5f40f304b01a2ab9f0789f4d9450a595` · [Build run #1926](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/48256854139) completed successfully with all 30 jobs passing. **Exact-head visitor-site checkpoint:** the same SHA · [Pages verification run #374](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/48256854864) passed Experience-system verification, visitor-site validation, and artifact assembly/upload. The uploaded `github-pages` artifact has SHA-256 `2e004e0536163e9b9552a3fe3b8e2cf3ce71eebd769aeb2e4b4fb3b6c88e68dd`; the CiAi deployment job was skipped. [Sith Policy run #988](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/actions/runs/48256854136) failed because the live branch inventory contains 15 branches rather than the required `development` + `master`; branch reconciliation remains owner-controlled. These workflow results are exact evidence for the stated SHA only.

**Subsequent implementation awaiting exact-head verification:** commits `83da813` and `12b82fa` add focused tests for exact relationship resolution, deterministic host capability selection, and evidence-based destination assessment. These additions are newer than the verified `6b78ff7` checkpoint and must pass their own exact-head checks. The Pages artifact is not a deployment.

## Repository role

Experiences owns reusable Experience definitions, authored content, runnable domain implementations, portable manifest/identity semantics, and their technical evidence. It does not own StoryBuilder's shared narrative canon, host presentation, repository artifact storage, FSM_COS composition, or parent-namespace publication authority.

The visitor-facing root is an **Experiences Observatory**: a discovery instrument for entering authored games, puzzles, laboratories, learning journeys, and worlds. It is a catalogue and handoff surface, not a claim that every listed project is executable or production-ready. Its first featured playable door is **Holiday Sudoku**, presented with the nine stable seasonal symbol identities as a visual invitation. This is an exhibit-level preview, not a second root cinematic; the five-beat Observatory arrival remains the repository-wide opening.

The wider player-facing direction is a shared **first-person FPS Holodeck**: the player sees and inhabits a visible construct, discovers available Experience destinations as in-world doors, inspects their readiness, enters one, and can return to choose another. Experiences owns the canonical destination identity, authored content, capability requirements, and evidence; the host/runtime owns the first-person controller, spatial construct, door interaction, composition orchestration, and transitions. See the [FPS Holodeck Experience destination contract](HOLODECK_EXPERIENCE_CONTRACT.md) and [issue #79](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/79).

## Opening sequence

The root entrance presents a silent five-beat arrival, then hands the visitor into a fixed-stage Observatory instrument deck. The root has three navigable views—Welcome, Explore, and How it works—rather than a conventional long landing page. Explore uses live search, category filters, and a six-destination page turner so the catalogue remains navigable without page scrolling.

The opening sequence is:

1. **Threshold / Arrival** — identify the Experiences Observatory and establish that it is a collection of projects at different maturity levels.
2. **Purpose** — explain that an Experience is not the browser window or host used to present it.
3. **Composition** — introduce the distinction between authored Experience identity, manifests, immutable repository artifacts, FSM_COS composition, and host presentation. The page explicitly says the full authoring-to-host path is still in progress.
4. **Proof** — explain the maturity labels and direct visitors to source, tests, and limitations rather than treating a catalogue entry as evidence.
5. **Handoff** — invite visitors to choose a door and keep following the evidence.

The sequence advances automatically over approximately 21 seconds when motion is allowed, with manual Back/Continue controls, **Skip / Explore now**, and a Replay control in the catalogue. Arrow keys navigate beats; Escape skips. Keyboard focus stays within the arrival dialog and returns to Replay on exit.

## Accessibility and media

- The **root Observatory arrival** is silent: it has no narration, audio asset, or autoplay media. This statement applies only to the root cinematic, not every linked exhibit.
- The separate Elemental Weaving Academy lesson offers six original mono WAV cues after explicit visitor activation. They are authored exhibit assets, not autoplay, spatial playback, or CreatorNetwork integration; see the Academy section below.
- Reduced-motion preference disables automatic beat progression and decorative orbital animation; manual controls remain available.
- The sequence is keyboard-operable and includes visible progress, captions-as-text, skip, replay, and a narrow-screen layout.
- The orbital emblem is authored CSS illustration. It is not Renderer output, Visualize scene execution, live telemetry, or a physical simulation.
- The post-arrival root is a fixed-stage, no-page-scroll Observatory. Visitors switch between Welcome, Explore, and How it works; the catalogue is paged in bounded six-card groups and adapts its grid to narrow viewports.
- The interaction mode is a domain-specific observatory/instrument deck, not FPS or point-and-click RPG. It does not claim first-person locomotion or a live 3D environment.
- The fixed-stage root is still a discovery instrument, not the FPS Holodeck runtime or an artifact-backed live destination browser.
- The existing catalogue remains available without JavaScript; the cinematic is progressively enabled by its browser script.

## Evidence and maturity semantics

The hero now includes a live workflow proof console for the latest development Build & Tests, Sith Policy, and Pages verification runs. Each badge links to its owning workflow; the accompanying text explicitly warns that a latest-run badge is not evidence for an arbitrary SHA. Visitors must open the run to inspect exact revision and jobs.

The catalogue distinguishes playable browser entries from previews, design notes, and project documentation. Those labels describe the current visitor entry point, not package release readiness. A page build does not establish that an external destination is live, that a domain runtime is connected, or that a manifest has been admitted. The How it works view now includes an explicit destination-readiness card: authored identity → artifact resolution → host compatibility → exact artifact verification → Enterable. The page explains that Experiences assesses the first four from domain evidence, while only host/FSM_COS composition and activation can prove the final state. This is a truthful contract explainer, not a live destination-status feed or simulated transition.

Holiday Sudoku's nearest-holiday recommendation and next-date labels are driven by the isolated `docs/site/sudoku/seasonal-calendar.mjs` module. The exhibit overture derives its nine symbols from the same skin data, so the scene does not create a second symbol registry. `seasonal-calendar.test.mjs` covers upcoming-date rollover, the browser-local calendar, Thanksgiving, Evergreen, and unknown skin identities. The skin changes symbol artwork only; Sudoku rules and values are unchanged. The board supports arrow-key movement in all four directions, numeric entry, and Backspace/Delete clearing. Board focus is retained after selection and value entry; the grid uses a roving tab stop so keyboard users do not have to tab through all 81 cells.

Source implementation, exact-revision build/test verification, Pages artifact assembly/inspection, authorized deployment, public-route observation, and independent runtime exercise are separate states. The Pages workflow validates on development pushes and pull requests, then stamps the shared 👐 **JAZZ HANDS** signature onto every HTML page in the assembled artifact and uploads that artifact on every successful verification. The stamp includes the StoryBuilder return link, compact warm-gold treatment, and reduced-motion behavior; the artifact assembly step validates exactly one signature and stylesheet per HTML page. On pushes to `development`, the CiAi deployment job now runs automatically after successful Experience-system verification, visitor-site validation, and artifact assembly. The explicit `workflow_dispatch` path with `deploy=true` remains available for an owner-requested re-publication. A validated/uploaded artifact is not a deployment; only a successful deploy job and public-route observation establish publication.

## StoryBuilder boundary

This implementation follows the shared five-beat visitor grammar while keeping all Experiences-specific claims and catalogue entries in this repository. StoryBuilder owns shared narrative continuity and destination coordination; Experiences owns this scene, its controls, its catalogue content, and technical proof. No destination ID or local declaration schema has been invented. The future host-neutral destination/relationship contract is tracked in [issue #79](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/79); it must reuse manifest v1 identity and must not duplicate StoryBuilder's shared declaration and roster decisions.

## Next evidence gates

1. Keep the Pages workflow green against the exact source checkpoint and inspect the uploaded artifact.
2. Verify Skip, Replay, keyboard navigation, focus containment, reduced-motion behavior, and narrow-screen layout in a browser.
3. Replace the latest-run workflow badges with exact-source evidence only if the build pipeline can produce a trustworthy, current artifact manifest; do not hardcode green states.
4. Coordinate the Observatory's destination declaration and shared-world handoff with StoryBuilder #21/#26; keep narrative canon in StoryBuilder and Experience maturity/evidence here.
5. On `development` pushes, allow the existing verified CiAi deployment gate to publish automatically; then observe the public route and test the actual visitor behavior. Use `workflow_dispatch` with `deploy=true` only for an explicit re-publication request.


## Elemental Weaving Academy — simulated lesson exhibit

The Observatory catalogue links to the Academy teaching simulation at `docs/site/elemental-weaving/index.html`. This is a separate exhibit, not a second Observatory opening and not a live host manifestation.

It demonstrates the deterministic five-emblem layout (including shared seed-zero golden vectors), Spirit-above/Soul-below placement, dual-trigger admission, observer visual-perception filtering (including concealment of in-progress filaments and the sphere from non-magic observers), campus-vs-field instructional guidance, and user-initiated playback of six original Academy mono SFX assets. The six original WAV source cues are Experience-owned assets with a manifest and stable IDs. They are mono source cues, not spatialized playback or a CreatorNetwork integration. The C# domain binds each aspect's acoustic identity and recipe-authorized shared-world cue event to its asset ID, defines caster/magic-user/non-magic-user perception, and controls campus-only instructional affordances. Moving filaments and the central sphere are illustrative, not evaluator output. The separately tested C# recipe/session evaluator is not executed by this browser page.

The Pages workflow stages the six source WAVs, validates their manifest, RIFF/WAVE headers, mono channel count, sample rate and PCM16 format, checks the page controls/evidence label, syntax-checks its modules, and runs the deterministic layout tests. Artifact assembly remains distinct from CiAi deployment and public-route verification.
