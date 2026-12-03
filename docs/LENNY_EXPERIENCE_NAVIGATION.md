# Little Lenny — Experiences navigation and composition boundary

**Status:** first navigation slice, implemented on Experiences `development`; StoryBuilder coordination is open in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).

## Visitor journey

1. The visitor arrives at the Experiences Observatory. Little Lenny is not the default feature and does not auto-open.
2. The visitor chooses **Worlds & Stories** from Explore.
3. The Little Lenny catalogue entry opens the dedicated story threshold at `docs/site/lenny/index.html`.
4. The threshold offers a short, manuscript-grounded orientation and an explicit choice to enter the separately hosted reading preview.
5. The reader remains independently navigable and retains its manuscript page order.

The threshold is a destination, not a second reader and not a replacement for StoryBuilder's authoring workspace.

## Ownership and canon

- **StoryBuilder:** authored story workspace, narrative continuity, manuscript/source provenance, cast/places/scenes, visual proposal/review decisions, and immutable authored/publication editions.
- **Experiences:** visitor discovery, threshold presentation, reader identity, reading interaction, and Experience-specific presentation lifecycle.
- **Host/site:** browser navigation and transport.
- **Reader:** static reading presentation. It must not require StoryBuilder at runtime.

The threshold's short premise is a faithful orientation to the opening of the supplied story. Its typography, ocean atmosphere, layout, and transition are presentation proposals—not story canon or approved character/environment artwork. The visual treatment deliberately avoids depicting an unapproved character design.

## Publication and source boundaries

The current reader consumes `experiences/Lenny/story.json`; `CompositionManifest.json` carries stable manuscript page IDs and source provenance for StoryBuilder authoring. The 33 story pages and their order/text are not edited by this navigation slice.

The threshold is part of the Observatory artifact under `docs/site`. The reader is published separately by its existing preview workflow. These are separate publication paths: validating/deploying the Observatory does not prove the reader workflow or its live URL. Do not describe the current preview as an immutable, author-approved StoryBuilder edition; that remains a publication gate to complete with StoryBuilder.

## First-slice acceptance evidence

- Observatory arrival does not feature or automatically open Lenny.
- The Worlds & Stories catalogue's Explore link resolves to the threshold, not a repository source folder.
- The threshold offers a deliberate reader-entry action and working return navigation.
- The threshold is included in the Observatory Pages local-link validation.
- Keyboard navigation, readable contrast, responsive layout, and reduced-motion preferences are respected.
- The manuscript JSON, composition manifest, reader, and existing 33-page sequence remain unchanged.
- The Pages workflow reports the exact build/validation result; a source commit alone is not evidence of deployment.

## Next StoryBuilder handoff

Use the existing [Little Lenny Composition Pilot](https://github.com/TrentBest/StoryBuilder/blob/development/docs/LENNY_COMPOSITION_PILOT.md) and [Ecosystem Narrative Charter](https://github.com/TrentBest/StoryBuilder/blob/development/docs/ECOSYSTEM_NARRATIVE_CHARTER.md). StoryBuilder should confirm the minimum authored introduction/threshold records and identify the first frozen, author-approved edition contract. Experiences should consume a validated public artifact by stable identity/hash when that contract exists, without linking to a mutable workspace or adding StoryBuilder as a browser runtime dependency. The Experience-level immutable identity and deterministic artifact-hash contract is tracked separately in [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74); the source manuscript's Git blob SHA is provenance only and must not be treated as the published Experience identity.
