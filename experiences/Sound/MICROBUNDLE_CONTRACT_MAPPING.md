# Sound Experience — MicroBundle Contract Mapping

**Status:** design mapping; not an executable MicroBundle or publishable Experience artifact.

This document maps the Sound Experience proposal to existing Workshop contracts before any sound-specific schema or runtime is introduced.

## Existing contracts to reuse

| Concern | Existing owner / contract | Sound use |
|---|---|---|
| Executable capability identity | MicroBundleDomain IMicroBundle and MicroBundleDescriptor | Each independently executable source, capture, or processing capability implements the neutral lifecycle. |
| Provider identity | MicroBundleProvider in the descriptor | Declare a stable provider key; do not overload the Experience manifest's semantic capability names. |
| Dependency and configuration | MicroBundleDependencyRequest; configuration bytes are opaque to the domain contract | Declare required capabilities and pass sound-specific configuration through a separately versioned payload contract. |
| Authoring/tooling fields | MicroBundleDefinition, MicroBundleField, MicroBundleFieldBuilder | Expose stable parameter IDs for editor-visible settings. Do not treat labels or nesting paths as durable IDs. |
| Portable artifact revision and delivery | MicroBundleDomain portable identity + MicroBundleRepository Core | Identify exact content by canonical ontology string + exact version + SHA-256; repository stores and verifies bytes. Repository-private numeric handles never appear in Experience manifests. |
| Experience identity and composition intent | Experience-owned manifest | Name the experience, pin artifact identities, and declare semantic capabilities. This is not a MicroBundle descriptor or runtime assembly. |
| Runtime composition | FSM_COS / composition host | Resolve dependencies, load bundles, arbitrate, and build the runtime. A sound MicroBundle must not implement a second composition loop. |

Reference contracts:
- [MicroBundleDomain architecture](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/ARCHITECTURE.md)
- [MicroBundleDomain getting started](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/GETTING_STARTED.md)
- [Stable parameter identity](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/STABLE_PARAMETER_IDS.md)
- [MicroBundleRepository architecture](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository/blob/development/docs/ARCHITECTURE.md)
- [Experience publication boundary](../../docs/PUBLICATION.md)
- [Castle Siege manifest contract example](../CastleSiege/manifest/MANIFEST.md)

## Keep portable, storage, and runtime identities separate

