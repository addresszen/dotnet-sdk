// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using AddressZen.Json;

namespace AddressZen;

/// <summary>One of 2 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>PhoneNumber</c>, <c>InvalidPhoneNumber</c>.
/// </remarks>
[JsonConverter(typeof(PhoneNumberResponseResultConverter))]
public interface IPhoneNumberResponseResult
{
    /// <summary><c>true</c>: the number is a valid phone number, described by the other fields</summary>
    bool Valid { get; }
}

internal sealed class PhoneNumberResponseResultConverter : JsonConverter<IPhoneNumberResponseResult>
{
    public override IPhoneNumberResponseResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Matches(value, "valid", false))
        {
            return Union.Read(value, JsonContext.Default.InvalidPhoneNumber);
        }

        return Union.Read(value, JsonContext.Default.PhoneNumber);
    }

    public override void Write(Utf8JsonWriter writer, IPhoneNumberResponseResult value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case PhoneNumber variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.PhoneNumber);
                break;
            case InvalidPhoneNumber variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.InvalidPhoneNumber);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a PhoneNumberResponseResult variant.");
        }
    }
}
