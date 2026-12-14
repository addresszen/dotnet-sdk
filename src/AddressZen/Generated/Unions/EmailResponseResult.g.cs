// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using AddressZen.Json;

namespace AddressZen;

/// <summary>One of 2 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>Email</c>, <c>UnknownEmail</c>.
/// </remarks>
[JsonConverter(typeof(EmailResponseResultConverter))]
public interface IEmailResponseResult
{
    /// <summary><c>not_deliverable</c> when the address was found not to accept email, otherwise <c>deliverable</c>. Agrees with <c>deliverable</c></summary>
    string Result { get; }

    /// <summary>Returns an array of suggested email addresses if the email address is not deliverable. The suggested emails are not validated.</summary>
    IReadOnlyList<string> Suggestions { get; }
}

internal sealed class EmailResponseResultConverter : JsonConverter<IEmailResponseResult>
{
    public override IEmailResponseResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Matches(value, "result", "unknown"))
        {
            return Union.Read(value, JsonContext.Default.UnknownEmail);
        }

        return Union.Read(value, JsonContext.Default.Email);
    }

    public override void Write(Utf8JsonWriter writer, IEmailResponseResult value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case Email variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.Email);
                break;
            case UnknownEmail variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.UnknownEmail);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a EmailResponseResult variant.");
        }
    }
}
