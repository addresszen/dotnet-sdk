// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Unknown Email Object</summary>
public sealed class UnknownEmail : IEmailResponseResult
{
    /// <summary><c>unknown</c>: the address could not be checked. Every other field is null and <c>suggestions</c> is empty Known values: <c>unknown</c>. Others may appear.</summary>
    [JsonPropertyName("result")]
    public string Result { get; set; } = null!;

    /// <summary>Deliverability is not known Always null.</summary>
    [JsonPropertyName("deliverable")]
    public Scalar? Deliverable { get; set; }

    /// <summary>Disposability is not known Always null.</summary>
    [JsonPropertyName("disposable")]
    public Scalar? Disposable { get; set; }

    /// <summary>Free email provider is not known Always null.</summary>
    [JsonPropertyName("free")]
    public Scalar? Free { get; set; }

    /// <summary>Role is not known Always null.</summary>
    [JsonPropertyName("role")]
    public Scalar? Role { get; set; }

    /// <summary>Catch-all status is not known Always null.</summary>
    [JsonPropertyName("catchall")]
    public Scalar? Catchall { get; set; }

    /// <summary>Suggestions will be empty</summary>
    [JsonPropertyName("suggestions")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Suggestions { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
