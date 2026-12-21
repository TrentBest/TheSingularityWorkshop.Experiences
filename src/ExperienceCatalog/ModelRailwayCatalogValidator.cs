using System.Text.Json;

namespace TheSingularityWorkshop.Experiences.Catalog;

/// <summary>
/// Performs cross-record integrity checks for the Model Railway JSON catalogue.
/// JSON shape validation remains the responsibility of the published JSON Schema;
/// these checks enforce references and identities that span multiple records.
/// </summary>
public static class ModelRailwayCatalogValidator
{
    public static IReadOnlyList<string> Validate(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var errors = new List<string>();
        if (root.ValueKind != JsonValueKind.Object)
            return ["Catalogue root must be an object."];

        if (!root.TryGetProperty("scaleDefinitions", out var scales) || scales.ValueKind != JsonValueKind.Array)
            return ["Catalogue must contain a scaleDefinitions array."];
        if (!root.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array)
            return ["Catalogue must contain an items array."];

        var scaleIds = new HashSet<string>(StringComparer.Ordinal);
        var modelScaleIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var scale in scales.EnumerateArray())
        {
            if (scale.ValueKind != JsonValueKind.Object) { errors.Add("Every scale definition must be an object."); continue; }
            var id = ReadString(scale, "scaleId");
            if (id is null) { errors.Add("Every scale definition requires scaleId."); continue; }
            if (!scaleIds.Add(id)) errors.Add($"Duplicate scaleId '{id}'.");
            if (ReadString(scale, "representation") == "model") modelScaleIds.Add(id);
            if (ReadNumber(scale, "ratioDenominator") is not > 0)
                errors.Add($"Scale '{id}' must have a positive ratio denominator.");
        }

        var itemIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in items.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object) { errors.Add("Every catalogue item must be an object."); continue; }
            var itemId = ReadString(item, "itemId") ?? "<missing>";
            if (itemId == "<missing>") errors.Add("Every item requires itemId.");
            else if (!itemIds.Add(itemId)) errors.Add($"Duplicate itemId '{itemId}'.");

            if (item.TryGetProperty("scaleCompatibility", out var compatibility) && compatibility.ValueKind == JsonValueKind.Array)
                foreach (var scaleId in compatibility.EnumerateArray())
                    if (scaleId.ValueKind == JsonValueKind.String && !scaleIds.Contains(scaleId.GetString()!))
                        errors.Add($"Item '{itemId}' references unknown scale '{scaleId.GetString()}'.");

            var sourceIds = new HashSet<string>(StringComparer.Ordinal);
            if (item.TryGetProperty("sources", out var sources) && sources.ValueKind == JsonValueKind.Array)
                foreach (var source in sources.EnumerateArray())
                {
                    if (source.ValueKind != JsonValueKind.Object) { errors.Add($"Item '{itemId}' contains a source that is not an object."); continue; }
                    var sourceId = ReadString(source, "sourceId");
                    if (sourceId is null) errors.Add($"Item '{itemId}' contains a source without sourceId.");
                    else if (!sourceIds.Add(sourceId)) errors.Add($"Item '{itemId}' contains duplicate sourceId '{sourceId}'.");
                }

            var claimIds = new HashSet<string>(StringComparer.Ordinal);
            if (item.TryGetProperty("claims", out var claims) && claims.ValueKind == JsonValueKind.Array)
                foreach (var claim in claims.EnumerateArray())
                {
                    if (claim.ValueKind != JsonValueKind.Object) { errors.Add($"Item '{itemId}' contains a claim that is not an object."); continue; }
                    var claimId = ReadString(claim, "claimId");
                    if (claimId is null) errors.Add($"Item '{itemId}' contains a claim without claimId.");
                    else if (!claimIds.Add(claimId)) errors.Add($"Item '{itemId}' contains duplicate claimId '{claimId}'.");
                    if (claim.TryGetProperty("sourceIds", out var references) && references.ValueKind == JsonValueKind.Array)
                        foreach (var reference in references.EnumerateArray())
                            if (reference.ValueKind == JsonValueKind.String && !sourceIds.Contains(reference.GetString()!))
                                errors.Add($"Claim '{claimId ?? "<missing>"}' on item '{itemId}' references unknown source '{reference.GetString()}'.");
                }

            if (item.TryGetProperty("simulationProfile", out var profile) && profile.ValueKind == JsonValueKind.Object)
            {
                var domain = ReadString(profile, "simulationDomain");
                if (domain is not ("scale-model-locomotive" or "prototype-vehicle"))
                    errors.Add($"Item '{itemId}' has an unknown simulationDomain.");
                if (domain == "prototype-vehicle" &&
                    item.TryGetProperty("scaleCompatibility", out var modelScales) &&
                    modelScales.ValueKind == JsonValueKind.Array &&
                    modelScales.EnumerateArray().Any(x => x.ValueKind == JsonValueKind.String && modelScaleIds.Contains(x.GetString()!)))
                    errors.Add($"Item '{itemId}' cannot mix a prototype-vehicle profile with model-scale compatibility; use an explicit full-size scale record.");
            }
        }

        return errors;
    }

    private static string? ReadString(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static double? ReadNumber(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;
}
