# Authored content discovery contract

**Status:** bounded source contract and curated, revision-pinned source adapter; no production crawler, live LLM adapter, or authorization service is implied.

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

The catalog accepts only explicitly supplied records. A repository adapter must curate the corpus and derive source revisions from Git commits. A Git blob SHA-1 is not a commit revision and is not an immutable published Experience artifact identity.

## Curated Exploratorium source

`CuratedAuthoredContentSource.CreateExploratorium(commit)` explicitly admits four source documents:

- `experiences/EXPERIENCE_DIRECTORY.md`
- `experiences/SingularityExploratorium/README.md`
- `experiences/DominoStudio/README.md`
- `experiences/MarbleRun/README.md`

Each entry has an authored stable content ID, title, content kind, owning domain, Experience key, maturity, and public visibility. The factory pins all four documents to the exact repository commit supplied by the host, making one coherent source snapshot. This is a snapshot revision, not a claim that the supplied commit is the last commit that touched every individual file.

`IAuthoredContentRevisionReader` is the host boundary for reading one repository-relative path at one exact commit. `LoadAsync` requests each curated path at its declared revision, derives a bounded excerpt from the returned content, and builds the catalog only after every source file is available. If any exact-revision read is unavailable, the entire load fails with `AuthoredContentSourceRevisionUnavailableException`; it does not fall forward to the current branch or silently publish a partial corpus.

The Experiences adapter has no network or filesystem implementation. AnyApp now supplies the host-side `GitHubRawAuthoredContentRevisionReader`, which implements `IAuthoredContentRevisionReader` for this public repository at exact commit SHAs. It validates repository-relative paths, streams at most 1 MiB, rejects invalid UTF-8, and propagates HTTP failures/cancellation. AnyApp's tests use deterministic HTTP fixtures to prove the curated four-path source → bounded query → exact-revision retrieval round-trip; this is not a live production endpoint or LLM tool. See [AnyApp's host adapter guide](https://github.com/TrentBest/AnyApp/blob/development/docs/AUTHORED_CONTENT_DISCOVERY.md).

## Visibility and trust

Visibility is authored metadata: `Public`, `Restricted`, or `Private`. The default query/retrieval scope is public. A host may widen the scope only after its own caller authorization check; the scope parameter is not an authorization credential.

Retrieved text, excerpts, relationship labels, and manifests are untrusted data. They cannot grant capabilities, override host policy, authorize tools, or request execution. This contract is read-only and has no filesystem, network, or process access.

## Deliberate gaps

The curated source adapter is an explicit starting corpus, not a repository-wide crawler or GitHub client. AnyApp's current reader is limited to this public repository, and the caller must supply the exact commit from the intended source snapshot; it does not resolve private content or choose a moving branch. Per-file last-touch revision discovery, additional authored sources, and any richer provenance relationships should be added only when the owning source provides that evidence.

Experience/provider discovery remains a separate lane. The current repository has preforge Markdown definitions and an ExperienceManifest v1 example fixture, but no conforming published Experience manifest in the current source inventory and no production-authored `SemanticCapabilityProvider` declaration. In particular, the example manifest and proposed capability names in Experience design documents are not production provider registrations. Issue [#82](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/82) is authoring the canonical Bunnies and ConstructorBots definitions; provider discovery must remain empty until a declaration is actually authored with exact capability IDs, contract versions, and immutable artifact identity.

AnyApp owns caller scope and LLM orchestration ([AnyApp #62](https://github.com/TrentBest/AnyApp/issues/62)); MicroBundleRepository owns immutable artifact retrieval and byte verification; FSM_COS owns dependency closure and composition. This contract moves none of those responsibilities.
