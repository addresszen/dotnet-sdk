// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON body of <c>UpdateConfig</c>.</summary>
public sealed class UpdateConfigBody
{
    /// <summary>A serialized payload of up to <c>65536</c> characters</summary>
    [JsonPropertyName("payload")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Payload { get; set; }
}
