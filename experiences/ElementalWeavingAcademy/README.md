# Elemental Weaving Academy

The Academy is the learner's first institution for embodied spellcraft, not the boundary of the wider magical world.

Its technical contract is [Elemental Weaving Academy design](../../docs/ELEMENTAL_WEAVING_ACADEMY_DESIGN.md). The executable domain is in [src/ElementalWeaving](../../src/ElementalWeaving/README.md). StoryBuilder owns the school's founding, faculty, students, campus places, history, scenes and lesson continuity.

## Ownership
- Experiences owns elemental identities, rune permutations, spell recipes, casting admission, weave rules, progression and strain policy.
- StoryBuilder owns school canon, characters, campus places, scenes and continuity into the wider world.
- SURPS owns alignment, spell effects, costs, resistance and character-rule consequences.
- Gestures owns reusable spatial affordances and procedure evaluation.
- MyVR owns device observations, coordinate/time conversion, avatar mapping and immersive presentation.
- Renderer/Visualize own reusable representation; hosts own playback and device output.

## Current Experience evidence

Implemented and tested:
- Six aspect identities with materially composed emblem grammars.
- Distinct quiet/sustained/peak acoustic identities and recipe-authorized casting cue records; shared-world audibility is independent of visual magical perception.
- Deterministic five-vertex rune layout with four common aspects, Spirit above or Soul below, and an unsigned 64-bit recipe-owned permutation seed that preserves rune identity across casts. The browser preview accepts the same full unsigned 64-bit range and rejects overflow rather than silently narrowing the seed.
- A host-neutral dual-trigger admission evaluator over a timestamped, already-normalized input snapshot.
- Versioned spell recipes and a deterministic session evaluator with ordered one-/two-hand phases, sustained holds, alternating press rhythms, connection switching, normalized thread/sphere progress, recipe-supplied strain/burnout and safe interruption.
- Six original mono WAV SFX assets with stable manifest IDs; completed recipe phases emit asset-bound shared-world cue events.
- Opaque, versioned SURPS rule references for non-neutral alignment interactions. No local alignment thresholds or consequences are invented.

## Cross-repository integration evidence

- **Gestures:** its VR Magic Spellcasting Scenario demonstrates evaluator-backed reach/channel/arc procedure fixtures using the CPU Gesture evaluator. The document explicitly does not claim controller acquisition, IK, spell validity, particles, audio, or a live VR implementation. It currently says Spirit/Darkness; that vocabulary conflicts with Experiences issue [#80](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/80), which explicitly establishes Spirit/Soul and rejects Darkness. Experiences' Spirit/Soul contract is authoritative for this Academy; the Gestures owner has been asked to reconcile its scenario.
- **MyVR:** its portable core has timestamped, confidence-bearing spatial observations, coordinate-frame conversion and per-effector ordering. Its Android host integrates OpenXR session/frame/view and stereo swapchain lifecycle, but does not yet feed live controller/hand poses into that portable observation contract. It currently submits zero projection layers and displays diagnostic status text, not a rendered Experience. See the [Quest 2 host implementation record](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/blob/development/docs/QUEST2_ANDROID_HOST.md).
- **StoryBuilder:** owns the Academy's narrative canon and visitor journey, not the spell evaluator or device adapter. The [coordination issue](https://github.com/TrentBest/StoryBuilder/issues/21) tracks the shared Pages narrative and handoff.
- **Renderer / Visualize:** the Experience-owned `integrations/ElementalWeaving.VisualizeIntegration` now maps the immutable Academy snapshot into a source-, observer-, and spatially-provenanced Renderer frame plus a Visualize resource catalog. The host supplies the `RenderView`; the adapter does not fabricate camera or tracked-hand poses. The current mapping is CPU-side only; the Academy-specific software-Vulkan readback proof is the next gate.
- **SURPS:** alignment thresholds, effects, costs, resistance and character consequences remain rules-authority dependencies. Until a canonical SURPS rule contract is available to consume, the Experience retains opaque rule references rather than inventing mechanics.

## Next gates

1. Connect the deterministic evaluator to a narrow Experiences ↔ Gestures ↔ MyVR adapter using actual source contracts; spatial recognition and device acquisition remain with those owners.
2. Resolve canonical SURPS rule identities and evaluation semantics.
3. Add skill/difficulty acceptance envelopes through Gestures without changing recipe identity or duplicating spatial recognition.
4. Execute the real Academy frame through Visualize's existing non-SVG backend and retain source-provenanced pixel/readback evidence. The current snapshot has no spatial hand-guide anchors, so the integration renders abstract thread-progress ribbons and does not invent tracked hands.
5. Advance to MyVR only after live device observations can supply valid host views/hand positions and the host can submit a non-empty projection layer.

The browser Academy remains a **simulated lesson preview**: it demonstrates rune layout, observer filtering, original mono SFX assets and the dual-trigger gate. The separately tested C# recipe evaluator is not executed by the browser page; the exhibit does not perform spatial gesture recognition, apply SURPS consequences, acquire Quest tracking, or spatialize audio. No live Quest, companion compute or production spell simulation is claimed.

Implementation work belongs on `development`. This document does not authorize merge to `master`, package publication, release, Pages deployment, or branch deletion.
