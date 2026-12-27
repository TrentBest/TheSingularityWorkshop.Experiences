# Model Railway graph-route centrelines

`compileTrackGraphRouteCenterline(layout, graphRoute, geometryBindings, options)` is the geometry boundary between the revisioned track graph and a future Physics path adapter.

## Why geometry is explicit

Track connector topology answers which piece follows which piece. It does not describe the curve, easement, grade, or vertical profile between connectors. The compiler therefore requires authored local-space geometry for each traversed placement instead of drawing a straight chord between ports.

A geometry binding has this shape:

```js
{
  placementId: "mainline-curve-01",
  routes: [
    {
      fromPortId: "entry",
      toPortId: "exit",
      points: [
        { x: 0, y: 0, z: 0 },
        { x: 0.12, y: 0, z: 0.04 },
        { x: 0.25, y: 0, z: 0.16 }
      ]
    }
  ]
}
```

A turnout supplies a separate authored path for each traversable port pair. The compiler reverses a path when the graph route enters through its declared destination port. Points are transformed by the placement's rotation and translation.

## Validation

The compiler rejects:
- a graph route from another layout revision;
- an invalid physical layout or an edge that does not match its connector graph;
- missing route geometry or unknown connector IDs;
- local centreline endpoints that do not coincide with their connector ports;
- adjacent world-space paths that do not meet;
- malformed/non-finite points, duplicate placement bindings, or discontinuous graph steps.

The default endpoint tolerance is 2 mm in model-space metres and can be overridden with a finite positive `endpointToleranceMetres`.

## Output and current limitation

The result uses schema `singularity.model-railway-track-graph-centerline.v1`. It includes world-space `points`, per-piece segment ranges, layout revision, train identity, and the terminal destination connector.

A zero-step graph route is not a traversable path and is rejected rather than emitting an empty centreline. Route planning may still use a zero-step result to represent an already-reached destination; it must not be promoted into a Physics path.

The output is intentionally `closed: false`. It ends at the destination connector and is not looped back to its start. The existing browser Physics controller currently consumes a closed centreline and wraps rendered vehicle poses, so this compiler output must **not** be passed to that controller yet. The next integration must add open-route Physics semantics, safe end-of-track braking, and occupancy/reservation release only after the complete consist clears each protected turnout.
