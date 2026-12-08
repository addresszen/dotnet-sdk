// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>RetrieveAddressAsync</c>.</summary>
public sealed class RetrieveAddressParams
{
    /// <summary>Licensee Key</summary>
    public string? Licensee { get; set; }

    /// <summary>Restrict Result Fields</summary>
    public string? Filter { get; set; }

    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    /// <summary>Remove Firm Known values: <c>true</c>.</summary>
    public string? RemoveFirm { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("licensee", Licensee);
        query.Add("filter", Filter);
        query.Add("tags", Tags);
        query.Add("remove_firm", RemoveFirm);
    }
}
