// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>EmailValidationAsync</c>.</summary>
public sealed class EmailValidationParams
{
    /// <summary>Sets the required field.</summary>
    /// <param name="query">Specifies the email address to validate</param>
    public EmailValidationParams(string query)
    {
        Query = query;
    }

    /// <summary>Specifies the email address to validate</summary>
    public string Query { get; set; } = null!;

    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("query", Query);
        query.Add("tags", Tags);
    }
}
