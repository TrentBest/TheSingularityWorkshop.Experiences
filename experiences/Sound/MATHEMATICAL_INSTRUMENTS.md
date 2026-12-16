# Mathematical Instruments: Models That Make Sound

**Status:** architecture proposal with one cross-repository executable seed. SingularitySFX now has a bounded offline sine-tone renderer, but this document does not claim a complete procedural instrument engine, Experience/MicroBundle audio provider, or audible device integration.

## Thesis

An instrument is a controllable system that turns excitation and performance intent into a time-varying signal.

A physical instrument does this through matter: a string vibrates, an air column resonates, a membrane flexes, a plate rings, a reed couples airflow to vibration. A mathematical instrument describes the relevant behavior directly and computes the resulting signal.

The Singularity Workshop should treat these as peers:

- **Physical instruments:** modeled from geometry, material, excitation, and boundary conditions.
- **Mathematical instruments:** defined by equations, state-space systems, oscillators, resonators, nonlinear dynamics, stochastic processes, or other executable models.
- **Measured instruments:** represented by recorded captures, sample sets, measured transfer functions, or impulse responses.
- **Hybrid instruments:** combine physical models, measured data, procedural synthesis, and artistic processing.

An instrument is not limited to a traditional object. It may be an imagined machine, a creature, a landscape, a mathematical process, or a controllable mapping from gestures and data into sound.

## The source-to-listener chain

Keep five distinct stages:

1. **Excitation / performance intent** — a strike, bow, breath, pluck, pressure, gesture, note event, parameter trajectory, or generated control signal.
2. **Instrument model** — the system that transforms excitation into source motion or a digital signal.
3. **Source radiation** — the signal emitted into the surrounding medium, including spectrum, directivity, timing, and level.
4. **Acoustic propagation and reception** — Physics models supported paths, environment response, and receiver observations.
5. **Presentation** — monitoring, playback, recording, mixing, spatial rendering, or export.

A note event is not a waveform. An instrument model is not a room. A room pressure field is not a speaker output. Keep the contracts separate so each layer can be replaced, tested, and explained.

## A useful mathematical vocabulary

Different sound-producing systems call for different models. These are model families, not a mandatory implementation list.

| Model family | What it describes | Sound possibilities |
|---|---|---|
| Oscillator | Periodic or quasi-periodic motion | Tones, drones, vibrato, electronic voices |
| Harmonic/additive | Sum of sinusoidal partials | Bells, organ-like tones, evolving spectra |
| Subtractive/filter | Excitation shaped by resonant filters | Wind-like, reed-like, synthetic textures |
| Modal resonator | Coupled decaying modes | Metal, glass, wood, plates, bells |
| String / waveguide | Traveling waves and reflections on a string or tube | Plucked, struck, bowed, wind-column models |
| Physical interaction | Contact, friction, impact, fracture, fluid flow | Scrapes, knocks, rattles, breaking, engines |
| Nonlinear dynamics | State-dependent systems with feedback or instability | Distortion, chaotic tones, squeals, unusual timbres |
| Stochastic process | Controlled random processes with statistical structure | Wind, rain, fire, crowds, granular textures |
| Sample / measured response | Captured source behavior or measured transformation | Real instruments, found sounds, authentic spaces |
| Hybrid graph | Composition of multiple models and processing stages | Complex designed instruments and soundscapes |

A single instrument can contain multiple models. For example, a struck metal object can combine a transient contact excitation with a set of inharmonic resonant modes, frequency-dependent damping, and a directional radiation model.

## A model is an executable instrument definition

An authored instrument definition should identify:

- Stable instrument identity and schema version.
- Model family and implementation/provider capability.
- Input controls and units, including legal ranges and automation behavior.
- Excitation interface: impulses, continuous drive, note events, gestures, or recorded input.
- Internal state requirements and reset/retrigger semantics.
- Sample-rate and block-size constraints, if it generates audio samples.
- Output signal contract: channel count, amplitude convention, sample format, timing, and latency.
- Determinism policy and random seed handling.
- Parameters that affect physical interpretation versus artistic controls.
- Provenance: authored equations, measured source, training/reference data if any, and provider version.
- Expected computational cost and whether the model is suitable for real-time execution or offline rendering.

The authored definition describes what the instrument is and how it is controlled. A provider implements the model. The host schedules and presents it. A saved project should not become inseparable from one audio device, operating system, or manifestation.

## The useful hierarchy: SFX as model-driven instruments

A sound effect can be authored as an instrument with an event-specific excitation and control mapping. The effect is not necessarily a prerecorded clip selected by an event name.

A useful abstraction is:

\[
\text{event} \rightarrow \text{excitation} \rightarrow
\text{instrument model} \rightarrow \text{emitted signal}
\rightarrow \text{acoustic environment} \rightarrow \text{listener}
\]

