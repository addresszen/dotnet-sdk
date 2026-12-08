// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Config Object</summary>
public sealed class Config
{
    /// <summary>Timestamp for when the config was last updated</summary>
    [JsonPropertyName("updatedAt")]
    public string UpdatedAt { get; set; } = null!;

    /// <summary>Timestamp for when the config was created</summary>
    [JsonPropertyName("createdAt")]
    public string CreatedAt { get; set; } = null!;

    /// <summary>A unique name to identify the configuration payload</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>A serialised payload of up to <c>65536</c> characters</summary>
    [JsonPropertyName("payload")]
    public string Payload { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
