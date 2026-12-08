// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>ResolvePlaceAsync</c>.</summary>
public sealed class ResolvePlaceParams
{
    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("tags", Tags);
    }
}
