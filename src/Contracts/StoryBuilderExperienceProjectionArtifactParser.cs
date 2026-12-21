using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.Experiences.Contracts;

/// <summary>
/// Parses the exact StoryBuilder v1 artifact envelope emitted by
/// ExperienceProjectionExporter.SerializeArtifact into the Experiences adapter input.
/// The schema discriminator is copied into the adapter DTO only after the envelope is validated.
/// </summary>
public static class StoryBuilderExperienceProjectionArtifactParser
{
    private static readonly JsonSerializerOptions ProjectionOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    /// <summary>Parses and validates a StoryBuilder projection artifact envelope.</summary>
    public static StoryBuilderExperienceProjection Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        using var document = JsonDocument.Parse(json);
        var envelope = document.RootElement;
        if (envelope.ValueKind != JsonValueKind.Object)
            throw new JsonException("The StoryBuilder projection artifact must be a JSON object.");

        var properties = envelope.EnumerateObject().ToArray();
        if (properties.Length != 2 ||
            !properties.Any(property => property.NameEquals("schema")) ||
            !properties.Any(property => property.NameEquals("projection")))
            throw new JsonException("The StoryBuilder projection artifact must contain exactly 'schema' and 'projection'.");

        var schemaElement = envelope.GetProperty("schema");
        if (schemaElement.ValueKind != JsonValueKind.String)
            throw new JsonException("The StoryBuilder projection artifact schema must be a string.");

        var schema = schemaElement.GetString();
        if (!string.Equals(schema, StoryBuilderExperienceProjection.CurrentSchema, StringComparison.Ordinal))
            throw new JsonException($"Unsupported StoryBuilder projection artifact schema: '{schema}'.");

        var projectionElement = envelope.GetProperty("projection");
        if (projectionElement.ValueKind != JsonValueKind.Object)
            throw new JsonException("The StoryBuilder projection artifact must contain a projection object.");

        var projectionNode = JsonNode.Parse(projectionElement.GetRawText())!.AsObject();
        if (projectionNode.ContainsKey("schema"))
            throw new JsonException("The nested StoryBuilder projection must not repeat the envelope schema.");

        projectionNode["schema"] = schema;
        var projection = projectionNode.Deserialize<StoryBuilderExperienceProjection>(ProjectionOptions)
            ?? throw new JsonException("The StoryBuilder projection payload was empty.");

        projection.Validate();
        return projection;
    }
}
