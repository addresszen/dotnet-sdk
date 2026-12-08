// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>PhoneNumberValidationAsync</c>.</summary>
public sealed class PhoneNumberValidationParams
{
    /// <summary>Sets the required field.</summary>
    /// <param name="query">Specifies the phone number to validate. Phone number must include a country code in an acceptable format. For instance, US phone numbers should be prefixed with <c>+1</c>, <c>1</c> or <c>001</c>.</param>
    public PhoneNumberValidationParams(string query)
    {
        Query = query;
    }

    /// <summary>Specifies the phone number to validate. Phone number must include a country code in an acceptable format. For instance, US phone numbers should be prefixed with <c>+1</c>, <c>1</c> or <c>001</c>.</summary>
    public string Query { get; set; } = null!;

    /// <summary>When set to <c>true</c>, the API retrieves and populates the current network of the phone number. Known values: <c>true</c>.</summary>
    public string? CurrentCarrier { get; set; }

    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("query", Query);
        query.Add("current_carrier", CurrentCarrier);
        query.Add("tags", Tags);
    }
}
