# Elemental Weaving domain

This project contains the host-neutral executable domain foundation for the Elemental Weaving Academy.

## Implemented
- Six aspect identities: Fire, Water, Air, Earth, Spirit and Soul. Each cast presents four common aspects and exactly one of the two alignment aspects.
- Material emblem grammars: each aspect has a primary medium, motion/structure and readability cue.
- Distinct acoustic identities from quiet texture through sustained body to peak character, plus a spatial character.
- Recipe-authorized casting audio cue data with normalized intensity, sequence metadata and stable asset IDs.
- Six original mono WAV SFX assets plus a manifest, packed as domain content; the consuming host owns spatialization, mixing, attenuation and playback.
- Shared-world audibility: magical visual-perception rules do not mute casting sound for observers who cannot see in-progress magic.
- A deterministic regular-pentagon rune layout: Spirit occupies the upper vertex, Soul the lower vertex, and the four common aspects are permuted from a seed stored in the versioned recipe, preserving spell identity across casts.
- A dual-trigger casting-admission gate over host-normalized input state.
- Versioned spell recipes with ordered one-hand/two-hand phases, sustained holds and alternating secondary-button presses.
- A deterministic session evaluator for connection switching, thread/sphere progress, recipe-bounded rhythm power, strain/recovery, burnout and safe interruption. Sustained-hold time begins only after the first matching accepted contact observation; the preceding observation interval is never credited.
- Recipe-phase completion events that emit the connected aspects' stable audio asset IDs.
- Observer-perception policy for caster, Spirit-/Soul-aligned magic users and non-magic observers; sound audibility and completed manifestations remain universal.
- Campus guidance policy that enables instructional affordances on campus and removes them beyond campus without changing recipe evaluation.
- Distinct alignment-required, reinforcing and reductive policy references.

## Not implemented
This project does not acquire controller/hand input, perform spatial affordance recognition, map tracked arm geometry, apply SURPS consequences, render particles/yarn, play spatial audio, or connect to MyVR/ServerApp. It consumes host-normalized observations and Gestures acceptance results. Skill/difficulty acceptance envelopes remain future work.

The catalog uses Soul as the owner's intended term, not Darkness. The WAV assets are original procedural synthesis authored for this Experience; no third-party samples are used. Recipe fixture strain values are test fixtures, not global or canonical spell defaults. Eligibility and consequences remain SURPS-owned; the Experience stores opaque references and does not invent thresholds, alignment deltas, spell costs or consequences. MyVR and Gestures retain their device and procedure responsibilities.

Run focused tests with:

    dotnet test tests/ElementalWeaving.Tests/TheSingularityWorkshop.Experiences.ElementalWeaving.Tests.csproj --configuration Release

## Public API documentation

The public domain surface carries XML documentation comments and the project emits an XML documentation file during build. The API describes its host-neutral inputs and outputs explicitly: timestamps are nanoseconds, rune positions are metres in the declared coordinate frame, normalized progress/intensity values are in the range [0, 1], and recipe-owned strain/cadence settings are not global spell defaults. The evaluator consumes normalized observations and already-accepted affordance results; it does not acquire devices or perform spatial recognition.

## Multi-effector integration boundary

The current session input is a normalized pair of hand contacts at one timestamp. That is a deterministic Experience-domain fixture; it is not proof that independently sampled hands were synchronized or accepted atomically by Gestures. The next provider seam is documented in [Multi-effector phase handoff requirements](../../docs/contracts/WEAVE_MULTI_EFFECTOR_CONSUMER_REQUIREMENTS.md). Gestures must own the generic synchronized phase result; Experiences maps that result to its recipe and retains spell progress, strain, burnout and completion authority. No Gestures package/project dependency is added until CiAi's exact-commit dependency gate authorizes it.

## Production presentation boundary

The Academy production scene is owned by the Workshop rendering path: **Experience snapshot → Renderer → Visualize → host surface**. Experiences retains all spell rules and publishes immutable, revisioned presentation state; Renderer owns observer-relative representation and neutral frame commands; Visualize owns resource realization and backend execution; AnyApp/MyVR/WebApp own device and surface lifecycle.

The current browser lesson is a simulated teaching preview only. Its inline illustration is not evaluator output, live tracking, or production rendering. SVG is not the production target for this Experience, and it must not be replaced by a hand-written Canvas/WebGL/Three.js renderer. Reuse the existing Visualize `RendererFrameAdapter`, resource contracts, and GPU backend path. The detailed boundary and evidence ladder are in [Elemental Weaving presentation handoff](../../docs/contracts/ELEMENTAL_WEAVING_PRESENTATION_HANDOFF.md); implementation is tracked by [Experiences #88](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/88) and [Visualize #67](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/67).

A software-Vulkan readback can establish deterministic backend correctness, but does not establish physical-GPU performance, AnyApp/MyVR host presentation, or headset verification. No Visualize/Renderer package dependency is added until CiAi's exact-commit dependency gate authorizes the runtime capability composition.
