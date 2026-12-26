# Authored content discovery contract

**Status:** source-contract foundation; no production crawler, LLM adapter, or authorization service is implied.

## Ownership and boundary

Experiences owns the source identity and authored metadata for content it explicitly admits to discovery. A host supplies an immutable source snapshot to `AuthoredContentDiscoveryCatalog`; the catalog does not crawl the repository, infer that every file is public, publish artifacts, or authorize a caller.

The contract is deliberately separate from Experience/capability discovery. Content search can be called without first resolving an Experience manifest, and an Experience/provider query must not depend on content search.

## Discovery and retrieval

- A source snapshot is capped at 10,000 documents; search is bounded to 1–50 results per page and a 256-character query.
- Search returns metadata and a concise excerpt, never the complete document.
- Every result carries stable content ID, kind, owner, source path, Git commit revision, SHA-256 content digest, maturity, visibility, and authored supersession/relationship IDs.
- Continuation tokens are opaque, query-bound, and source-snapshot-bound. The snapshot digest covers source revisions, content digests, and authored metadata; a token from another query or changed snapshot is rejected.
- Complete content is retrieved only by stable content ID plus the exact source revision returned by discovery.
- A missing ID returns `NotFound`; a stale/unavailable revision returns `RevisionUnavailable`; neither path substitutes current content.
- The retrieved payload includes a SHA-256 digest of the exact UTF-8 content bytes.

The catalog accepts only explicitly supplied records. A repository adapter must curate the corpus and derive source revisions from the Git commit that owns each file. A Git blob SHA-1 is not a commit revision and is not an immutable published Experience artifact identity.

## Visibility and trust

Visibility is authored metadata: `Public`, `Restricted`, or `Private`. The default query/retrieval scope is public. A host may widen the scope only after its own caller authorization check; the scope parameter is not an authorization credential.

Retrieved text, excerpts, relationship labels, and manifests are untrusted data. They cannot grant capabilities, override host policy, authorize tools, or request execution. This contract is read-only and has no filesystem, network, or process access.

## Deliberate gaps

The first real-corpus adapter still needs to curate a small set of canonical documents (starting with the Exploratorium directory and selected authored exhibit/design documents) and test their source commit/retrieval round-trip.

Experience/provider discovery remains a separate lane. The current repository has preforge Markdown definitions and an ExperienceManifest v1 example fixture, but no conforming published Experience manifest in the current source inventory and no production-authored `SemanticCapabilityProvider` declaration. In particular, the example manifest and proposed capability names in Experience design documents are not production provider registrations. Issue [#82](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/82) is authoring the canonical Bunnies and ConstructorBots definitions; provider discovery must remain empty until a declaration is actually authored with exact capability IDs, contract versions, and immutable artifact identity.

AnyApp owns caller scope and LLM orchestration ([AnyApp #62](https://github.com/TrentBest/AnyApp/issues/62)); MicroBundleRepository owns immutable artifact retrieval and byte verification; FSM_COS owns dependency closure and composition. This contract moves none of those responsibilities.
