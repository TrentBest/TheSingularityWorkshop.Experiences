# Experience publication

Forge and Moniker are host-independent MicroBundles. Their build outputs are ordinary .NET assemblies containing the public parameterless IMicroBundle implementation.

## Artifact boundary

```text
Experience project
      |
      | dotnet build
      v
   *.dll
      |
      | SHA-256
      v
MicroBundleArtifact
  BundleId
  Version
  ContentHash
  Content = DLL bytes
      |
      v
MicroBundleRepository
      |
      v
AnyApp / another composition host
      |
      | materialize
      v
IMicroBundle
      |
      v
FSM_COS
```

The repository does not understand .NET assemblies. It stores and verifies opaque bytes. The composition host decides how those bytes become an executable MicroBundle.

There is deliberately no second binary envelope around the DLL. Bundle identity and immutable content identity already belong to the repository artifact address.

## Experience manifest responsibility

An Experience manifest identifies every artifact required by its published composition closure:

- Bundle ID
- immutable artifact version
- SHA-256 content hash
- optional MicroBundle configuration

This keeps dependency discovery and arbitration on the composition side. The repository remains delivery/storage infrastructure.

## Current build outputs

The CI build stages each Experience assembly alongside its NuGet package. The staged DLL is the candidate repository artifact; publication to a repository is a separate delivery action.

This distinction is intentional:

- **build** creates the executable MicroBundle artifact;
- **identity** records its immutable hash;
- **publication** makes that identity discoverable;
- **composition** materializes and executes it.

No host is the source of truth for Forge or Moniker.

## Experience-level publication identity

The identity of a published Experience is a separate boundary from the identities of its dependency MicroBundles. Schema v1 currently supplies logical Experience metadata (experienceId, experienceKey, and authored version) and immutable dependency roots. It does not yet define the complete published Experience package, its cross-language canonical bytes, an Experience-level SHA-256, or an immutable publication pointer.

Do not substitute a Git commit/blob SHA, Pages artifact ID, dependency-root digest, Repository-local numeric address, or FSM_COS runtime slot for that missing identity.

See the [immutable Experience publication identity proposal](contracts/EXPERIENCE_PUBLICATION_IDENTITY.md) for the candidate package model, byte framing, provenance boundaries, and decisions still required. It is a review proposal, not an active publication contract; no identity or digest is assigned.
