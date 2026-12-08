// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Key</summary>
public sealed class ApiKey
{
    /// <summary>A list of available contexts for a key</summary>
    [JsonPropertyName("contexts")]
    [JsonConverter(typeof(Json.LenientListConverter<AvailableContext>))]
    public IReadOnlyList<AvailableContext> Contexts { get; set; } = [];

    /// <summary>Returns current context if it is in the list of available contexts for this key.</summary>
    [JsonPropertyName("context")]
    public Scalar Context { get; set; }

    /// <summary>Determines whether the key can be used by the requesting agent.</summary>
    [JsonPropertyName("available")]
    public bool Available { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
