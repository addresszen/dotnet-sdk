// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>ListLicenseesAsync</c>.</summary>
public sealed class ListLicenseesParams
{
    /// <summary>ID of the licensee after which to list results. Pass the <c>id</c> of the last licensee on the previous page.</summary>
    public string? StartingAfter { get; set; }

    /// <summary>Limit</summary>
    public int? Limit { get; set; }

    /// <summary>Filter results by licensee name. <c>q</c> is accepted as an alias.</summary>
    public string? Query { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("starting_after", StartingAfter);
        query.Add("limit", Limit);
        query.Add("query", Query);
    }
}
