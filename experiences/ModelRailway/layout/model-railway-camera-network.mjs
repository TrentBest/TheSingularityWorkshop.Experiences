const finite = Number.isFinite;
const nonEmpty = value => typeof value === "string" && value.trim().length > 0;
const freeze = value => {
  if (value && typeof value === "object" && !Object.isFrozen(value)) {
    Object.values(value).forEach(freeze);
    Object.freeze(value);
  }
  return value;
};
const vector3 = value => value && [value.x, value.y, value.z].every(finite);

export function validateRailwayCameraNetwork(network) {
  const errors = [];
  if (!network || network.schema !== "singularity.model-railway-camera-network.v1") {
    return { valid: false, errors: [{ path: "$.schema", message: "Unsupported camera-network schema." }] };
  }
  const cameras = Array.isArray(network.cameras) ? network.cameras : [];
  const displays = Array.isArray(network.displays) ? network.displays : [];
  const groups = Array.isArray(network.groups) ? network.groups : [];
  const cameraIds = new Set();
  const displayIds = new Set();
  const groupIds = new Set();
  for (const [index, camera] of cameras.entries()) {
    const path = `$.cameras[${index}]`;
    if (!camera || !nonEmpty(camera.cameraId) || cameraIds.has(camera.cameraId)) errors.push({ path, message: "Camera identity must be non-empty and unique." });
    else cameraIds.add(camera.cameraId);
    if (!camera?.pose || !vector3(camera.pose.position) || !vector3(camera.pose.target)) errors.push({ path: path+".pose", message: "Camera position and target must be finite 3D vectors." });
    if (!finite(camera?.projection?.fieldOfViewDegrees) || camera.projection.fieldOfViewDegrees <= 1 || camera.projection.fieldOfViewDegrees >= 179) errors.push({ path: path+".projection", message: "Camera field of view must be between 1 and 179 degrees." });
    if (!finite(camera?.capture?.intervalFrames) || camera.capture.intervalFrames < 1 || !Number.isSafeInteger(camera.capture.intervalFrames)) errors.push({ path: path+".capture", message: "Capture interval must be a positive frame count." });
  }
  for (const [index, display] of displays.entries()) {
    const path = `$.displays[${index}]`;
    if (!display || !nonEmpty(display.displayId) || displayIds.has(display.displayId)) errors.push({ path, message: "Display identity must be non-empty and unique." });
    else displayIds.add(display.displayId);
    if (!display?.pose || !vector3(display.pose.position) || !vector3(display.pose.normal)) errors.push({ path: path+".pose", message: "Display position and surface normal must be finite 3D vectors." });
    if (!display?.size || !finite(display.size.widthMetres) || display.size.widthMetres <= 0 || !finite(display.size.heightMetres) || display.size.heightMetres <= 0) errors.push({ path: path+".size", message: "Display dimensions must be positive finite metres." });
    if (!["single","sequence","grid"].includes(display?.mode)) errors.push({ path: path+".mode", message: "Display mode must be single, sequence, or grid." });
    if (!Array.isArray(display?.feeds) || display.feeds.length < 1) errors.push({ path: path+".feeds", message: "A display requires at least one camera feed." });
    else {
      if (display.mode === "single" && display.feeds.length !== 1) errors.push({ path: path+".feeds", message: "Single mode requires exactly one feed." });
      if (display.mode === "sequence" && display.feeds.length < 2) errors.push({ path: path+".feeds", message: "Sequence mode requires at least two feeds." });
      if (display.mode === "grid" && display.feeds.length > 9) errors.push({ path: path+".feeds", message: "Grid mode supports at most nine feeds." });
      const orders = new Set();
      for (const [feedIndex, feed] of display.feeds.entries()) {
        if (!feed || !cameraIds.has(feed.cameraId)) errors.push({ path: path+`.feeds[${feedIndex}]`, message: "Feed references an unknown camera." });
        if (!Number.isSafeInteger(feed?.order) || feed.order < 0 || orders.has(feed.order)) errors.push({ path: path+`.feeds[${feedIndex}].order`, message: "Feed order must be a unique non-negative integer per display." });
        else orders.add(feed.order);
      }
    }
  }
  for (const [index, group] of groups.entries()) {
    const path = `$.groups[${index}]`;
    if (!group || !nonEmpty(group.groupId) || groupIds.has(group.groupId)) errors.push({ path, message: "Display-group identity must be non-empty and unique." });
    else groupIds.add(group.groupId);
    if (!Array.isArray(group?.displayIds) || group.displayIds.length < 2 || new Set(group.displayIds).size !== group.displayIds.length || group.displayIds.some(id => !displayIds.has(id))) errors.push({ path: path+".displayIds", message: "A group needs at least two distinct existing displays." });
    if (!["shared-sequence","synchronized-selection"].includes(group?.policy)) errors.push({ path: path+".policy", message: "Unsupported display synchronization policy." });
    if (["shared-sequence","synchronized-selection"].includes(group?.policy) && Array.isArray(group?.displayIds) && group.displayIds.every(id => displayIds.has(id))) {
      const members = group.displayIds.map(id => displays.find(display => display.displayId === id));
      const signatures = members.map(display => (Array.isArray(display?.feeds) ? [...display.feeds].sort((a,b) => a.order-b.order) : []).map(feed => `${feed.triggerZoneId ?? ""}|${feed.triggerKind ?? "enter"}`));
      const first = JSON.stringify(signatures[0] ?? []);
      if (members.some(display => !Array.isArray(display?.feeds) || JSON.stringify(display.feeds.slice().sort((a,b) => a.order-b.order).map(feed => `${feed.triggerZoneId ?? ""}|${feed.triggerKind ?? "enter"}`)) !== first)) {
        errors.push({ path: path+".displayIds", message: "Synchronized displays must expose the same ordered trigger sequence." });
      }
      if (group.policy === "shared-sequence" && members.some(display => display?.mode !== "sequence")) {
        errors.push({ path: path+".policy", message: "Shared-sequence groups require every member display to use sequence mode." });
      }
    }
  }
  return { valid: errors.length === 0, errors };
}

