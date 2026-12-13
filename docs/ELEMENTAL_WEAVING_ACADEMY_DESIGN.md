# Elemental Weaving Academy

**Status:** authored design / implementation contract  
**Owner:** Experiences  
**Primary runner:** MyVR (required for the immersive manifestation)  
**Optional exploration:** desktop FPS manifestation  
**Narrative authority:** StoryBuilder  
**Rules authority:** SURPS  
**Reusable procedure authority:** Gestures  
**Presentation authorities:** Renderer / Visualize

This document defines the Experience-owned casting model and the cross-domain seams for the Elemental Weaving Academy. It is a design contract, not evidence that live Quest tracking, spell execution, particle rendering, or production gesture recognition already exists.

The academy is the player's first school of embodied spellcraft. It is a beginning, not the boundary of the magical world: lessons teach a difficult physical language that players later use without assistance in a much larger Workshop universe.

## 1. Design principles

1. **Embodied, not menu-driven.** A spell is performed through spatially located elemental connections, coordinated hands, rhythm/hold behavior, and a learned weave.
2. **Teach, then withdraw.** The academy exposes ideal gestures and recipe cues. Beyond academy grounds, instructional overlays disappear; the player must remember.
3. **One rules model, multiple hosts.** Spell recipes and progression are host-neutral. MyVR is the required immersive runner; desktop FPS is an optional manifestation, not a second rules implementation.
4. **Visible evidence, not visual authority.** Threads, particles, ghosts and spheres visualize authoritative Experience/Gestures state; the visual effect itself never proves a spell phase succeeded.
5. **Perception is part of the world.** Alignment and magical aptitude determine what an observer can perceive during a cast. Completed magic manifests to everyone.
6. **SURPS-grounded consequences.** Spell effects, costs, resistance, alignment and character progression must use SURPS rules/ontology. This document does not invent replacement mechanics.

## 2. Elemental emblems

Each cast exposes exactly five reachable emblems:

- Earth
- Water
- Air
- Fire
- exactly one alignment emblem: **Spirit** or **Soul**

A caster's alignment determines which alignment emblem is active for them: Spirit for a sufficiently good-aligned caster, Soul for an evil-aligned caster. The precise threshold and alignment progression are SURPS-owned rules and must be resolved against the canonical SURPS contract rather than hard-coded here.

Spirit is always above the four common emblems; Soul is always below them. This vertical invariant allows trained observers to infer the alignment-element position from hand placement. The four common emblems occupy the other positions. Their assignment to those positions may be deterministically permuted between casts, so players must learn the spatial arrangement rather than memorize a fixed element-to-coordinate mapping.

Every emblem has a stable semantic identity and an authored presentation identity: glyph, particle signature, color/material treatment, and optional sound/haptic cue. These are Experience declarations consumed by presentation adapters; they are not renderer-specific assets embedded in the spell rules.

## 3. Entering casting mode

Both hand triggers must be held simultaneously to enter the casting stance. One trigger alone does not admit a cast. On successful admission:

1. The five active emblems appear within the player's reachable forward space.
2. Their elemental particle signatures become active.
3. The current lesson may project ideal ghosted hand placements and a procedure preview.
4. The Experience begins a cast session with a stable cast identity, recipe reference, deterministic seed, and explicit lifecycle state.

The trigger requirement is a semantic rule. MyVR maps physical devices to left/right trigger observations and supplies timestamps, confidence/freshness, and coordinate-frame conversion. Experience contracts must not name Quest controller buttons or vendor-specific pose types.

## 4. Hand connection and thread formation

A spell recipe declares which hand(s) connect to which emblems and in what order or overlap. A connection is not accepted merely because a rendered hand looks close: the host supplies observations, Gestures evaluates the reusable spatial/temporal affordance, and the Experience applies spell-specific recipe rules.

For each valid connection:

1. The corresponding avatar hand follows the achieved tracked hand/controller position through the host's supported avatar mapping.
2. Elemental particles travel from the emblem along the corresponding avatar arm.
3. Their path may wander organically over the arm, according to the declared presentation profile.
4. At the elbow, the particles visibly leap toward the casting sphere.
5. The contribution joins the sphere as a jittering, particulate filament, like yarn being wound around a ball.
6. The sphere's rotation and weave response reflect authored spell complexity and current evaluated casting state.

