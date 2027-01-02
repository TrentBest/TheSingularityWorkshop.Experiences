const allowedCategories = new Set([
  "locomotive", "tender", "passenger-car", "freight-car", "caboose", "track", "turnout",
  "crossing", "signal", "building", "structure", "bridge", "tunnel", "scenery", "wiring",
  "controller", "tool", "fuel", "maintenance"
]);
const allowedRecordStatuses = new Set([
  "research-seed", "sourced", "conflicting", "incomplete", "unverified"
]);
const allowedClaimStatuses = new Set([
  "sourced", "conflicting", "estimated", "incomplete", "unverified"
]);
const allowedClaimSubjects = new Set(["prototype", "scale-model", "simulation-parameter"]);
const allowedSimulationDomains = new Set(["scale-model-locomotive", "prototype-vehicle"]);

function isRecord(value) {
  return value !== null && typeof value === "object" && !Array.isArray(value);
}

function isNonEmptyString(value) {
  return typeof value === "string" && value.trim().length > 0;
}

function add(errors, condition, path, message) {
  if (!condition) errors.push({ path, message });
}

/**
 * Validates the catalogue's cross-record integrity in addition to its JSON shape.
 * The JSON Schema remains the structural authority; this validator checks identity
 * uniqueness and references that are easy to miss in isolated item validation.
 */
