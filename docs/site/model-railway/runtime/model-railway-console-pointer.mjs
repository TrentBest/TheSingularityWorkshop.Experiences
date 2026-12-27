/**
 * Camera-space picking for the mounted model-railway operator console.
 *
 * This is a browser-host pointer adapter helper. It does not instantiate or
 * impersonate the .NET FSM_UserIO types; the experience host remains responsible
 * for semantic validation, authorization, and Physics command execution.
 */

function transformPoint(matrix, point) {
  return [
    matrix[0] * point.x + matrix[4] * point.y + matrix[8] * point.z + matrix[12],
    matrix[1] * point.x + matrix[5] * point.y + matrix[9] * point.z + matrix[13],
    matrix[2] * point.x + matrix[6] * point.y + matrix[10] * point.z + matrix[14],
    matrix[3] * point.x + matrix[7] * point.y + matrix[11] * point.z + matrix[15]
  ];
}

export function projectWorldPoint(camera, point, viewport) {
  if (!camera?.view || !camera?.projection || !viewport
    || !Number.isFinite(viewport.width) || !Number.isFinite(viewport.height)
    || viewport.width <= 0 || viewport.height <= 0) return null;

  const view = transformPoint(camera.view, point);
  const clip = transformPoint(camera.projection, { x: view[0], y: view[1], z: view[2] });
  const w = camera.projection[3] * view[0] + camera.projection[7] * view[1]
    + camera.projection[11] * view[2] + camera.projection[15];
  if (!Number.isFinite(w) || w <= 0) return null;

  const x = clip[0] / w;
  const y = clip[1] / w;
  const z = clip[2] / w;
  if (![x, y, z].every(Number.isFinite) || z < -1 || z > 1) return null;
  return {
    x: (x * 0.5 + 0.5) * viewport.width,
    y: (1 - (y * 0.5 + 0.5)) * viewport.height,
    depth: z
  };
}

export function pickMountedConsoleControl({
  camera,
  mount,
  pointer,
  viewport,
  hitRadiusPixels = 30
}) {
  if (!mount || !Array.isArray(mount.controls) || !pointer
    || !Number.isFinite(pointer.x) || !Number.isFinite(pointer.y)) return null;

  let nearest = null;
  for (const control of mount.controls) {
    const screen = projectWorldPoint(camera, control.positionMetres, viewport);
    if (!screen) continue;
    const distance = Math.hypot(pointer.x - screen.x, pointer.y - screen.y);
    if (distance <= hitRadiusPixels && (!nearest || distance < nearest.distancePixels)) {
      nearest = { control, distancePixels: distance, screen };
    }
  }
  return nearest;
}
