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
- **Renderer / Visualize:** the Experience-owned `integrations/ElementalWeaving.VisualizeIntegration` maps the immutable Academy snapshot into a source-, observer-, and spatially-provenanced Renderer frame plus a Visualize resource catalog. The host supplies the `RenderView`; the adapter does not fabricate camera or tracked-hand poses.

### Verified non-SVG backend evidence

The producer-backed Academy frame has now passed both existing Visualize backend paths. Visualize's exact-head [Build and test run #50712782272](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50712782272) passed on commit `54070d53c2f941d05238c5644ec00d251bd6c18f`, using the pinned Experiences producer source `2a579d557899e2dd1d42c3de6f9854effaf727cb`.

The verified path is:

`AcademyPresentationSnapshot → AcademyRenderFrameFactory → RendererFrameAdapter.AdaptWithProvenance → VisualizerFrameResourcePlanner.Plan → VisualizerFrameWorkloadEncoder.Encode → backend`

The producer-backed frame retains source ID/revision/revision token, observer ID/revision, coordinate frame `academy-forward`, spatial unit `meters`, and ordered semantic entity/part identities. It contains five visible rune anchors, two thread entities (two abstract progress segments each), the casting plane and manifestation sphere: **11 ordered draw commands / 966 indices**, four unique geometry resources and nine unique materials.

- **Software Vulkan:** Mesa lavapipe / llvmpipe, 256 × 256 readback. Raw RGBA SHA-256: `1905ba0b6ef2c803be7750645e6e37f8b4f11c670e31faa5117baa7c676e8efd`. Artifact: [academy-vulkan-pixel-proof #17400539144](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50712782272/artifacts/17400539144).
- **Browser WebGPU:** the exact producer-exported v1 frame was submitted by headless Chromium 161 with WebGPU available in a secure context; the captured canvas is 1062 × 597. PNG SHA-256: `9dbf8e0bbdc12f4040937af721e4595cc03685a82d52b66aeb59a1779d6f1e63`. Artifact: [academy-browser-webgpu-pixel-proof #17400574027](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50712782272/artifacts/17400574027).

These are backend execution and pixel-evidence milestones, **not** physical-GPU benchmarks, a visitor-facing Academy runtime, or AnyApp/MyVR host presentation. The current Academy snapshot has no spatial hand-guide anchors; its thread portions are abstract progress paths, not tracked hand/controller positions. The browser proof reuses Visualize's existing WebGPU submission runner and is not yet wired into the Academy Pages lesson.

- **SURPS:** alignment thresholds, effects, costs, resistance and character-rule consequences remain rules-authority dependencies. Until a canonical SURPS rule contract is available to consume, the Experience retains opaque rule references rather than inventing mechanics.

## Next gates

1. Verify observer changes through the complete snapshot → Renderer → Visualize path: visible contributions and detail must update from observer policy without mutating spell truth.
2. Prove a real host-neutral consumer path for AnyApp/MyVR. A compile or headless browser proof is not host readiness; MyVR still needs live device observations, a valid host view/hand positions, and a non-empty projection layer.
3. Coordinate StoryBuilder's player briefing and the host's input handoff before promoting the lesson to a visitor-facing scene.
4. Resolve canonical SURPS rule identities and evaluation semantics, then add skill/difficulty acceptance envelopes through Gestures without duplicating spatial recognition.

The browser Academy remains a **simulated lesson preview**: it demonstrates rune layout, observer filtering, original mono SFX assets and the dual-trigger gate. The separately tested C# recipe evaluator is not executed by the browser page; the exhibit does not perform spatial gesture recognition, apply SURPS consequences, acquire Quest tracking, or spatialize audio. The renderer-backed proof above is a separate CI artifact, not the page's runtime. No live Quest, companion compute or production spell simulation is claimed.

Implementation work belongs on `development`. This document does not authorize merge to `master`, package publication, release, Pages deployment, or branch deletion.
