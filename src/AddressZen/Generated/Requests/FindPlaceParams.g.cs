// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>FindPlaceAsync</c>.</summary>
public sealed class FindPlaceParams
{
    /// <summary>Specifies the place to query. <c>q</c> is accepted as an alias.</summary>
    public string? Query { get; set; }

    /// <summary>Filter by Country</summary>
    public string? CountryIso { get; set; }

    /// <summary>Bias by country ISO code Boost addresses in the given country, as a 3 letter ISO 3166-1 code. Bias by multiple countries with a comma-separated list, e.g. <c>GBR,IRL</c>.</summary>
    public string? BiasCountryIso { get; set; }

    /// <summary>Bias by Geolocation</summary>
    public string? BiasLonlat { get; set; }

    /// <summary>Bias by Geolocation of IP Known values: <c>true</c>.</summary>
    public string? BiasIp { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("query", Query);
        query.Add("country_iso", CountryIso);
        query.Add("bias_country_iso", BiasCountryIso);
        query.Add("bias_lonlat", BiasLonlat);
        query.Add("bias_ip", BiasIp);
    }
}
