# StoryBuilder Experience projection adapter

**Contract version:** 1  
**Owner:** Experiences  
**Input:** `storybuilder.experience-projection.v1`  
**Output:** the existing Experiences `ExperienceManifest` plus separately retained StoryBuilder provenance.

## Why this is an adapter

StoryBuilder's projection is an authored-content declaration. It carries a workspace ID, Experience ID and revision ID, medium/host/output-profile declarations, ordered typed content references, and exact child Experience revision links.

Experiences `ExperienceManifest` v1 is a different contract: a stable numeric Experience identity, key/version/title, immutable artifact roots, and semantic requirements. It is the canonical declaration used by the portable Experiences path. The two schemas are not interchangeable, and this adapter does not add StoryBuilder fields to the manifest schema.

## Resolution rule

The caller supplies an explicit catalog of `StoryBuilderExperienceBinding` records. Each binding associates one exact pair of StoryBuilder `(ExperienceId, RevisionId)` values with one validated canonical Experiences `ExperienceManifest`.

The resolver:

1. Validates the projection schema and required source identities.
2. Resolves the root Experience by exact identity **and** revision.
3. Resolves every child reference by exact identity **and** revision.
4. Rejects missing or duplicate bindings. It never falls back to the latest revision, key-only lookup, title matching, or a partially matching identity.
5. Returns the root canonical manifest unchanged, resolved child declarations, and a separate provenance record preserving workspace/Experience/revision IDs, medium/host/output profile, ordered typed content references, and ordered child links.

## Ownership and safety boundaries

- StoryBuilder remains the authority for authored workspace records, narrative content, typed content references, and authored revision lineage.
- Experiences remains the authority for canonical Experience IDs, keys, versions, artifact roots, and semantic requirements.
- The binding catalog is the explicit bridge between those two identity systems. This first slice does not invent an implicit GUID-to-numeric-ID conversion or repository lookup policy.
- Typed StoryBuilder content references remain provenance. They are not MicroBundle roots and are not copied into the canonical manifest.
- Child Experiences remain separately resolved canonical declarations; they are not flattened into the parent's artifact list.
- Manifest-declared semantic requirements are carried as authored requirements. The adapter does not select providers, grant capabilities, verify artifacts, or authorize a host.
- AnyApp/WebApp/MyVR/ServerApp/ConsoleApp continue to consume the canonical Experiences contract through their existing host-specific path. The projection itself is never passed to `ExperienceManifest.Parse` or FSM_COS runtime-manifest parsing.
- No repository I/O, MicroBundle retrieval, FSM_COS materialization, renderer work, or host activation occurs here.

## Current implementation scope

The pure resolver and focused tests live in the dependency-free Experiences Contracts project. The input DTO mirrors only the published StoryBuilder projection v1 fields; it does not introduce a StoryBuilder project/package dependency into the Experiences contracts assembly.

This establishes deterministic in-memory mapping and fail-closed identity resolution. A repository-backed binding catalog, typed content target revision lookup, publication signing/trust, artifact closure, and consuming AnyApp/WebApp/MyVR activation remain separate follow-on proofs.
