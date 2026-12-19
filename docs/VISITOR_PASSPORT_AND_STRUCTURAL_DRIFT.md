# Workshop Visitor Passport and Structural Drift

**Status:** v1 browser-local contract, deliberately narrower than authenticated Profiles identity or a cross-device account.

## Purpose

Structural drift is the gradual, visitor-specific manifestation of a shared Workshop journey. Each Experience remains coherent for a first-time visitor. When the same browser has visited other Experiences, destinations may reveal quiet, diegetic traces of those prior journeys: a rabbit exploring an arena touchline, a casino machine in a suitable lounge, or a familiar artifact in a workshop.

The effect should feel like the Workshop is one connected place—not like every page has been decorated with random cross-promotions.

## Canonical ownership

- **Experiences** owns this host-neutral visit/encounter vocabulary and its schema/version.
- **Each Experience** owns what counts as a meaningful visit, what it contributes, and which prior traces it is willing to manifest.
- **Destination Experience** owns whether and how a trace appears in its authored world.
- **Profiles** owns durable entity/profile, claim, relationship, and disclosure semantics when authenticated or cross-device identity is introduced. This v1 is not a Profiles identity and must not be presented as authentication.
- **StoryBuilder** owns canon, narrative intent, character/world continuity, and the rule that an incidental cameo does not become a world actor unless explicitly authored.
- **WebApp / AnyApp / MyVR** own their host-specific storage, permissions, identity synchronization, and presentation lifecycle. The static Pages implementation is a browser-local proof only.

## v1 browser-local contract

Storage key:

`singularity.workshop.visitor-passport.v1`

Shape:

```json
{
  "schema": 1,
  "enabled": true,
  "visits": {
    "singularity-bunnies": {
      "firstVisitedAt": "ISO-8601 timestamp",
      "lastVisitedAt": "ISO-8601 timestamp",
      "visitCount": 1
    }
  }
}
```

Rules:

1. Experience IDs are stable, lowercase semantic identifiers—not display titles, repository URLs, branch names, or host-local slot IDs.
2. A visit stamp contains only Experience ID and coarse visit timestamps/count. No name, email, account ID, precise location, device fingerprint, or free-form profile data.
3. v1 makes no network requests. The passport remains in the browser's local storage.
4. GitHub Pages projects published below the same `https://trentbest.github.io/` origin can share this local storage across repository paths. Custom domains, other browsers, private browsing contexts, storage partitioning, and other devices do not automatically share it.
5. The visitor can pause and clear the passport. Pausing clears recorded visits and prevents further stamps until explicitly resumed.
6. Missing, blocked, malformed, or unsupported storage means no remembered visit. Experiences must degrade gracefully and never infer a visit from a referrer, URL query, or analytics event.
7. A destination reads only the stamps it needs. It must not expose the complete passport to remote services or treat it as proof of a person's real-world identity.
8. Visit history is a hint for optional presentation—not authorization, entitlement, gameplay advantage, or a trusted security signal.

## Structural drift rules

- **Baseline first:** the Experience must remain complete and understandable when the passport is empty or disabled.
- **Quiet, diegetic, and optional:** a prior visit may add a small environmental cameo, artifact, sound, or detail. It must not interrupt core gameplay or demand attention.
- **No world-state contamination:** cameo entities are presentation-only unless their owning domain explicitly defines a real simulation actor. Arena players, staff, opponents, and other visitors do not react to a non-canonical cameo.
- **No false memory:** a rabbit cameo means only that this browser recorded a Bunnies visit. It does not mean the visitor owns a rabbit, has an account, or completed a quest.
- **Deterministic selection:** choose traces from stable Experience IDs and a deterministic seed, not a new random promotional pop-up on each refresh.
- **Bounded manifestation:** cap the number and update cost of drift elements; they must not degrade the base Experience.
- **Provenance:** each trace identifies its source Experience and authored manifestation rule so it can be inspected and disabled.
- **No forced crossover:** the destination can decide that a source is irrelevant, incompatible, or not yet authored.

## API

The shared browser script publishes `window.WorkshopPassport`:

- `recordVisit(experienceId)`
- `hasVisited(experienceId)`
- `getSnapshot()`
- `setEnabled(enabled, clearWhenPausing = true)`
- `clear()`

The canonical script is published at:

`/TheSingularityWorkshop.Experiences/shared/workshop-passport.js`

It is loaded by consumers from the same GitHub Pages origin. The API is convenience code; the schema and behavioral rules above remain authoritative.

## First vertical slice

1. Bunnies records `singularity-bunnies` when the field station opens and gives the visitor a visible pause/clear control.
2. The destination Experience reads the Bunnies stamp and introduces a subtle, presentation-only rabbit cameo.
3. A first-time visitor or a visitor with memory paused sees the unmodified baseline destination.
4. Browser tests verify empty, recorded, paused, cleared, and resumed states, plus the fact that no visitor passport is transmitted to a server.
5. The next step is to replace browser-local persistence with a Profiles-backed, explicitly consented cross-device representation only when the host and identity contracts are ready.

## Non-goals

This is not a universal tracking cookie, ad identifier, authenticated profile, social graph, analytics pipeline, server-side visitor history, or new Experience manifest. It does not alter manifest v1, NuGet packages, or any domain simulation.