For a general stateful model, let \(u(t)\) be its excitation/control input, \(z(t)\) its internal state, and \(\theta\) its authored parameters:

\[
\dot z(t) = f(z(t), u(t), \theta), \qquad
y(t) = g(z(t), u(t), \theta)
\]

The output \(y(t)\) is a signal, not yet a room response or speaker output. A linear time-invariant model is a useful special case: its output can be represented as the convolution of an input excitation with an impulse response. Nonlinear, time-varying, stochastic, or stateful models require their own execution and validation rules.

Examples:

- **Door slam:** contact impulse excites door-panel modes; latch and frame contacts add secondary transients; panel material, dimensions, damping, and closure speed alter the result.
- **Footstep:** shoe/surface contact produces an excitation; the shoe, floor material, and supporting structure contribute different resonances and transients.
- **Glass break:** a fracture event generates a distribution of fragment impacts; each impact excites resonant modes, with size and material affecting the spectrum and decay.
- **Cannon impact:** collision mechanics provide impulse and contact location; target material and geometry shape the source vibration; the environment carries the emitted sound.
- **Wind:** a stochastic turbulent-flow model drives resonant or filtered structures; gust envelopes and geometry alter the sound over time.
- **Imaginary creature:** a user-authored vocal-tract or resonator network is driven by a controllable excitation, without pretending the creature exists in nature.

A single event can excite several coupled instruments, and one instrument can serve many events. An authored SFX preset is therefore best treated as a reusable model graph plus event/excitation mapping, parameter values, and provenance. A sample may still be the best source for some sounds; the system should allow recorded, synthesized, physical, and hybrid paths without pretending they are equivalent.

## Example: a mathematical bell

A first useful model can be a bank of damped modes. Each mode has a frequency, amplitude, phase, and decay rate. The emitted signal is the sum of those modes:

\[
x(t) = \sum_{m=1}^{M} A_m e^{-t/\tau_m}
\cos(2\pi f_m t + \phi_m), \qquad t \ge 0
\]

Here:

- \(A_m\) is the initial amplitude of mode \(m\).
- \(f_m\) is its frequency in hertz.
- \(\tau_m\) is its decay time constant in seconds.
- \(\phi_m\) is its initial phase.
- \(M\) is the number of modes retained.

A bell's partials are generally not exact integer multiples of one fundamental frequency. The mode frequencies and decay rates shape its recognizable character. A strike model can determine how strongly each mode is excited based on strike position, direction, and contact characteristics.

This is a useful teaching instrument because its parameters are visible and interpretable. It is not yet a complete physical bell: it omits structural coupling, nonlinear contact, complex radiation, and many other effects unless those are added.

## Example: an imagined instrument

A user could define a sound-producing system with:

- Three coupled oscillators.
- A nonlinear coupling term.
- A slow control signal that changes stiffness.
- A stochastic excitation source.
- A resonant filter representing a chosen enclosure.
- A spatial radiation pattern.

The result may sound like no existing instrument. That is not a defect. The user can save the model as an instrument, expose selected parameters as controls, automate those controls over a performance, and share the model with its dependencies and provenance.

The model need not claim to represent a real physical object. Label it as a designed mathematical instrument and preserve the equations/provider version that produced it.

## Instrument controls and performance

Instrument controls should be independent from musical notation and performer choreography.

- A **score** may request a pitch, duration, velocity, articulation, and timing.
- A **performer** may provide breath, bow pressure, strike position, or expressive gesture.
- The **instrument model** maps these controls to excitation and internal parameters.
- The **audio engine** generates the waveform and maintains sample-accurate state.
- The **FSM** may coordinate performance lifecycle, sections, entrances, and high-level scheduling, but should not calculate every audio sample in an ordinary state-transition loop.

A virtual instrument can expose both musician-friendly controls and expert model parameters. A beginner might see "brightness" and "decay"; an advanced user may edit modal frequencies and damping coefficients. Both should operate on the same underlying instrument definition.

## Physical accuracy versus artistic freedom

Every model should declare its intent:

- **Physical model:** claims a defined physical interpretation and must validate against analytical, measured, or experimental references.
- **Approximate physical model:** uses a declared simplification and reports its limits.
- **Measured model:** derives behavior from identified recordings or measurements and preserves capture conditions.
- **Artistic model:** intentionally prioritizes controllability or aesthetic effect over physical fidelity.
- **Hybrid model:** identifies which stages are physical, measured, approximate, or artistic.

Do not market a mathematically interesting sound as a physically accurate simulation without evidence. Conversely, do not restrict creative instruments to models that correspond to known objects.

## Runtime and offline execution

Not every model belongs in the real-time audio callback.

