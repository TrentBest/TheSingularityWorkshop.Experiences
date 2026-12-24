![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# Winter Hearth — Experience definition

**Status:** authored room scenario / capability contract. Not yet a live 3D room, physical snow simulation, combustion simulation, or verified FPS host destination.

Winter Hearth is a comfortable place to pause and play: snow beyond the windows, a fireplace, warm restrained lighting, a table with a readable game surface, and enough quiet space for the player to settle in.

## The visitor beat

1. **Arrive** — step into a calm winter room; the game table and hearth are immediately legible.
2. **Notice** — snow moves beyond the window; the fireplace draws the eye without overpowering the room.
3. **Settle** — choose a comfortable presentation profile, then approach the table.
4. **Play** — the game surface becomes the focus; environmental presentation remains present but never obscures interaction.
5. **Return** — the host may return the player to the shared Holodeck without creating a second world/session model.

Keep the in-world copy short. Let the environment do the welcoming.

## Authored scenario

The host-neutral room contract is in [`contracts/winter-hearth-room.example.json`](contracts/winter-hearth-room.example.json), validated by [`contracts/winter-hearth-room.schema.json`](contracts/winter-hearth-room.schema.json).

It records stable semantic identities and separates:

- **Physical inputs and observations:** fire/thermal state and particulate transport belong to Physics, with model-defined units, timestep, coordinate frame, provenance, and limitations.
- **Presentation:** flame appearance, snow representation, light response, material appearance, observer detail, and quality budgets belong to Visualize and Renderer.
- **Comfort preferences:** reduced motion, presentation intensity, brightness, contrast, and game-focus mode are player-facing presentation policy, not changes to physical truth.
- **Host behavior:** first-person camera, locomotion, spatial input, audio-device lifecycle, scene lifetime, and destination transition belong to WebApp / AnyApp / MyVR.

No repository-local bundle numbers, GPU handles, host types, or second Experience registry are introduced.

## Physics and rendering prerequisites

- [Physics #33 — bounded fire/combustion experiment](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/33): a CPU reference surface-combustion stepper and typed MicroBundle adapter now exist on `development`; the latest build/test evidence is still pending. The current scope covers bounded surface-cell temperature, fuel/oxygen-limited reaction, depletion, and heat release—not a gas-phase flame front.
- [Physics #72 — environmental particulate fields](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/72): a bounded 2D mass-concentration field, source accounting, and conservative donor-cell advection now exist. Settling, deposition, resuspension, species profiles, and snow behavior remain out of scope; this is not yet a snowfall model.
- [Visualize #18 — natural-phenomena visual proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/18): open. Visualize owns the image-producing effects, not the physical state.
- [Experiences #79 — FPS Holodeck destination contract](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/79) and [WebApp #14 — shared host pipeline](https://github.com/TrentBest/TheSingularityWorkshop.WebApp/issues/14): host presentation and handoff.

If a provider is missing, the room must say so and either omit that effect or show a clearly labelled authored preview. Never pass off an animation as a physical result.

## First vertical slice

1. Verify Physics #33's adapter CI and inspect the exact run-record contract; separately establish a snow-specific model before calling the window effect physically simulated.
2. Map their observations to Visualize's existing scene/resource path; Renderer chooses observer-relative fidelity and cadence.
3. Connect the same room definition to the first verified host surface.
4. Keep the game surface high contrast, large enough to read, and usable with environmental effects enabled.
5. Add repeatable tests for stable scenario identity, missing-provider behavior, reduced-motion settings, and game-input preservation.
6. Publish only after the actual host scene works; an illustration or scene definition alone is not a playable room.

## Tracking

Implementation and cross-repository coordination: [Experiences #101](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/101).

---

<p align="center">
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em>
</p>