The visual model distinguishes at least:
- source emblem and element identity;
- left/right effector contribution;
- valid connection interval;
- arm-path and elbow-transfer presentation;
- sphere contribution and accumulated weave state;
- completion, interruption or rejection.

The Experience owns the authoritative contribution/recipe state. Renderer/Visualize own the reusable rune, particle, thread and sphere presentation primitives. MyVR integrates the presentation into the immersive frame. Gestures owns reusable procedure/affordance evaluation, not spell identity or particle simulation.

## 5. Contact, rhythm, hold and power

While both triggers remain held, each hand can supply a secondary-button contact signal. The Experience recipe declares how this signal is interpreted:

- **Rhythmic recipe:** alternating presses contribute a cadence measurement. Faster valid alternation may contribute more power, subject to recipe-defined bounds and SURPS-grounded costs/consequences.
- **Sustained recipe:** a continuous hold contributes a duration measurement.
- **Mixed recipe:** a sequence may combine holds, alternation, simultaneous contact, switching, or ordered phases.

These are recipe semantics, not a universal hard-coded rule. Store the observed events with per-hand identity and monotonic timestamps so the same input trace and recipe version can be evaluated deterministically. The host reports press/hold observations; Gestures evaluates applicable reusable timing/coordination procedures; Experiences interprets them according to the spell recipe.

The academy may display cadence, hold and phase cues. Those explanatory values are not available as instructional overlays beyond the school grounds.

## 6. Casting sphere and complexity

The casting sphere collects contributions from the elbows and winds their particulate filaments into a coherent weave. Spell complexity may affect sphere rotation speed, weave topology, phase count and required coordination. The mapping from recipe complexity to visual behavior is presentation policy; spell success remains determined by the recipe evaluator.

The Experience must distinguish:
- requested/ideal weave;
- observed hand/contact trace;
- accepted procedure phases;
- accumulated elemental contributions;
- strain/cost state;
- completion evidence;
- manifested result.

A visually impressive sphere cannot turn an incomplete or invalid trace into a successful spell.

## 7. Observer perception

Perception rules apply to in-progress magic. They are not merely particle visibility settings.

| Observer | During casting | After completion |
|---|---|---|
| Caster | Their active emblems, own hand/arm contributions, sphere and casting feedback | Manifested spell |
| Magic-user observer | Other caster's hand positions and visible post-elbow contributions, subject to the observer's inability to perceive opposing-alignment energy | Manifested spell |
| Non-magic-user | No in-progress emblems, magical threads or casting sphere | Manifested spell |

A good-aligned observer cannot perceive Soul energy. An evil-aligned observer cannot perceive Spirit energy. The observer can still see the other caster's hand positions and all contributions that are perceptible to them after those contributions leave the elbows. The invariant Spirit-above / Soul-below placement helps trained observers infer the hidden contribution's identity without revealing its energy.

The caster's own alignment emblem is visible to them. The academy may intentionally expose additional teaching projections to learners as a lesson aid; this is a bounded campus teaching exception, not a change to the world's general observer-perception rules.

On successful completion, the spell manifests and becomes visible to everyone, including non-magic-users. The transition from hidden/incomprehensible casting to universally visible manifestation is a core dramatic beat.

## 8. Academy guidance and mastery boundary

### On campus

The lesson system may show:
- ideal ghosted hand positions and posture;
- the intended emblem connection order;
- which hands participate and when;
- required simultaneous connections;
- rhythm/alternation cues;
- sustained-hold cues;
- an idealized gesture replay for each taught spell;
- accessible warnings when the learner is approaching a failure or strain threshold.

The learner should be taught quickly through clear, diegetic demonstrations. Difficulty comes from performing the procedure accurately, coordinating both hands, remembering sequences and managing the recipe's timing—not from opaque interface design.

### Beyond campus

Instructional help is absent:
- no ghost hands or ideal pose;
- no emblem selection or placement guide;
- no recipe/order prompts;
- no cadence meter or press-rate hint;
- no hold-duration hint;
- no ideal gesture replay.