- **Live path:** bounded execution time, preallocated memory, no blocking I/O, explicit latency, stable sample-rate behavior.
- **Offline laboratory path:** may use expensive solvers, long windows, high oversampling, parameter sweeps, and detailed physical simulation.
- **Baked artifact:** stores a reusable waveform, sample set, transfer function, or other derived representation with provenance and invalidation rules.

An offline result can become a real-time instrument asset. It must retain enough metadata to identify the model, parameters, sample rate, and transformation history that produced it.

## Validation and observability

Every executable model should have small reference cases:

- Silence and zero-excitation behavior.
- Known input/output relationship for a simple parameter set.
- Frequency and decay checks where applicable.
- Stability under sustained excitation.
- Parameter-boundary and invalid-input tests.
- Determinism under a fixed seed where promised.
- Sample-rate and block-size behavior.
- Peak/RMS level and clipping behavior.
- CPU time, allocations, memory, and latency under representative workloads.
- A rendered reference artifact for human listening, without treating subjective listening as a substitute for numerical checks.

For physical models, compare against an analytical or measured reference and report error. For artistic models, validate declared controls, repeatability, and runtime behavior rather than inventing a physical accuracy claim.

## Composition and MicroBundle boundaries

Potential reusable semantic roles include:

- Instrument definition — authored identity, model family, controls, and provenance.
- Model provider — executable implementation of one or more model families.
- Excitation source — strike, pluck, breath, bow, gesture, data stream, or stochastic drive.
- Performance mapping — converts score/gesture controls into instrument parameters.
- Rendered asset — immutable waveform or derived signal with technical metadata.
- Acoustic source descriptor — places the emitted source in the physical world.
- Room/environment reference — links to a supported Physics environment model.
- Output route — declares a host-neutral destination role; actual devices remain adapter-owned.

These are candidate boundaries, not numeric MicroBundle IDs. Audit the existing ID inventory and current MicroBundleDomain contracts before assigning any IDs or declaring providers executable.

## First implementation sequence

1. Keep the current Physics pressure-field sampler explicitly scoped to steady-state single-frequency propagation evidence.
2. Define a host-neutral instrument/source signal contract in the actual audio-engine home.
3. Implement one simple mathematical instrument: a damped modal resonator with a generated impulse excitation.
4. Render it to a known PCM format and verify frequency, decay, timing, peak level, and deterministic output.
5. Place that source and a listener in a simple room; use only acoustic behavior supported by the Physics implementation.
6. Compare a dry source with a clearly labelled approximate room treatment until a validated time-domain room response exists.
7. Add a second model family and compose both as a small instrument graph.
8. Expose the same authored instrument in a browser-facing studio and a headless/offline renderer.

The first proof should be deliberately small but complete: edit a model, excite it, hear it, inspect its mathematics, place it in a room, render it, and reproduce the result.

## Ownership

- **Experiences:** authored instrument identity, musical intent, performer/ensemble relationships, and user journey.
- **SingularitySFX:** instrument-model execution, signal generation, sample/asset ingestion, processing, mixing, recording, playback, and export.
- **Physics:** physical excitation/propagation/receiver models and validated numerical evidence.
- **FSM_UserIO:** capture permissions, device discovery, and host-specific input acquisition lifecycle.
- **Visualize:** model graphs, parameter curves, waveforms, spectra, notation and acoustic-field displays.
- **FSM_API:** orchestration and lifecycle coordination, not per-sample DSP.
- **GUI / AnyApp / WebPage:** manifestations and device/output adapters.

SingularitySFX now exists on its `development` branch and contains a bounded .NET 10 `SineToneRenderer` plus a PCM16 RIFF/WAVE encoder. Its exact-head CI and Sith Policy passed at [1e91b21](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/commit/1e91b21f4d1d04336751e5793d92855a1092c8f48f16b5803e636f1065622d99): [CI 49694753045](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/actions/runs/49694753045) · [Sith 49694753061](https://github.com/TrentBest/TheSingularityWorkshop.SingularitySFX/actions/runs/49694753061). That is a first oscillator and artifact-encoding primitive, not the damped modal-resonator proof described above, not a complete engine, and not an Experience/MicroBundle provider. Keep this design proposal distinct from implementation evidence until the source/score contracts, provider lifecycle, acoustic handoff, and an end-to-end audible manifestation are implemented.

## Cross-repository output milestone — 2026-12-16

The first SingularitySFX offline slice now includes a mono float32 sine renderer and a PCM16 RIFF/WAVE encoder that returns an immutable-by-contract byte view, sample metadata, and SHA-256 digest. Focused tests cover the WAV header, PCM16 full-scale quantization, silence, and repeatable bytes/digest. This does not yet implement the damped modal-resonator instrument described in the first implementation sequence, a MicroBundle provider, an audio-device adapter, or an end-to-end audible Experience.