export function createRailwayCameraNetwork(input) {
  const initialValidation = validateRailwayCameraNetwork(input);
  if (!initialValidation.valid) throw new RangeError(initialValidation.errors.map(error => error.message).join(" "));
  const network = {
    schema: "singularity.model-railway-camera-network.v1",
    revision: input?.revision ?? 1,
    cameras: (input?.cameras ?? []).map(camera => ({ ...camera, pose: { position: { ...camera.pose.position }, target: { ...camera.pose.target } }, projection: { ...camera.projection }, capture: { ...camera.capture } })),
    displays: (input?.displays ?? []).map(display => ({ ...display, pose: { position: { ...display.pose.position }, normal: { ...display.pose.normal } }, size: { ...display.size }, feeds: display.feeds.map(feed => ({ ...feed })) })),
    groups: (input?.groups ?? []).map(group => ({ ...group, displayIds: [...group.displayIds] })),
  };
  if (!Number.isSafeInteger(network.revision) || network.revision < 1) throw new RangeError("Camera-network revision must be a positive safe integer.");
  const validation = validateRailwayCameraNetwork(network);
  if (!validation.valid) throw new RangeError(validation.errors.map(error => error.message).join(" "));
  return freeze(network);
}

export function createCameraDisplayPlayback(network) {
  const validation = validateRailwayCameraNetwork(network);
  if (!validation.valid) throw new RangeError("Cannot play an invalid camera network.");
  return freeze({
    schema: "singularity.model-railway-camera-playback.v1",
    revision: network.revision,
    displays: Object.fromEntries(network.displays.map(display => [display.displayId, { activeFeedIndex: 0, lastEventId: null }])),
    groups: Object.fromEntries(network.groups.map(group => [group.groupId, { activeFeedIndex: 0, lastEventId: null }])),
  });
}

/** Applies an authored zone event in deterministic order; no wall-clock or renderer state is consulted. */
export function advanceCameraDisplayPlayback(network, playback, event) {
  if (!event || !nonEmpty(event.eventId) || !nonEmpty(event.zoneId) || !["enter","exit","reverse-enter","pause"].includes(event.kind)) throw new TypeError("A stable camera-zone event is required.");
  const nextDisplays = Object.fromEntries(Object.entries(playback.displays).map(([id, state]) => [id, { ...state }]));
  const nextGroups = Object.fromEntries(Object.entries(playback.groups).map(([id, state]) => [id, { ...state }]));
  const matches = feed => feed.triggerZoneId === event.zoneId && (feed.triggerKind ?? "enter") === event.kind;
  for (const display of network.displays) {
    const state = nextDisplays[display.displayId];
    if (display.mode !== "sequence" || state.lastEventId === event.eventId) continue;
    const ordered = [...display.feeds].sort((a,b) => a.order-b.order);
    const index = ordered.findIndex(matches);
    if (index >= 0) { state.activeFeedIndex = index; state.lastEventId = event.eventId; }
  }
  for (const group of network.groups) {
    const state = nextGroups[group.groupId];
    if (state.lastEventId === event.eventId) continue;
    const candidates = group.displayIds.map(id => network.displays.find(display => display.displayId === id)).filter(Boolean);
    const ordered = candidates[0]?.mode === "sequence" ? [...candidates[0].feeds].sort((a,b)=>a.order-b.order) : [];
    const index = ordered.findIndex(matches);
    if (index >= 0) {
      state.activeFeedIndex = index; state.lastEventId = event.eventId;
      for (const displayId of group.displayIds) if (nextDisplays[displayId]) {
        nextDisplays[displayId].activeFeedIndex = index;
        nextDisplays[displayId].lastEventId = event.eventId;
      }
    }
  }
  return freeze({ ...playback, displays: nextDisplays, groups: nextGroups });
}
