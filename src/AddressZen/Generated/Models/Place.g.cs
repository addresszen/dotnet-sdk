// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Place</summary>
/// <remarks>
/// A geographical place: an administrative division, capital or seat of administration city drawn from GeoNames. <c>GET /places</c> returns a suggestion for each match and <c>GET /places/{place}</c> resolves a suggestion id to the full place. <c>native</c> holds the underlying GeoNames record.
/// </remarks>
public sealed class Place
{
    /// <summary>Globally unique internally generated identifier for a place</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Indicates the provenance of a place. Known values: <c>geonames</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Place name</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>Longer form description of the place.</summary>
    [JsonPropertyName("descriptive_name")]
    public string DescriptiveName { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1)</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>en</c>, <c>ar</c>, <c>as</c>, <c>az</c>, <c>be</c>, <c>bg</c>, <c>bn</c>, <c>bs</c>, <c>ca</c>, <c>cs</c>, <c>cy</c>, <c>da</c>, <c>de</c>, <c>el</c>, <c>es</c>, <c>et</c>, <c>eu</c>, <c>fi</c>, <c>fo</c>, <c>fr</c>, <c>ga</c>, <c>gl</c>, <c>gn</c>, <c>he</c>, <c>hi</c>, <c>hr</c>, <c>hu</c>, <c>hy</c>, <c>id</c>, <c>is</c>, <c>it</c>, <c>ja</c>, <c>ka</c>, <c>kk</c>, <c>km</c>, <c>kn</c>, <c>ko</c>, <c>lt</c>, <c>lv</c>, <c>mk</c>, <c>mn</c>, <c>ms</c>, <c>mt</c>, <c>my</c>, <c>nl</c>, <c>no</c>, <c>pl</c>, <c>pt</c>, <c>rm</c>, <c>ro</c>, <c>ru</c>, <c>sk</c>, <c>sl</c>, <c>sq</c>, <c>sr</c>, <c>sv</c>, <c>ta</c>, <c>th</c>, <c>tr</c>, <c>uk</c>, <c>uz</c>, <c>vi</c>, <c>wa</c>, <c>zh</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>Native representation of a place</summary>
    [JsonPropertyName("native")]
    [JsonConverter(typeof(Json.LenientObjectConverter<IPlaceNative>))]
    public IPlaceNative? Native { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
