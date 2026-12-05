![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# Workshop Showcase Experience

This folder is the Experience-owned source for the Workshop showcase.

The WebPage host must eventually select this Experience by immutable identity/version and load its manifest and content through the configured Experience/MicroBundle repository boundary. The host must not copy these definitions into compiled page components.

## Ownership

- This Experience owns its identity, startup/running selection, required capability roots, showcase content, and visitor journey declarations.
- The WebPage/WebApp host owns browser lifecycle, environment capabilities, navigation transport, manifest selection, and presentation adapters.
- FSM_COS owns dependency closure and composition.
- FSM_API owns state-machine semantics.
- GUI.SVG and the appropriate renderer/presentation package own visual representation.

## Current status

The manifest, complete six-entry demonstration catalog, and current progressive-discovery journey are repository-owned. This is not proof of runtime artifact resolution: WebPage still uses its compiled navigation progression and legacy host manifest. The Showcase's published identity remains deliberately unresolved.

Do not reserve a numeric Experience ID as a substitute for an immutable published identity. The general schema-v1 `ExperienceManifest` requires a non-zero `ExperienceId`, while the portable artifact identity is the ontology string + exact version + SHA-256 of the published bytes. The role of `ExperienceId` / `ExperienceKey`, the Experience package byte boundary, and the relationship to repository-local numeric retrieval addresses must be reconciled under [immutable Experience identity #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74). First decide under [Workshop Experience publisher authority #77](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/77) whether this Showcase is the canonical post-Moniker Workshop destination or a capability showcase within it.

The current WebPage host still loads its legacy host manifest from its own static assets and uses a compiled MicroBundle catalog. Do not describe the Experience as runtime-loaded until the host fetches the approved Experience artifact through the repository boundary and demonstrates switching between two valid manifests without recompilation.

## Next migration steps

1. Resolve whether WorkshopShowcase is the canonical Workshop destination or a capability showcase within it; preserve the distinct Experience 0 / Moniker → Workshop Experience visitor sequence.
2. Define the immutable published Experience package: included files (manifest, demonstrations, journeys, assets), deterministic path ordering, encoding/newline rules, provenance inclusion/exclusion, and the external ontology + exact version + SHA-256 identity.
3. Reconcile `ExperienceId` and `ExperienceKey` with the schema-v1 contract and repository-local retrieval addresses. Do not assign an ID or claim a digest until those boundaries are explicit.
4. Publish the approved Experience manifest and content as immutable, versioned artifacts through the Experience/MicroBundle repository path only after the identity contract and Workshop admission authority are implemented.
5. Update WebPage to choose an approved Experience identity/version, resolve the manifest, validate all references, and compose a candidate with FSM_COS.
6. Activate only after successful resolution/composition; retain the previous active Experience on failure.
7. Prove reset, switch, and reload against two configurations on the same host build.
8. Remove duplicated content and behavior from WebPage only after the replacement is exercised by tests and a visitor journey.

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>