The normative boundary is [MicroBundleDomain's identity model](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain/blob/development/docs/IDENTITY_MODEL.md):

1. **Portable capability identity** is the canonical ontology string (for example, a stable sound instrument/model capability name).
2. **Immutable artifact revision** is canonical ontology + exact version + SHA-256. This is what an Experience manifest pins.
3. **Repository storage address** is a repository-private numeric handle or blob locator. It is an implementation detail and never belongs in an authored Experience manifest.
4. **Platform runtime slot** is a platform/FSM_COS-local numeric index used for fast lookup after portable resolution. It is not portable and is not the repository storage handle.
5. **Domain runtime object ID** remains a numeric compatibility contract on MicroBundleDescriptor/IMicroBundle. The materialization boundary must explicitly reconcile it with the platform slot; it must not be inferred from the repository handle.

These identities are related, but are not interchangeable. Do not serialize a repository handle or platform slot into an Experience manifest, use a DLL hash as a parameter ID, or treat an Experience manifest as a MicroBundle descriptor. Do not assign numeric IDs merely to name mathematical instruments or SFX presets.

## First vertical slice: chamber performance

The first slice should exercise composition without prematurely committing to a synthesis engine or audio device API.

### Authored Experience ingredients

- A chamber-performance Experience definition with its own stable Experience ID/key and schema version.
- A short authored phrase/score with explicit tempo and timebase.
- One source choice: an authored sample asset or a declared procedural/live source provider. The definition must state which kind it references.
- One performer role and a small ensemble membership list.
- A venue/receiver configuration that references stable geometry/acoustic capability IDs without claiming a physical result.
- A manifestation policy that says whether the current host can preview the source, display metadata only, or consume a live input.

### Executable MicroBundle candidates

Do not assume every semantic noun needs a separate executable bundle. Start with only the capability boundaries required by the slice:

1. **Sound source provider** — owns the declared source interface and reports whether it supplies authored media, procedural output, or live input. It must not claim device playback merely because it exposes a source.
2. **Instrument model provider** — executes a declared model family (for example, modal resonator, oscillator network, waveguide, nonlinear system, or stochastic generator) behind a versioned signal contract. A provider is an implementation, not the authored instrument identity.
3. **SFX model graph / preset** — composes model providers, excitation mappings, parameter values, and provenance into a reusable effect. It may remain authored configuration rather than a separate executable bundle until independent behavior/versioning justifies one.
2. **Sound phrase/content provider** — supplies versioned score/phrase data and timing metadata; it need not synthesize audio.
3. **Ensemble composition provider** — validates role membership and links the selected phrase/source into a performance plan; it must not become a host scheduler or audio callback.
4. **Optional output adapter** — host-specific and only added when a real browser/desktop output path is implemented and tested. Do not make the neutral Experience contract depend on Web Audio, WASAPI, WPF, or a particular device.

An instrument, band, orchestra, or choir can be represented as authored semantic composition data where that is sufficient. A separately executable MicroBundle is justified when it provides a reusable capability contract, independent versioning, or behavior—not merely because the noun exists.

## Candidate semantic identifiers

These are proposed semantic keys only, **not assigned numeric MicroBundle IDs**:

- sound.instrument.model
- sound.instrument.physical
- sound.instrument.mathematical
- sound.instrument.measured
- sound.instrument.hybrid
- sound.sfx.model-graph
- sound.excitation.impact
- sound.excitation.friction
- sound.excitation.stochastic
- sound.source.authored-media
- sound.source.procedural
- sound.source.live-input
- sound.content.phrase
- sound.performer.role
- sound.ensemble.chamber
- sound.ensemble.band
- sound.ensemble.orchestra
- sound.ensemble.choir
- sound.environment.venue-reference
- sound.receiver.position
- sound.capture.microphone
- sound.production.mix
- sound.output.playback

Do not allocate repository storage handles or platform runtime slots in Experiences. The repository and platform allocate those within their own namespaces. Author portable ontology + exact version (+ SHA-256 where available/required), and let the repository/FSM_COS resolve local numeric identities through their explicit contracts. The legacy Domain numeric runtime ID remains a compatibility concern at materialization, not an authoring-time ID to invent.

## Configuration and evolution rules

- Use a separately versioned sound configuration payload; the MicroBundleDomain dependency configuration remains opaque bytes.
- If fields are exposed through MicroBundleDefinition, assign stable IDs using the existing field builder. Example namespace: com.thesingularityworkshop.sound.source.sample-rate. Keep IDs stable across label/localization and layout changes.
- Define units and clocks explicitly. Do not mix score beats, wall-clock timestamps, simulation time, and audio sample indices without an explicit mapping.
- Separate authored intent, source media, generated waveform, Physics observations, and actual host playback in data and UI.
- Keep licensed media as repository-delivered artifacts, not embedded as large blobs in the Experience manifest.
- Unknown schema versions and unsupported provider capabilities must fail explicitly rather than be guessed.
- A missing audio device or provider must degrade to a declared metadata-only/unavailable state, not silently report success.

## Acceptance gate

The first executable implementation is ready only when all of the following exist:

- The authored Experience uses canonical portable ontology strings and exact artifact revisions; it contains no repository-private storage handles or platform-local runtime slots.
- Concrete IMicroBundle implementations compile against the current MicroBundleDomain package.
- The manifest pins explicit artifact versions and SHA-256 values for publishable builds.
- Contract fixtures prove the same authored definition can be read by browser and desktop consumers without host-specific fields.
- Tests distinguish source availability, generated/sample content, computed Physics metadata, and device playback.
- A small end-to-end preview is backed by a real provider/output implementation, or explicitly labels itself metadata-only.

No audio engine, synthesis provider, source asset, or playback path is claimed implemented by this design document.
