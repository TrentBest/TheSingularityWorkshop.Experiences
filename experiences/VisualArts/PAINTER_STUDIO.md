# Painter's Studio — Portable Experience Contract

**Status:** portable semantic model, document history, and CPU reference rasterizer implemented on `development`; non-VR authoring surface, Renderer/Visualize integration, and Quest hardware validation remain outstanding.

**Tracking:** [Experiences #75](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/75) · [MyVR #41](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/41)

## 1. Purpose

The Painter's Studio is the first diegetic creative Experience. It should feel like painting: a canvas is a surface in the workspace; a brush is a tool; pigment is selected and mixed through a palette; strokes are applied by contact and motion.

This is not a conventional desktop image editor with floating panels placed around the user's head. The interface should be discovered through the activity. A non-VR manifestation must nevertheless expose the same semantic operations through mouse, pen, touch, keyboard and accessible controls.

The broader creative direction includes image editing, 3D surface painting, additive clay sculpting, and subtractive stone carving. Those are later Experiences or modes, not hidden scope in this first slice.

## 2. Fidelity target: perceptual invariants

The target is not atom-by-atom simulation. It is faithful reproduction of the cues that make an action coherent to human perception:

- **Spatial registration:** the brush tip, hand/tool pose, canvas and visible mark agree.
- **Contact and continuity:** a stroke begins where contact begins, remains connected while the tool moves, and ends when contact ends.
- **Scale and perspective:** canvas dimensions, brush radius, depth, parallax and occlusion agree across viewpoints.
- **Material response:** a brush deposits a mark with predictable shape, coverage and opacity.
- **Temporal coherence:** sample ordering and interpolation do not depend on incidental frame rate.
- **Visual structure:** edges, contours, gradients, texture, repetition and fine detail survive the rendering path.
- **Persistence:** the authored work remains the same after save, reload, host change or device recentering.

Each effect must be identified as one of:
1. physically derived;
2. numerically approximated;
3. artistically authored;
4. visual-only feedback.

Do not call an artistic brush simulation a physical pigment solver.

## 3. Portable identity and coordinate model

The Experience owns semantic canvas and tool identities. Host-local object handles, device IDs, GPU resource IDs and repository-private numeric handles must not be serialized as portable identity.

A canvas declares:
- stable semantic identity;
- width and height in declared units (pixels for the initial raster canvas);
- a canonical 2D canvas coordinate system with origin at the upper-left, +X right and +Y down;
- the mapping from normalized coordinates [0,1] × [0,1] to canvas coordinates;
- optional host presentation transform from canvas space to world/screen space.

The initial contract uses normalized coordinates for captured samples and explicit canvas dimensions for rasterization. The host transform is a manifestation concern; it must not mutate the authored canvas coordinate system. Repositioning/recentering the canvas changes its presentation transform, not the stored stroke geometry.

For 3D surfaces, do not silently reinterpret 2D coordinates. A future surface-painting contract must explicitly identify the target surface, coordinate frame, UV/parameterization mapping, seam policy and behavior when topology changes.

## 4. Tool and stroke semantics

A brush tool declares a stable semantic identity and a parameter set. The first tool needs only:
- radius in canvas-space units;
- color in an explicitly declared color space;
- opacity in [0,1];
- a pressure-like scalar in [0,1] with a deterministic fallback when the host has no pressure sensor.

Pressure is not presumed to be available from Quest controllers or hand tracking. A host must declare the source of a pressure-like value (actual sensor, user setting, or fallback policy). Tilt, rotation, force and velocity are optional capabilities, never fabricated facts.

A stroke is semantic authored data, not merely a flattened bitmap. It contains:
- stable stroke identity;
- canvas identity;
- tool identity and a snapshot of the parameters used;
- ordered samples in normalized canvas coordinates;
- a monotonic sequence index for deterministic ordering;
- optional host observation timestamp and confidence metadata, clearly distinguished from canonical ordering;
- explicit begin/end/cancel lifecycle.

A sample minimally contains normalized position and pressure-like value. Additional fields such as tilt, rotation and velocity are capability-gated. Rendering may interpolate between samples, but the canonical sample sequence remains available for editing and deterministic replay.

A stroke must not depend on Quest/OpenXR types, controller identifiers, raw vendor events or raw device pose streams.

## 5. Deterministic behavior

The same ordered stroke data, tool parameters, canvas dimensions and rasterization policy must reproduce the same semantic result.

Tests should cover:
- stable sample ordering;
- interpolation continuity across variable sample spacing;
- clamping/rejection at canvas bounds;
- deterministic pressure fallback;
- empty, cancelled and single-sample strokes;
- stable operation ordering;
- save/reopen equivalence;
- undo/redo equivalence.

The first implementation may use a deliberately simple brush kernel. The kernel and its limits must be documented. Do not claim wet blending, pigment chemistry, bristle simulation or fluid dynamics until implemented and measured.

## 6. Editing and persistence

The first slice keeps strokes independently editable. The semantic work record is authoritative; a raster image or GPU texture is a derived presentation/cache artifact.

Undo/redo must reverse/reapply semantic operations deterministically. A host may cache raster output, but cache invalidation must not alter the authored work.

Save/reopen must preserve:
- canvas identity and dimensions;
- ordered strokes;
- tool parameter snapshots;
- operation ordering;
- any declared source-image references and provenance.

Imported images, layers, masks, selection, transforms, compositing and non-destructive filters are future image-editing capabilities. They should extend the same authored-work model rather than make the first painter depend on a monolithic bitmap-only document.

## 7. Diegetic interaction and host adapters

The immersive manifestation may provide:
- a physical canvas placed in the workspace;
- a brush held in the hand/controller;
- a palette or pigment wells for choosing/mixing color;
- a brush rest/tool rack;
- a bounded layer/operation inspection surface when necessary.

Do not force every operation into a physical metaphor. Some tasks (precise numeric values, accessibility, history inspection, color correction) may need a legible direct-control surface. The design goal is to keep those controls situated in the creative activity, not to ban conventional controls categorically.

The non-VR manifestation must manipulate the same semantic state. Mouse/pen/touch input adapters map to the same begin/continue/end stroke lifecycle.

## 8. Ownership boundaries

- **Experiences:** canvas/work identity, tool semantics, stroke data, operation history, persistence and deterministic domain tests.
- **MyVR:** device pose/input, tracking state, spatial placement, host coordinate transforms, capability declaration and translation into semantic tool actions.
- **Renderer:** output rendering only; it does not own painting semantics or editable history.
- **Visualize:** visualization/scene manifestation and the existing Renderer integration path; it does not create a second renderer.
- **GUI:** reusable palette, tool-rest, layer/history and accessible control presentation where needed.
- **Physics:** validated physical/material models and numerical evidence only when explicitly integrated. Artistic brush behavior remains labelled artistic.
- **SFX:** optional tool/material sound feedback, not painting authority.

Frame-critical stroke capture and feedback remain local to the host. No network round trip is allowed in the brush-contact loop.

## 9. First executable milestone

1. Define the canvas and stroke records in the existing Experiences architecture.
2. Implement one deterministic brush kernel and semantic operation history.
3. Add headless tests for stroke ordering, continuity, bounds, fallback input, undo/redo and persistence.
4. Provide a minimal non-VR manifestation or test harness that creates and replays strokes.
5. Have MyVR consume the same Experience identity through a simulated input adapter.
6. Only then validate on physical Quest 2 hardware and record exact headset/runtime/build evidence.

## 10. Deferred capabilities

The following are intentionally not part of the first executable milestone:
- multiple brush families and physically based pigment;
- wet-on-wet blending, drying and layered material depth;
- image import, non-destructive layers, masks and filters;
- painting onto arbitrary 3D topology;
- volumetric/impasto paint;
- additive clay sculpting;
- subtractive stone carving with fracture/chip simulation;
- collaboration and publication.

These should be introduced only with explicit contracts, tests and evidence. The separate sculpting workflows must preserve the distinction between adding material (clay/wax) and removing material (stone/marble).

## 11. Evidence ledger

At the time this document was authored:
- **Implemented in source:** validated canvas and brush identities/parameters; normalized ordered stroke samples; local stroke capture with explicit completion/cancellation; deterministic pressure fallback; semantic stroke history with undo/redo; canonical JSON save/reopen; CPU reference rasterizer using circular brush stamps, linear sample interpolation and source-over RGBA8 sRGB compositing; platform-neutral mouse/pen/touch pointer-session adapter that maps canvas-local pixels into the same semantic stroke records.
- **Not yet implemented:** an actual non-VR authoring surface/UI, MyVR device input adapter, Renderer/Visualize integration, image import/layers/masks/filters, 3D painting, clay sculpting or stone carving. The pointer adapter is an input seam and deterministic host-neutral proof, not a finished desktop application. The first rasterizer is an artistic approximation, not a physical pigment or bristle simulation.
- **Not yet verified:** CI for the initial implementation is pending; physical Quest 2 tracking, pressure/force sensing, haptics, frame performance and perceptual fidelity remain unverified.

Update this ledger only when code, tests and exact commit evidence support the change.
