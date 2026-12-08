// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON <c>monthly_limit</c> object of <c>UpdateKeyDetails</c>.</summary>
public sealed class UpdateKeyDetailsMonthlyLimit
{
    /// <summary><c>number</c> or <c>null</c>. The monthly lookup limit currently set on your key. <c>null</c> means the limit is currently disabled. Set <see cref="Scalar.Null"/> to send <c>null</c>.</summary>
    [JsonPropertyName("limit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Scalar? Limit { get; set; }
}
