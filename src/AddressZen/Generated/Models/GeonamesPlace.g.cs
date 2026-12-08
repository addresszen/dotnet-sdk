// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>GeoNames Place</summary>
/// <remarks>
/// The GeoNames record backing a place, as indexed.
///
/// Only administrative divisions (feature class <c>A</c>) and capital or seat-of-administration cities (feature codes <c>PPLC</c> and <c>PPLA*</c>) are indexed. Historical features (feature codes ending in <c>H</c>) are excluded.
/// </remarks>
public sealed class GeonamesPlace : IPlaceNative
{
    /// <summary>Unique place ID</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Indicates the provenance of a place Known values: <c>geonames</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Unique identifier for GeoNames place</summary>
    [JsonPropertyName("geonameid")]
    public int Geonameid { get; set; }

    /// <summary>Place name (UTF8)</summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>Place name (ASCII). Empty string if not available</summary>
    [JsonPropertyName("asciiname")]
    public string Asciiname { get; set; } = null!;

    /// <summary>List of alternate names for the place</summary>
    [JsonPropertyName("alternatenames")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Alternatenames { get; set; } = [];

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>en</c>, <c>ar</c>, <c>as</c>, <c>az</c>, <c>be</c>, <c>bg</c>, <c>bn</c>, <c>bs</c>, <c>ca</c>, <c>cs</c>, <c>cy</c>, <c>da</c>, <c>de</c>, <c>el</c>, <c>es</c>, <c>et</c>, <c>eu</c>, <c>fi</c>, <c>fo</c>, <c>fr</c>, <c>ga</c>, <c>gl</c>, <c>gn</c>, <c>he</c>, <c>hi</c>, <c>hr</c>, <c>hu</c>, <c>hy</c>, <c>id</c>, <c>is</c>, <c>it</c>, <c>ja</c>, <c>ka</c>, <c>kk</c>, <c>km</c>, <c>kn</c>, <c>ko</c>, <c>lt</c>, <c>lv</c>, <c>mk</c>, <c>mn</c>, <c>ms</c>, <c>mt</c>, <c>my</c>, <c>nl</c>, <c>no</c>, <c>pl</c>, <c>pt</c>, <c>rm</c>, <c>ro</c>, <c>ru</c>, <c>sk</c>, <c>sl</c>, <c>sq</c>, <c>sr</c>, <c>sv</c>, <c>ta</c>, <c>th</c>, <c>tr</c>, <c>uk</c>, <c>uz</c>, <c>vi</c>, <c>wa</c>, <c>zh</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>GeoNames single letter feature class (http://www.geonames.org/export/codes.html). Only two are indexed Known values: <c>A</c>, <c>P</c>. Others may appear.</summary>
    [JsonPropertyName("feature_class")]
    public string FeatureClass { get; set; } = null!;

    /// <summary>Full GeoNames feature code (http://www.geonames.org/export/codes.html)</summary>
    [JsonPropertyName("feature_code")]
    public string FeatureCode { get; set; } = null!;

    /// <summary>2 letter ISO country code. Empty string if not available</summary>
    [JsonPropertyName("country_code")]
    public string CountryCode { get; set; } = null!;

    /// <summary>3 letter ISO country code derived from <c>country_code</c>. Empty string if the country cannot be resolved</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>List of other country codes mapping to this place</summary>
    [JsonPropertyName("cc2")]
    [JsonConverter(typeof(Json.LenientListConverter<string>))]
    public IReadOnlyList<string> Cc2 { get; set; } = [];

    /// <summary>Name of first administrative area. Empty string if not available</summary>
    [JsonPropertyName("admin1_name")]
    public string Admin1Name { get; set; } = null!;

    /// <summary>GeoName ID for first administrative area</summary>
    [JsonPropertyName("admin1_geonameid")]
    public int? Admin1Geonameid { get; set; }

    /// <summary>Fipscode (subject to change to iso code)</summary>
    [JsonPropertyName("admin1_code")]
    public string Admin1Code { get; set; } = null!;

    /// <summary>Name of second administrative area. Empty string if not available</summary>
    [JsonPropertyName("admin2_name")]
    public string Admin2Name { get; set; } = null!;

    /// <summary>GeoName ID for second administrative area</summary>
    [JsonPropertyName("admin2_geonameid")]
    public int? Admin2Geonameid { get; set; }

    /// <summary>Code for the second administrative division</summary>
    [JsonPropertyName("admin2_code")]
    public string Admin2Code { get; set; } = null!;

    /// <summary>Code for third level administrative division</summary>
    [JsonPropertyName("admin3_code")]
    public string Admin3Code { get; set; } = null!;

    /// <summary>Code for fourth level administrative division</summary>
    [JsonPropertyName("admin4_code")]
    public string Admin4Code { get; set; } = null!;

    /// <summary>Population at place. Represented as a string as it can be larger than a 32 bit integer</summary>
    [JsonPropertyName("population")]
    public string Population { get; set; } = null!;

    /// <summary>Elevation in metres. <c>null</c> if not available</summary>
    [JsonPropertyName("elevation")]
    public int? Elevation { get; set; }

    /// <summary>Digital elevation model (srtm3 or gtopo30), average elevation in metres</summary>
    [JsonPropertyName("dem")]
    public int? Dem { get; set; }

    /// <summary>The IANA timezone ID. Empty string if not available</summary>
    [JsonPropertyName("timezone")]
    public string Timezone { get; set; } = null!;

    /// <summary>Date the GeoNames record was last modified</summary>
    [JsonPropertyName("modification_date")]
    public string ModificationDate { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