The spell system itself remains the same. Only the availability of instructional affordances changes with the Experience's authored location/context. This policy must be tested as an Experience rule, not implemented as a hidden host-only toggle.

## 9. Strain, interruption and failure

The Experience owns spell-specific strain, safe duration, warning thresholds, recovery and burnout consequences, but those rules must be grounded in SURPS where they affect character resources or outcomes. Thread thickness or sphere animation is a projection of authoritative state, not a strain meter by itself.

Explicitly handle:
- trigger release;
- secondary-button release or invalid cadence;
- lost tracking or low-confidence observations;
- stale or out-of-order timestamps;
- invalid coordinate frames;
- unreachable or blocked targets;
- missing simultaneous connection;
- premature release;
- interruption, cancellation and session loss;
- invalid recipe/version or unavailable required capability.

Invalid or stale input must not silently complete a spell. The result should identify whether the cast is incomplete, interrupted, rejected, failed, or indeterminate, and apply only the consequences authorized by the recipe and SURPS.

## 10. Portable records and deterministic evaluation

The first implementation slice should define versioned, host-neutral records for:

- element and emblem identity;
- alignment-emblem selection reference;
- rune layout and permutation seed;
- cast session and spell recipe identity;
- hand/effector role;
- semantic trigger/contact/press/hold observations;
- timestamp and coordinate-frame metadata;
- accepted affordance/procedure phases;
- elemental thread contributions;
- sphere/weave accumulation;
- strain/cost state;
- completion/interruption evidence;
- observer perception result;
- campus guidance availability.

Use stable semantic IDs, explicit schema versions, declared units/frames and deterministic seeds. Do not invent numeric runtime IDs or repository-private artifact handles. Immutable artifact identity and dependency closure follow the canonical MicroBundle publication contract.

Given the same recipe version, policy version, seed and valid observation trace, the Experience evaluation should produce the same result. Hardware tracking noise is an input observation and should be captured in reproducible test traces rather than hidden inside nondeterministic rule logic.

## 11. Ownership and integration boundaries

| Concern | Authority |
|---|---|
| Runnable academy Experience, spells, recipes, rune permutations, weave semantics, progression, campus guidance policy and save state | Experiences |
| Canonical school, teachers, students, places, history, scenes, lesson beats and narrative continuity | StoryBuilder |
| Alignment, spell effects/costs/resistance and character-rule consequences | SURPS |
| Reusable spatial affordances, procedure phases, multi-effector timing/coordination and deterministic guidance evaluation | Gestures |
| Device/session observations, coordinate/time conversion, tracking confidence, avatar mapping, immersive local presentation and haptics | MyVR |
| Physical contact, constraints and achieved physical outcomes where relevant | Physics |
| Reusable glyph, ghost, particle, thread and sphere presentation | Renderer / Visualize |
| Composition and dependency closure | FSM_COS / MicroBundleDomain / MicroBundleRepository according to their contracts |

Do not move spell catalogs or school canon into Gestures or MyVR. Do not make Experiences depend on a host-specific device SDK. Do not create a parallel SURPS rules system or duplicate StoryBuilder narrative records.

## 12. Vertical slice and evidence gates

1. **Emblems:** exactly five active identities; Spirit/Soul mutually exclusive; Spirit-above/Soul-below invariant; deterministic common-element permutation.
2. **Casting admission:** both-trigger gate with explicit invalid/release behavior.
3. **One connection:** one hand reaches one emblem; deterministic accepted contact; arm-to-elbow-to-sphere contribution trace.
4. **Two connections:** simultaneous two-hand coordination and interruption behavior.
5. **Weave input:** one alternating-press recipe and one sustained-hold recipe; deterministic cadence/duration and recipe-specific power behavior.
6. **Sphere:** presentation consumes evaluator-backed contributions; complexity changes the authored weave/rotation presentation without becoming a success authority.
7. **Perception:** tests for caster, good and evil magic-user observers, and non-magic-users; opposing alignment energy is hidden; completed manifestation is universal.
8. **Campus boundary:** lesson ghosts and recipe cues appear on campus and disappear outside, with no change to the underlying spell contract.
9. **SURPS:** validate spell identity, alignment, costs, consequences and progression against canonical rules.
10. **MyVR:** consume the supported host contract; keep deterministic software tests distinct from device/hardware verification.
11. **StoryBuilder:** bind authored school/place/character/lesson IDs and continuity; do not duplicate narrative canon.

