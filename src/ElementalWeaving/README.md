# Elemental Weaving domain

This project owns host-neutral semantic identities for the Elemental Weaving Academy. It is deliberately separate from chemical Elements: chemical atomic identity and magical elemental identity are different domains.

## Implemented

- Five stable Academy aspects: Fire, Water, Air, Earth and Spirit.
- Material emblem grammars: the emblem's substance and motion evidence its element rather than merely displaying a colored icon.
- Distinct acoustic identities from quiet texture through sustained body to peak character.
- Recipe-authorized casting audio events with normalized intensity and monotonic sequence metadata.
- Shared-world audibility: magical visual-perception rules do not mute casting sound for observers who cannot see in-progress magic.

## Boundaries

This is semantic data and event construction, not a renderer, asset library, mixer, audio engine, spatializer, or device adapter. A host maps cue identity to versioned CreatorNetwork/SFX assets, spatializes and mixes it, and enforces device-safe output limits. Experiences owns cue meaning and recipe-authorized intensity. Hosts own playback and output.

The catalog does not invent spell recipes, alignment thresholds, alignment consequences, progression rules, or casting success. Those require canonical SURPS rules and the Academy's recipe/evaluation domain. Spirit is the public-facing aspect name here; whether SURPS canon requires a distinct Soul term or a Spirit/Soul relationship remains an explicit canon-binding task.

## Example

A successful recipe evaluation may emit a CastingAudioCue for Fire at intensity 0.15 while a small flame forms, or at 1.0 for a recipe-authorized inferno. The host chooses safe output gain and spatial playback. The event is audible to every observer regardless of their magical visual perception.

## Verification status

The project is source implementation, not a claim of Quest hardware playback or remote ServerApp delivery. Those integrations require their own adapters and end-to-end tests.
