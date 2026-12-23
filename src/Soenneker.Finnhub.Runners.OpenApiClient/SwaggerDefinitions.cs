using System.Text.Json;
using System.Text.Json.Nodes;

namespace Soenneker.Finnhub.Runners.OpenApiClient;

internal static class SwaggerDefinitions
{
    public static string Normalize(string source)
    {
        // Finnhub repeats the identical InstitutionalPortfolio definition.
        using JsonDocument document = JsonDocument.Parse(source);
        var root = JsonNode.Parse(source)!.AsObject();
        var definitions = new JsonObject();
        foreach (JsonProperty property in document.RootElement.GetProperty("definitions").EnumerateObject())
        {
            JsonNode? schema = JsonNode.Parse(property.Value.GetRawText());
            if (!definitions.TryAdd(property.Name, schema) && !JsonNode.DeepEquals(definitions[property.Name], schema))
                throw new System.InvalidOperationException($"Conflicting Finnhub definitions for {property.Name}.");
        }

        root["definitions"] = definitions;
        return root.ToJsonString();
    }
}
