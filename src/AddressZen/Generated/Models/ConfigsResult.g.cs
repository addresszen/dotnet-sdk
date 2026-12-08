// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>ConfigsResponseResult</summary>
/// <remarks>
/// List of configurations
/// </remarks>
public sealed class ConfigsResult
{
    [JsonPropertyName("configs")]
    [JsonConverter(typeof(Json.LenientListConverter<Config>))]
    public IReadOnlyList<Config> Configs { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