export function validateModelRailwayCatalogue(catalogue) {
  const errors = [];
  if (!isRecord(catalogue)) {
    return { valid: false, errors: [{ path: "$", message: "Catalogue must be an object." }] };
  }

  add(errors, catalogue.schemaVersion === 1, "$.schemaVersion", "Expected schema version 1.");
  add(errors, catalogue.catalogueKey === "model-railway", "$.catalogueKey", "Expected catalogue key model-railway.");
  add(errors, Number.isInteger(catalogue.revision) && catalogue.revision > 0, "$.revision", "Revision must be a positive integer.");
  add(errors, Array.isArray(catalogue.items), "$.items", "Items must be an array.");
  add(errors, Array.isArray(catalogue.scaleDefinitions) && catalogue.scaleDefinitions.length > 0,
    "$.scaleDefinitions", "At least one scale definition is required.");
  if (!Array.isArray(catalogue.items) || !Array.isArray(catalogue.scaleDefinitions)) {
    return { valid: false, errors };
  }

  const scaleIds = new Set();
  catalogue.scaleDefinitions.forEach((scale, index) => {
    const path = `$.scaleDefinitions[${index}]`;
    add(errors, isRecord(scale), path, "Scale definition must be an object.");
    if (!isRecord(scale)) return;
    add(errors, isNonEmptyString(scale.scaleId), `${path}.scaleId`, "Scale identity is required.");
    add(errors, isNonEmptyString(scale.label), `${path}.label`, "Scale label is required.");
    add(errors, Number.isFinite(scale.ratioDenominator) && scale.ratioDenominator > 0,
      `${path}.ratioDenominator`, "Scale ratio denominator must be positive.");
    add(errors, ["model", "full-size"].includes(scale.representation),
      `${path}.representation`, "Unknown scale representation.");
    if (isNonEmptyString(scale.scaleId)) {
      add(errors, !scaleIds.has(scale.scaleId), `${path}.scaleId`, "Duplicate scale identity.");
      scaleIds.add(scale.scaleId);
    }
  });

  const itemIds = new Set();
  catalogue.items.forEach((item, index) => {
    const path = `$.items[${index}]`;
    add(errors, isRecord(item), path, "Catalogue item must be an object.");
    if (!isRecord(item)) return;

    add(errors, isNonEmptyString(item.itemId) && /^[a-z0-9][a-z0-9._-]+$/.test(item.itemId),
      `${path}.itemId`, "Item identity must be a normalized stable slug.");
    if (isNonEmptyString(item.itemId)) {
      add(errors, !itemIds.has(item.itemId), `${path}.itemId`, "Duplicate item identity.");
      itemIds.add(item.itemId);
    }
    add(errors, Number.isInteger(item.revision) && item.revision > 0,
      `${path}.revision`, "Item revision must be a positive integer.");
    add(errors, allowedCategories.has(item.category), `${path}.category`, "Unknown item category.");
    add(errors, isNonEmptyString(item.displayName), `${path}.displayName`, "Display name is required.");
    add(errors, allowedRecordStatuses.has(item.recordStatus),
      `${path}.recordStatus`, "Unknown record status.");
    add(errors, Array.isArray(item.scaleCompatibility),
      `${path}.scaleCompatibility`, "Scale compatibility must be an array.");
    if (Array.isArray(item.scaleCompatibility)) {
      const localScales = new Set();
      item.scaleCompatibility.forEach((scaleId, scaleIndex) => {
        add(errors, scaleIds.has(scaleId), `${path}.scaleCompatibility[${scaleIndex}]`,
          "Scale compatibility references an undefined scale.");
        add(errors, !localScales.has(scaleId), `${path}.scaleCompatibility[${scaleIndex}]`,
          "Duplicate scale compatibility entry.");
        localScales.add(scaleId);
      });
    }

    add(errors, Array.isArray(item.sources), `${path}.sources`, "Sources must be an array.");
    add(errors, Array.isArray(item.claims), `${path}.claims`, "Claims must be an array.");
    const sourceIds = new Set();
    if (Array.isArray(item.sources)) {
      item.sources.forEach((source, sourceIndex) => {
        const sourcePath = `${path}.sources[${sourceIndex}]`;
        add(errors, isRecord(source), sourcePath, "Source must be an object.");
        if (!isRecord(source)) return;
        add(errors, isNonEmptyString(source.sourceId), `${sourcePath}.sourceId`, "Source identity is required.");
        if (isNonEmptyString(source.sourceId)) {
          add(errors, !sourceIds.has(source.sourceId), `${sourcePath}.sourceId`, "Duplicate source identity.");
          sourceIds.add(source.sourceId);
        }
        add(errors, isNonEmptyString(source.title), `${sourcePath}.title`, "Source title is required.");
        add(errors, isNonEmptyString(source.retrievedOn) && !Number.isNaN(Date.parse(source.retrievedOn)),
          `${sourcePath}.retrievedOn`, "A valid retrieval date is required.");
        add(errors, Array.isArray(source.supports), `${sourcePath}.supports`, "Source supports must be an array.");
        add(errors, Array.isArray(source.limitations), `${sourcePath}.limitations`, "Source limitations must be an array.");
        if (source.uri !== null && source.uri !== undefined) {
          try { new URL(source.uri); } catch { errors.push({ path: `${sourcePath}.uri`, message: "Source URI must be absolute." }); }
        }
      });
    }

    if (Array.isArray(item.claims)) {
      const claimIds = new Set();
      item.claims.forEach((claim, claimIndex) => {
        const claimPath = `${path}.claims[${claimIndex}]`;
        add(errors, isRecord(claim), claimPath, "Claim must be an object.");
        if (!isRecord(claim)) return;
        add(errors, isNonEmptyString(claim.claimId), `${claimPath}.claimId`, "Claim identity is required.");
        if (isNonEmptyString(claim.claimId)) {
          add(errors, !claimIds.has(claim.claimId), `${claimPath}.claimId`, "Duplicate claim identity.");
          claimIds.add(claim.claimId);
        }
        add(errors, allowedClaimSubjects.has(claim.subject), `${claimPath}.subject`, "Unknown claim subject.");
        add(errors, isNonEmptyString(claim.property), `${claimPath}.property`, "Claim property is required.");
        add(errors, allowedClaimStatuses.has(claim.status), `${claimPath}.status`, "Unknown claim status.");
        add(errors, Array.isArray(claim.sourceIds), `${claimPath}.sourceIds`, "Claim source IDs must be an array.");
        if (Array.isArray(claim.sourceIds)) {
          for (const sourceId of claim.sourceIds) {
            add(errors, sourceIds.has(sourceId), `${claimPath}.sourceIds`, `Claim references unknown source '${sourceId}'.`);
          }
        }
      });
    }

    if (item.simulationProfile !== null && item.simulationProfile !== undefined) {
      const profile = item.simulationProfile;
      add(errors, isRecord(profile), `${path}.simulationProfile`, "Simulation profile must be an object or null.");
      if (isRecord(profile)) {
        add(errors, isNonEmptyString(profile.profileKey), `${path}.simulationProfile.profileKey`, "Profile identity is required.");
        add(errors, Number.isInteger(profile.parameterSetRevision) && profile.parameterSetRevision > 0,
          `${path}.simulationProfile.parameterSetRevision`, "Parameter-set revision must be positive.");
        add(errors, ["illustrative", "derived", "fitted", "validated"].includes(profile.status),
          `${path}.simulationProfile.status`, "Unknown simulation maturity.");
        add(errors, allowedSimulationDomains.has(profile.simulationDomain),
          `${path}.simulationProfile.simulationDomain`, "Unknown simulation domain.");
      }
    }
  });

  return { valid: errors.length === 0, errors };
}

/** Returns an immutable, validated snapshot; invalid data is never silently accepted. */
export function createModelRailwayCatalogueSnapshot(catalogue) {
  const result = validateModelRailwayCatalogue(catalogue);
  if (!result.valid) {
    const error = new Error("Model Railway catalogue failed integrity validation.");
    error.validation = result;
    throw error;
  }
  const snapshot = structuredClone(catalogue);
  const freeze = value => {
    if (value && typeof value === "object" && !Object.isFrozen(value)) {
      Object.values(value).forEach(freeze);
      Object.freeze(value);
    }
    return value;
  };
  return freeze(snapshot);
}