Every demo and Pages projection must label its evidence level: **conceptual**, **simulated**, **evaluator-backed**, or **hardware-verified**. No live Quest tracking, production spell runtime, or hardware success claim is permitted without exact source, tests and device evidence.

## 13. Related work

- Experiences [#80 — Elemental Weaving Academy](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/80)
- Gestures [#42 — Adaptive gesture ghosts and learned action affordances](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/42)
- Gestures [#43 — Reusable Gesture MicroBundles](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/43)
- MyVR [#47 — Spatial gesture-guidance adapter](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47)
- StoryBuilder [#21 — Unified Workshop universe and Pages coordination](https://github.com/TrentBest/StoryBuilder/issues/21)

## 14. Publication and deployment guardrail

Implementation work belongs on `development`. This design does not authorize merge to `master`, package publication, release, Pages deployment, or branch deletion. The Pages experience should be coordinated through StoryBuilder and should show only the evidence level the implementation has actually earned.


## 15. Element-authored sound and shared acoustic reality

Casting is audible to everyone in the shared scene, including non-magic-users. Magical perception controls what an observer can see; it does **not** mute the event. A non-magic-user may see no emblems, threads or sphere and still hear a caster's fire gathering, water building or air accelerating around them. Sound is a world event, not a private caster UI.

Each elemental emblem is composed from its element, not merely decorated with an element-colored generic glyph:

- **Fire:** living flame, ember flow, heat shimmer and combustion-like motion.
- **Water:** coherent liquid motion, droplets, ripples and flowing volume.
- **Air:** pressure-like distortion, dust, leaves, mist or other air-borne evidence, not a solid blue icon.
- **Earth:** soil, stone, grit, mineral facets and grounded particulate motion.
- **Spirit / Soul:** alignment-specific authored manifestations, with the perception restrictions in §7 preserved.

Each element has its own authored sound identity and layered SFX profile. Sound should communicate the material and scale of the force, not just play a generic rising whoosh. Baseline examples:

| Element | Quiet / initial cast | Amplified cast |
|---|---|---|
| Fire | close crackle, small flame, ember snaps | a broad, engulfing inferno roar; a huge dry-forest-scale wall of fire, without implying a literal forest is present |
| Water | trickle, drops, a small stream | immense waterfall / torrent roar |
| Air | barely audible breeze and subtle pressure movement | violent tornado-like wind surrounding the listener |
| Earth | granular movement, settling grit, stone creak | deep tectonic rumble, grinding mass and heavy impacts |
| Spirit / Soul | distinct, alignment-authored signature | a stronger version of that identity, still subject to observer perception |

These are expressive references, not numeric loudness targets. The current Experience implementation now includes six original mono WAV source cues (Earth, Water, Air, Fire, Spirit and Soul), each bound to a stable asset ID in the audio manifest and packed as domain content. The browser Academy exhibit plays them only after visitor activation. They remain mono source assets: the future host owns spatial playback, attenuation, mixing, device output and synchronization. No CreatorNetwork asset resolver or integration is claimed; the connected CreatorNetwork/SingularitySFX repositories did not expose a usable asset-delivery contract during this implementation pass. Experiences owns semantic cue identity, elemental mapping, recipe trigger, intensity intent and the source asset mapping. An audio asset must never be required to infer spell success.

Amplification is recipe-defined. A valid rhythm, sustained hold or other declared input can drive an authored intensity envelope; it does not simply multiply volume without limit. The recipe declares the input-to-intensity mapping, clamps/curves, transition timing, and any SURPS-governed cost or risk. Fire should grow into a roar, water into a waterfall, and air into a tornado-scale soundscape as the evaluator accepts more amplification. The sound must remain legible, spatially coherent and safe for listeners; perceived intensity can grow through layers, density, bandwidth, motion and spatial extent rather than unsafe peak loudness.

The soundscape follows the same authoritative cast event and world-space source as the visible effect. All nearby observers receive the audible event, even if perception filtering hides its magical visuals. Completed manifestations and their associated sound continue according to the authored effect. Test the observer matrix separately for visual visibility and audio audibility; never implement opposing-alignment visual occlusion by muting audio.

## 16. Alignment interaction is a spell rule, not a universal gate

Spells may interact with alignment in three materially different ways:

1. **Alignment-required:** the caster must satisfy a SURPS-defined alignment requirement to use the spell. This is admission, not an alignment reward.
2. **Alignment-reinforcing:** successful use reinforces or advances alignment according to SURPS rules. The spell's thematic identity may align with the consequence, but the Experience does not invent the amount or progression rule.
3. **Alignment-reductive:** use reduces or shifts alignment according to SURPS rules, even where the caster otherwise qualifies to perform the spell.

A spell may declare the applicable alignment interaction and canonical SURPS rule reference. Do not collapse all three into a single required-alignment check, infer alignment from Spirit/Soul emblem visibility, or assume every spell reinforces the caster's current alignment. The active Spirit/Soul emblem remains determined by the canonical alignment/threshold rule; a spell's alignment consequence is a separate rules evaluation. If a spell both requires and changes alignment, the admission check and post-use consequence must be explicit and ordered by SURPS. Missing or unresolved SURPS references must fail closed or return an explicit indeterminate result; no locally invented alignment thresholds or deltas.

## 17. Companion compute: MyVR as sensor and display endpoint

The academy's high-fidelity target is a **companion-compute architecture**. MyVR is the thin immersive device wrapper: it reports device observations and presents the Experience, while a paired desktop compute host takes on as much non-frame-critical work as the Experience can safely delegate. The host choice follows the Experience's declared workload and capability needs; it is not a fixed AnyApp dependency.

**ServerApp is the preferred desktop compute-host candidate for this architecture.** Its intended domain is the Workshop's host platform for approved server roles and remote-compute sessions. It is a better fit for a governed, authenticated, capability-advertising compute service than making the desktop application host itself the remote execution authority. AnyApp remains an independent peer desktop manifestation and may supply desktop-local services, caching, authoring, persistence or local fallback where an Experience actually needs those capabilities. It is not a prerequisite for MyVR, a required proxy to ServerApp, or the default owner of remote compute.

The intended data flow is:

1. **MyVR device:** capture controller/hand poses, rotations, trigger/contact states, timestamps, tracking confidence, coordinate-frame identity and session health. Map observations to stable host-neutral records.
2. **Companion session boundary:** authenticate and pair the device with an explicitly selected ServerApp instance; negotiate protocol/schema versions, workload capabilities, clock mapping, coordinate frames, quality-of-service and session ownership. Reject stale, replayed, malformed or incompatible observations.
3. **ServerApp compute role:** admit only declared, bounded and authorized workloads; evaluate deterministic spell state and multi-hand procedures; perform expensive world/particle/field simulation and desktop GPU work where the advertised role actually supports it. The role's authority and resource limits must be explicit.
4. **Presentation return path:** deliver versioned presentation output, spatial-audio events and state acknowledgements to the immersive endpoint with explicit sequence numbers and timing metadata. Return semantic results and presentation data through typed contracts—not arbitrary commands, executable payloads or unrestricted remote access.
5. **MyVR presentation:** present the received result while retaining device-local tracking, immediate input response, audio/device output, OpenXR frame scheduling, swapchain ownership, display timing and platform-required late pose correction/reprojection.

This is a division of responsibility, not permission to move every operation off-device. MyVR's OpenXR frame loop and motion-to-photon-critical work remain local. Heavy simulation, world generation, AI/reasoning, content preparation and suitable GPU workloads are candidates for delegation only when the Experience declares them delegable and measured latency/throughput make remote execution appropriate. The headset must remain viable for eligible Experiences without a companion. A late or missing desktop result must not fabricate a successful cast, block the next device frame, or corrupt authoritative state.

**Evidence boundary:** ServerApp's current source has useful foundations—validated server-role manifests, deterministic CPU/memory placement planning, a host-owned role-adapter seam, FSM_COS/Execution composition integration, bounded in-process hosted work, and a durable file-store role. Those are not yet a remote compute service: current placement is an in-memory plan, role adapters are in-process, and the inspected source does not establish authenticated device pairing, a network workload protocol, GPU capability discovery/reservation, remote presentation streaming, or MyVR integration. The ServerApp #5 workstream explicitly owns the next remote-compute contract. Do not describe those future capabilities as implemented.

AnyApp may participate independently when local desktop capabilities are useful, but the Experience contract remains host-neutral. A ServerApp adapter, local-only MyVR execution path, or another explicitly negotiated host can satisfy the workload contract without leaking transport/vendor details into spell recipes. The system selects by declared requirements, measured device/host capability and user consent—not by hard-coded host preference alone.

The first implementation must prove a narrow vertical slice before scaling: device observations in; deterministic cast evaluation and one elemental effect on a separate desktop ServerApp role; versioned presentation/audio event out; MyVR endpoint presents it; measured latency, cancellation, timeout, disconnect and reconnect behavior recorded. Compare a local-only baseline with ServerApp companion compute. The companion path is an explicit negotiated capability; unsupported or disconnected hosts produce a clear unavailable/degraded state, never silent semantic divergence. Do not claim Quest performance, GPU offload, or end-to-end streaming until exercised on the actual target hardware.

## 18. Expanded vertical slice and evidence gates

Add these gates to the sequence in §12:

12. **Element-authored emblems:** verify each emblem's geometry/material/particle identity is composed from its element rather than a generic glyph with a color swap.
13. **Shared audio perception:** verify all observer classes hear an in-progress cast while visual perception remains filtered; verify spatial source and distance behavior.
14. **Recipe amplification:** test quiet and amplified Fire, Water and Air profiles with deterministic input traces; verify intensity envelopes, bounds and transitions, not just a volume scalar.
15. **Alignment interaction:** test required, reinforcing and reductive spell policies independently against canonical SURPS rule references, including unresolved references and pre-/post-use ordering.
16. **Companion compute:** test protocol negotiation, coordinate/time mapping, stale and out-of-order observations, packet loss, reconnect, presentation sequence ordering and local fallback; measure device-to-host and host-to-display latency on real hardware.
17. **Performance budget:** record CPU/GPU/frame-time, memory, network bandwidth and thermal behavior on the target headset and companion desktop. Do not infer performance from desktop simulation alone.

The evidence labels in §12 remain mandatory. Audio authored assets, a local simulator, desktop rendering, and a successful protocol unit test are distinct evidence; none by itself establishes a working immersive companion-compute experience.




## 19. Verified source implementation baseline — 2026-12-13

The executable domain is separate from the chemistry-oriented `src/Elements` project. The catalog defines **six distinct aspect identities**: Fire, Water, Air, Earth, Spirit and Soul. Each cast presents exactly five runes: the four common aspects plus exactly one alignment aspect—Spirit for a sufficiently good-aligned caster or Soul for an evil-aligned caster. SURPS remains the authority for eligibility and consequences.

The current `src/ElementalWeaving` implementation provides:

- **Material emblem grammar:** each aspect has a primary medium, motion/structure and readability cue. The emblem is materially evidenced, not only a coloured glyph.
- **Acoustic identity and assets:** each of the six aspects has distinct quiet texture, sustained body, peak character and spatial character, a stable asset ID, and an original mono WAV cue. The manifest is tested against the catalog.
- **Casting audio events:** a completed recipe phase emits a cue per connected aspect, carrying recipe ID, asset ID, normalized intensity and sequence metadata. The shared-world audibility invariant is independent of magical visual perception.
- **Rune layout:** five positions form a regular pentagon in an explicitly named local frame. Spirit is fixed at the upper vertex; Soul at the lower vertex; Earth, Water, Air and Fire are deterministically permuted with a stable SplitMix64/Fisher–Yates seed stored in the versioned recipe, so casts of the same recipe preserve rune identity.
- **Casting admission:** a simultaneous host-normalized snapshot admits a stance only when both hand triggers are held.
- **Versioned recipes and deterministic sessions:** ordered phases can require one hand or two simultaneous hand/aspect connections. Sustained-hold and alternating-press phases are supported; faster valid alternation contributes a normalized recipe-bounded power value.
- **Thread and sphere progress:** evaluated phases expose normalized hand-to-elbow and elbow-to-sphere thread contributions, plus deterministic sphere progress for a renderer.
- **Strain and interruption:** recipes supply explicit warning/burnout thresholds, strain rate, recovery rate and maximum observation gap. Tracking loss, invalid/mismatched frames, stale or out-of-order samples, trigger release and cancellation fail safely. Burnout is terminal.
- **Observer perception:** casters see their own in-progress magic; magic-user observers see hand positions and visible post-elbow contributions but cannot see the opposing alignment energy; non-magic users see no in-progress magic or sphere. All observers hear casting cues and see completed manifestations.
- **Academy guidance:** the on-campus policy exposes ghosted hands, connection order, hand cues, rhythm/hold hints, ideal replay and accessible strain warnings. Beyond campus, instructional affordances are absent while the same spell recipe/evaluator remains active.
- **Alignment policy references:** Required, Reinforcing and Reductive are separate policy kinds; non-neutral policies require an opaque SURPS rule reference. No local alignment thresholds, deltas, costs or character consequences are evaluated.

The tests cover six distinct material/acoustic identities and asset IDs, WAV manifest integrity, Spirit/Soul exclusivity and vertical placement, regular-pentagon geometry, deterministic golden vectors, dual-trigger admission, one-/two-hand phases, pair switching, hold accumulation beginning at the first matching accepted contact sample (without crediting the preceding interval), alternating cadence, thread/sphere progress, recipe-authorized cue emission, configurable strain/burnout and safe interruption.

The thread records are normalized domain progress, not tracked arm geometry or rendered yarn. The recipe evaluator consumes host-normalized observations and Gestures acceptance results; it does not perform spatial recognition. Recipe fixture strain values are test data, not global defaults or SURPS rules.

This is semantic domain code, not a renderer, spatial gesture engine, Quest tracking adapter, SURPS evaluator or ServerApp transport. Skill/difficulty acceptance envelopes, live MyVR/Gestures adapters, actual thread geometry/rendering, host spatialization/playback, Quest verification and companion compute remain separate gates.


The inspected Gestures contract provides reusable single-effector spatial target acceptance, not the Academy's multi-effector spell procedure. MyVR provides host-neutral timestamped pose observations and frame transforms, but native Quest tracking and an Academy manifestation remain separate evidence gates. No canonical SURPS source schema was found in the connected repository search. No Gestures, MyVR, SURPS, Renderer, Visualize, CreatorNetwork, AnyApp or ServerApp package dependency is introduced here.

## 20. Pages and narrative evidence boundary — 2026-12-13

The Observatory's Elemental Weaving Academy page is a **simulated teaching exhibit**. Its browser observer matrix is expressed as a pure, independently tested policy: aspect-specific rune/filament visibility, hand-position visibility, in-progress sphere visibility, completed-manifestation visibility, and the invariant that casting audio remains audible to every observer class. The preview supplies the actual five aspects in the seeded layout as post-elbow contribution identities, and the policy applies the domain rule that a magic-user sees an in-progress sphere only when at least one supplied contribution is visible to that observer; empty or fully concealed contribution sets do not reveal the sphere. Its JavaScript layout module shares the deterministic Spirit/Soul golden vectors with the C# domain; its observer control illustrates the visual-perception matrix; and its cue controls play six original mono WAV SFX assets from `src/ElementalWeaving/Assets/Audio`. The manifest binds stable asset IDs to those files and the Pages workflow stages and validates them in the site artifact. These are Experience-owned first-party assets, not a CreatorNetwork integration; they are mono source cues for a future host to spatialize, not production spatial playback or proof of a live spell evaluator.

StoryBuilder owns the school's founding, faculty, students, campus, lesson scenes, historical canon and narrative continuity. Experiences owns the executable elemental domain and spell recipes. SURPS remains the rules authority; Gestures the reusable procedure evaluator; MyVR the required immersive device wrapper; Renderer/Visualize the visual presentation primitives; ServerApp the preferred optional desktop compute candidate. AnyApp remains an independent peer manifestation.

The next implementation gates are canonical SURPS rule-reference binding, a reusable observer-perception policy, skill/difficulty acceptance envelopes through Gestures, and typed observation/event adapters for Gestures/MyVR/ServerApp. Renderer integration and hardware/remote-compute claims remain separate evidence gates.
