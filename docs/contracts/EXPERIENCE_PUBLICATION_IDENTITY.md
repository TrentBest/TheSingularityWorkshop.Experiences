# Immutable Experience publication identity — design proposal

**Status: proposal for cross-repository review; not a normative v1 contract.**

This document separates the identity layers that are already present from the missing published-Experience boundary. It is deliberately not an implementation claim, publication pointer, identity reservation, or authorization decision.

## 1. Identity layers

| Layer | Existing or proposed value | Authority |
|---|---|---|
| Manifest wire contract | schemaVersion | Experiences contract |
| Logical authored Experience | experienceId, experienceKey, authored version | Experiences catalog/authoring |
| Published Experience artifact | Proposed external tuple: canonical Experience ontology, immutable artifact version, SHA-256 | Experiences publication boundary |
| Dependency MicroBundle | Existing ontology string + exact version + SHA-256 in each artifacts[] entry | MicroBundleRepository |
| Source provenance | Git repository/revision/blob and authored source references | Source-owning repository |
| Repository retrieval address | Repository-private numeric address | MicroBundleRepository |
| Runtime slot | Platform/FSM_COS-local slot | Runtime/platform |

The numeric experienceId is currently required by schema v1, but it is not a MicroBundle handle, a Repository address, or an FSM_COS slot. The existing ArtifactIdentity.BundleId property is the portable ontology string despite its historical name; it is not a numeric ID.

The Experience-level published identity must not be inserted into the manifest bytes it hashes. The immutable tuple belongs outside the payload as an address/pointer to those bytes. This avoids self-reference.

## 2. Candidate payload model

**Proposal:** publish a deterministic Experience package index and its referenced content as an immutable content tree, rather than treating a ZIP file's incidental metadata as identity.

The package index would contain:
- the validated schema-v1 ExperienceManifest;
- a complete, explicit inventory of Experience-owned content files;
- each file's canonical relative path, byte length, and SHA-256;
- references to dependency MicroBundles using their existing portable ontology/version/SHA-256 identities.

The package inventory is the authority for which bytes belong to the Experience. Dependency MicroBundle payloads remain separately addressed artifacts; they are not silently copied into this package or collapsed to one root digest.

### Candidate package digest

After the package file set is agreed, calculate the Experience package SHA-256 over a domain-separated, deterministic record stream:

1. A fixed ASCII domain/version prefix: TSW-EXPERIENCE-PACKAGE followed by NUL and v1 followed by NUL.
2. Entries sorted by the unsigned lexicographic order of their UTF-8 path bytes.
3. For each entry: a 32-bit big-endian path-byte length, path bytes, a 64-bit big-endian content length, and the 32 raw bytes of the entry's SHA-256.
4. The entry SHA-256 is computed over the exact file bytes. No text newline conversion, BOM insertion/removal, or Unicode normalization is performed on file contents.

This binds both the canonical path and exact file bytes without depending on ZIP timestamps, compression level, entry order, or platform-specific archive metadata. The package digest is a digest of the complete inventory and its content digests, not a substitute for verifying the retrieved file bytes.

### Candidate path rules

- UTF-8, Unicode NFC, forward slash separators, relative paths only.
- Reject empty paths, leading/trailing slash, empty segments, dot, dot-dot, control characters, and duplicate paths after normalization.
- No symlinks, device nodes, or implicit directory entries.
- Case is significant; no host-filesystem case folding.
- The package index itself is included as a file entry, but does not contain its own package digest or external publication pointer.

These are proposed rules and must be frozen with independent test vectors before any digest is assigned.

## 3. Canonical manifest bytes

The current ExperienceManifest.ToCanonicalJson() sorts artifact and requirement collections and emits compact camel-case JSON. Its documentation explicitly limits that result to a repository-local deterministic form; it is not yet a cross-language cryptographic canonicalization contract.

**Proposal:** adopt RFC 8785 JSON Canonicalization Scheme (JCS) for the manifest and package index, with a strict schema-first validation step. Emit UTF-8 without BOM and without a trailing newline. Keep all manifest values within the schema's interoperable JSON domain; in particular, the current unsigned 64-bit experienceId requires an explicit cross-language representation decision because JavaScript numbers cannot exactly represent every ulong.

No consumer should hash the current ToCanonicalJson() output as a portable published identity until this is resolved and independently tested.

## 4. Provenance and authority are separate

The package digest must not be derived from or replaced by:
- a Git commit SHA or Git blob SHA;
- a Pages artifact/deployment identifier;
- a MicroBundle dependency's SHA-256;
- a Repository-local numeric address;
- an FSM_COS runtime slot;
- a mutable catalogue pointer.

Git provenance belongs in review/evidence metadata. Parent-Workshop admission and publisher authorization belong to Experiences #77; a valid digest or successful load does not grant publication authority.

A mutable catalogue pointer may move only as a distinct publication action to an already-existing immutable tuple. Pointer movement must never mint or rewrite artifact identity.

## 5. Decisions required before implementation

1. Confirm the canonical ontology namespace and version policy for a published Experience artifact; do not infer it from experienceKey without a registry rule.
2. Enumerate the exact package file set: manifest, StoryBuilder projections/composition documents, authored media/assets, and any other Experience-owned content. Explicitly state what is external and separately pinned.
3. Decide whether JCS is the canonical JSON standard and resolve the full-range ulong experienceId interoperability issue (for example, a schema-v2 decimal-string migration versus a constrained numeric range).
4. Freeze the package record framing and path rules with byte-level test vectors in at least two independent implementations.
5. Define the immutable pointer lookup and evidence binding to the exact tuple. Keep published distinct from integrity-verified, composition-verified, and execution-proven.

## 6. Current implementation status

- Schema-v1 manifest parsing, validation, and repository-local deterministic JSON exist.
- Dependency MicroBundle roots already carry portable ontology/version/SHA-256 identities.
- Experiences has a repository integration that resolves a complete dependency closure and returns Repository-verified bytes without exposing Repository-local numeric addresses.
- The published Experience package inventory, cross-language canonical bytes, Experience-level digest, and immutable publication pointer are not implemented.
- No Experience identity, package digest, or publication pointer is assigned by this proposal.

Related work: [#74 immutable Experience identity](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74), [#55 runtime binding](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/55), and [#77 parent-ecosystem publication authority](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/77).
