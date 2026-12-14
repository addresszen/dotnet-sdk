// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Email Object</summary>
public sealed class Email : IEmailResponseResult
{
    /// <summary><c>not_deliverable</c> when the address was found not to accept email, otherwise <c>deliverable</c>. Agrees with <c>deliverable</c> Known values: <c>deliverable</c>, <c>not_deliverable</c>. Others may appear.</summary>
    [JsonPropertyName("result")]
    public string Result { get; set; } = null!;

    /// <summary>Returns <c>true</c> if the email can be delivered</summary>
    [JsonPropertyName("deliverable")]
    public bool Deliverable { get; set; }

    /// <summary>Returns <c>true</c> if email comes from a disposable email service like temp-mail</summary>
    [JsonPropertyName("disposable")]
    public bool Disposable { get; set; }

    /// <summary>Returns <c>true</c> if the email originates from a free service like Outlook or Gmail.</summary>
    [JsonPropertyName("free")]
    public bool Free { get; set; }

    /// <summary>Returns <c>true</c> if the address belongs to a role rather than a person, such as <c>admin</c>, <c>support</c> or <c>postmaster</c></summary>
    [JsonPropertyName("role")]
    public bool Role { get; set; }

    /// <summary>Returns <c>true</c> if this domain accepts all emails regardless of username</summary>
    [JsonPropertyName("catchall")]
    public bool Catchall { get; set; }

    /// <summary>Returns an array of suggested email addresses if the email address is not deliverable. The suggested emails are not validated.</summary>
    [JsonPropertyName("suggestions")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Suggestions { get; set; } = [];

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
