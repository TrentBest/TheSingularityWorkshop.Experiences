# Elemental Weaving Academy — Renderer / Visualize integration

This Experience-owned integration maps the immutable `AcademyPresentationSnapshot` into the existing Renderer frame contract and Visualize resource catalog. The domain assembly remains host-neutral and has no Renderer or Visualize dependency.

## Ownership

- Experiences owns cast state, spell progression, rune/thread identities, perception policy, source revisions, and coordinate-frame identity.
- The host supplies the `RenderView`; this adapter does not invent camera pose or observer position.
- The adapter preserves source ID/revision/revision token, observer ID/revision, coordinate frame, and metre units on the Renderer frame.
- Visualize owns geometry/material resource realization and backend execution.
- No tracked hand pose is synthesized. Thread progress is rendered as two abstract connection-path portions between the authoritative rune anchor and manifestation center; these are not controller or hand positions.
- Hidden runes, threads, and sphere are omitted from draw commands according to the observer-filtered snapshot. The adapter never changes domain state.

## Current scope

The first deterministic scene includes the casting plane, visible rune anchors, progress ribbons for visible thread contributions, and the visible manifestation sphere. The current snapshot does not contain spatial hand-guide anchor positions, so this adapter deliberately does not fabricate the two hand-guide anchors. A later snapshot schema can add source-owned guide anchors when the domain/host contract has real coordinates to publish.

The frame uses stable semantic-derived entity IDs and deterministic command ordering. Geometry and material IDs are presentation resources owned by this integration's explicit catalog, not by the spell domain.

## Build

The integration is source-linked, following the existing Capsule Clinic integration pattern. Set `WorkshopVisualizeRoot` to a Visualize checkout containing its Renderer adapter; that checkout must also have the sibling Renderer and GUI source checkouts at the paths expected by the adapter.

This project is a CPU-side frame/resource mapping test. It does not claim Vulkan, physical GPU, WebGPU, AnyApp, WebApp, or MyVR presentation. Those remain separate execution and host-readiness gates.
