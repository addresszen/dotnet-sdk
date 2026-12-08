// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON body of <c>CreateConfig</c>.</summary>
public sealed class CreateConfigBody
{
    /// <summary>Sets the required fields.</summary>
    /// <param name="name">A unique name to identify the configuration payload</param>
    /// <param name="payload">A serialized payload of up to <c>65536</c> characters</param>
    public CreateConfigBody(string name, string payload)
    {
        Name = name;
        Payload = payload;
    }

    /// <summary>A unique name to identify the configuration payload</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>A serialized payload of up to <c>65536</c> characters</summary>
    [JsonPropertyName("payload")]
    public string Payload { get; set; } = null!;
}
