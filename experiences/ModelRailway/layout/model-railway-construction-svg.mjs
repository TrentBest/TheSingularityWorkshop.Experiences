const finite = Number.isFinite;
const escapeXml = value => String(value).replace(/[&<>"']/g, character => ({
  "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&apos;",
}[character]));

function positive(value, label) {
  if (!finite(value) || value <= 0) throw new RangeError(label + " must be finite and positive.");
}
function nonNegative(value, label) {
  if (!finite(value) || value < 0) throw new RangeError(label + " must be finite and non-negative.");
}
function validatePoint(point, label) {
  if (!point || !finite(point.x) || !finite(point.z)) throw new TypeError(label + " requires finite metre x/z coordinates.");
}

/**
 * Produces printable, physical-model-size SVG construction sheets from authoritative
 * railway path coordinates. SVG is an export/document representation, not a geometry authority.
 * All input geometry coordinates are metres in the model/table coordinate frame.
 */
export function createRailwayConstructionSheets({
  layoutId, layoutRevision, scaleId = "HO", scaleRatio = 87.1,
  tableWidthMetres, tableDepthMetres, trackPaths = [], benchworkMembers = [],
  pageWidthMm = 210, pageHeightMm = 297, marginMm = 10, overlapMm = 8,
  includeCalibration = true,
} = {}) {
  if (typeof layoutId !== "string" || !layoutId.trim()) throw new TypeError("A stable layout identity is required.");
  if (!Number.isSafeInteger(layoutRevision) || layoutRevision < 1) throw new RangeError("Layout revision must be a positive integer.");
  positive(scaleRatio, "Scale ratio");
  positive(tableWidthMetres, "Table width");
  positive(tableDepthMetres, "Table depth");
  positive(pageWidthMm, "Page width");
  positive(pageHeightMm, "Page height");
  nonNegative(marginMm, "Page margin");
  nonNegative(overlapMm, "Page overlap");
  if (marginMm * 2 >= pageWidthMm || marginMm * 2 >= pageHeightMm) throw new RangeError("Margins leave no printable page area.");
  if (!Array.isArray(trackPaths) || !Array.isArray(benchworkMembers)) throw new TypeError("Track paths and benchwork members must be arrays.");

  const widthMm = tableWidthMetres * 1000;
  const depthMm = tableDepthMetres * 1000;
  for (const [index, path] of trackPaths.entries()) {
    if (!path || typeof path.pathId !== "string" || !Array.isArray(path.points) || path.points.length < 2) {
      throw new TypeError("Track path " + index + " requires an identity and at least two points.");
    }
    path.points.forEach((point, pointIndex) => validatePoint(point, "Track path " + path.pathId + " point " + pointIndex));
  }
  for (const [index, member] of benchworkMembers.entries()) {
    if (!member || typeof member.memberId !== "string") throw new TypeError("Benchwork member " + index + " requires a stable identity.");
    validatePoint(member.center, "Benchwork member " + member.memberId + " center");
    if (!member.size || ![member.size.x, member.size.z].every(value => finite(value) && value > 0)) {
      throw new RangeError("Benchwork member " + member.memberId + " requires positive x/z dimensions.");
    }
  }

  const printableWidth = pageWidthMm - 2 * marginMm;
  const printableHeight = pageHeightMm - 2 * marginMm;
  const stepX = printableWidth - overlapMm;
  const stepY = printableHeight - overlapMm;
  if (stepX <= 0 || stepY <= 0) throw new RangeError("Overlap must be smaller than the printable page area.");
  const columns = Math.max(1, Math.ceil(Math.max(0, widthMm - printableWidth) / stepX) + 1);
  const rows = Math.max(1, Math.ceil(Math.max(0, depthMm - printableHeight) / stepY) + 1);
  const totalPages = rows * columns;

  const pathMarkup = trackPaths.map(path => {
    const points = path.points.map(point => (point.x * 1000).toFixed(3) + "," + (point.z * 1000).toFixed(3)).join(" ");
    return '<polyline data-path-id="' + escapeXml(path.pathId) + '" points="' + points + '" fill="none" stroke="#b34b32" stroke-width="2.2" stroke-linejoin="round" stroke-linecap="round"/>';
  }).join("");
  const memberMarkup = benchworkMembers.map(member => {
    const x = (member.center.x - member.size.x / 2) * 1000;
    const z = (member.center.z - member.size.z / 2) * 1000;
    return '<rect data-member-id="' + escapeXml(member.memberId) + '" x="' + x.toFixed(3) + '" y="' + z.toFixed(3) + '" width="' + (member.size.x * 1000).toFixed(3) + '" height="' + (member.size.z * 1000).toFixed(3) + '" fill="none" stroke="#775a3a" stroke-width="1.2"/>';
  }).join("");
  const tableMarkup = '<rect data-layer="table-boundary" x="0" y="0" width="' + widthMm.toFixed(3) + '" height="' + depthMm.toFixed(3) + '" fill="none" stroke="#222" stroke-width="1.4"/>';
  const allGeometry = tableMarkup + memberMarkup + pathMarkup;
  const calibrationMarkup = includeCalibration
    ? '<g data-layer="calibration" font-family="sans-serif" fill="#111"><rect x="' + (pageWidthMm - marginMm - 100) + '" y="' + (pageHeightMm - marginMm - 108) + '" width="100" height="100" fill="none" stroke="#111" stroke-width="0.5"/><text x="' + (pageWidthMm - marginMm - 100) + '" y="' + (pageHeightMm - marginMm - 110) + '" font-size="4">100 mm calibration square</text><text x="' + (pageWidthMm - marginMm - 100) + '" y="' + (pageHeightMm - marginMm - 3) + '" font-size="3.5">Verify with ruler</text></g>'
    : "";
  const pages = [];
  for (let row = 0; row < rows; row++) for (let column = 0; column < columns; column++) {
    const originX = column * stepX;
    const originY = row * stepY;
    const registration = '<g data-layer="registration" stroke="#111" stroke-width="0.35"><path d="M ' + (marginMm - 4) + ' ' + marginMm + ' h 8 M ' + marginMm + ' ' + (marginMm - 4) + ' v 8 M ' + (pageWidthMm - marginMm - 4) + ' ' + (pageHeightMm - marginMm) + ' h 8 M ' + (pageWidthMm - marginMm) + ' ' + (pageHeightMm - marginMm - 4) + ' v 8"/></g>';
    const labels = '<g data-layer="page-labels" font-family="sans-serif" fill="#111"><text x="' + marginMm + '" y="6" font-size="4">MODEL RAILWAY / ' + escapeXml(layoutId) + ' / ' + escapeXml(scaleId) + '  —  1:1 MODEL PRINT</text><text x="' + marginMm + '" y="' + (pageHeightMm - 4) + '" font-size="4">Layout rev ' + layoutRevision + ' · Sheet ' + (row * columns + column + 1) + ' of ' + totalPages + ' · Align registration marks</text></g>';
    const transform = 'translate(' + (marginMm - originX) + ' ' + (marginMm - originY) + ')';
    const svg = '<svg xmlns="http://www.w3.org/2000/svg" width="' + pageWidthMm + 'mm" height="' + pageHeightMm + 'mm" viewBox="0 0 ' + pageWidthMm + ' ' + pageHeightMm + '" data-layout-id="' + escapeXml(layoutId) + '" data-layout-revision="' + layoutRevision + '" data-print-scale="1:1-model">' +
      '<rect width="100%" height="100%" fill="white"/>' + '<g transform="' + transform + '">' + allGeometry + '</g>' + registration + labels + calibrationMarkup + '</svg>';
    pages.push(Object.freeze({ pageNumber: pages.length + 1, row, column, originXmm: originX, originYmm: originY, svg }));
  }

  const overview = '<svg xmlns="http://www.w3.org/2000/svg" width="100%" viewBox="0 0 ' + widthMm + ' ' + depthMm + '" data-layout-id="' + escapeXml(layoutId) + '" data-layout-revision="' + layoutRevision + '">' +
    '<rect width="' + widthMm + '" height="' + depthMm + '" fill="white"/>' + allGeometry + '</svg>';
  return Object.freeze({
    schema: "singularity.model-railway-construction-sheets.v1",
    layoutId, layoutRevision, scaleId, scaleRatio,
    coordinateFrame: "model-railway-table-local", geometryUnit: "metres",
    printMode: "one-to-one-model-size", printerWarning: "Print at 100%; disable fit-to-page or shrink-to-printable-area. Verify the 100 mm calibration square before assembly.",
    table: Object.freeze({ widthMetres: tableWidthMetres, depthMetres: tableDepthMetres }),
    page: Object.freeze({ widthMm: pageWidthMm, heightMm: pageHeightMm, marginMm, overlapMm, columns, rows, totalPages }),
    pages: Object.freeze(pages), overviewSvg: overview,
    evidenceClass: "dimensioned-model-space-svg-export-not-a-prototype-scale-engineering-drawing",
  });
}
