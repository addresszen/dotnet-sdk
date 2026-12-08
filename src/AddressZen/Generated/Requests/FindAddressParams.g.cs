// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>FindAddressAsync</c>.</summary>
public sealed class FindAddressParams
{
    /// <summary>Address Query</summary>
    public string? Query { get; set; }

    /// <summary>Filter by Dataset</summary>
    public IReadOnlyList<string>? Dataset { get; set; }

    /// <summary>Context</summary>
    public string? Context { get; set; }

    /// <summary>Limit</summary>
    public int? Limit { get; set; }

    /// <summary>Bias by Geolocation</summary>
    public string? BiasLonlat { get; set; }

    /// <summary>Bias by Geolocation of IP Known values: <c>true</c>.</summary>
    public string? BiasIp { get; set; }

    /// <summary>Filter by Bounding Box</summary>
    public string? Box { get; set; }

    /// <summary>Filter by postal code</summary>
    public string? PostalCode { get; set; }

    /// <summary>Filter by postal code prefix</summary>
    public string? PostalCode2 { get; set; }

    /// <summary>Filter by short postal code</summary>
    public string? PostalCode3 { get; set; }

    /// <summary>Filter by city</summary>
    public string? City { get; set; }

    /// <summary>Filter by state</summary>
    public string? State { get; set; }

    /// <summary>Filter by state code</summary>
    public string? StateCode { get; set; }

    /// <summary>Bias by postal code</summary>
    public string? BiasPostalCode { get; set; }

    /// <summary>Bias by postal code prefix</summary>
    public string? BiasPostalCode2 { get; set; }

    /// <summary>Bias by short postal code</summary>
    public string? BiasPostalCode3 { get; set; }

    /// <summary>Bias by city</summary>
    public string? BiasCity { get; set; }

    /// <summary>Bias by state</summary>
    public string? BiasState { get; set; }

    /// <summary>Bias by state code</summary>
    public string? BiasStateCode { get; set; }

    /// <summary>Filter by PO Box Known values: <c>true</c>, <c>false</c>.</summary>
    public string? IsPobox { get; set; }

    /// <summary>Filter by business address Known values: <c>true</c>, <c>false</c>.</summary>
    public string? IsBusiness { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("query", Query);
        query.Add("dataset", Dataset);
        query.Add("context", Context);
        query.Add("limit", Limit);
        query.Add("bias_lonlat", BiasLonlat);
        query.Add("bias_ip", BiasIp);
        query.Add("box", Box);
        query.Add("postal_code", PostalCode);
        query.Add("postal_code_2", PostalCode2);
        query.Add("postal_code_3", PostalCode3);
        query.Add("city", City);
        query.Add("state", State);
        query.Add("state_code", StateCode);
        query.Add("bias_postal_code", BiasPostalCode);
        query.Add("bias_postal_code_2", BiasPostalCode2);
        query.Add("bias_postal_code_3", BiasPostalCode3);
        query.Add("bias_city", BiasCity);
        query.Add("bias_state", BiasState);
        query.Add("bias_state_code", BiasStateCode);
        query.Add("is_pobox", IsPobox);
        query.Add("is_business", IsBusiness);
    }
}
