// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>AddressVerifyAsync</c>.</summary>
public sealed class AddressVerifyParams
{
    /// <summary>Tags</summary>
    public string? Tags { get; set; }

    /// <summary>Remove Firm Known values: <c>true</c>.</summary>
    public string? RemoveFirm { get; set; }

    /// <summary>Identify the country of the address to verify. Defaults to United States (USA)</summary>
    public string? Context { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("tags", Tags);
        query.Add("remove_firm", RemoveFirm);
        query.Add("context", Context);
    }
}
