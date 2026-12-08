// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Belgium FOD BOSA Address</summary>
/// <remarks>
/// A Belgian address from BeSt Address, the open address register published by FOD BOSA (Federal Public Service Policy and Support), covering Flanders, Wallonia and the Brussels Capital Region. Each address carries its street, house number and, where one exists, box number, the municipality (<c>municipality_id</c> is the NIS code), <c>postcode</c>, <c>region_code</c> and coordinates in both WGS84 (<c>epsg_4326_*</c>, mirrored as numeric <c>latitude</c> and <c>longitude</c>) and Belgian Lambert 72 (<c>epsg_31370_*</c>, in metres). Street, municipality and post town names come in Dutch, French and German. FOD BOSA publishes around 6.6 million current addresses and refreshes them weekly.
///
/// Conventions:
///
/// - One record per address point per language. The API emits an address once for each language in which it has a street name, or, for the few rows with no street name in any language, each language in which it has a municipality name. A bilingual Brussels address therefore exists as both a Dutch and a French record, sharing <c>address_id</c> but differing in <c>id</c>, <c>language</c> and <c>line_1</c>. <c>id</c> is <c>fodbosa_</c> followed by <c>address_id</c>, <c>street_id</c>, <c>municipality_id</c> and the language code, pipe separated (<c>fodbosa_1000000|3048|21007|fr</c>). The resolve endpoints read the trailing language code to find the record.
/// - Every property is always present. A value the register does not hold is an empty string <c>""</c>, never null. <c>latitude</c> and <c>longitude</c> are empty strings when the WGS84 pair does not parse.
/// - <c>line_1</c> is the street name and <c>house_number</c> joined by a space, with the box number appended after <c> - </c> and prefixed <c>bus</c> in Dutch and German or <c>boîte</c> in French: <c>rue Rodenbach 5 - boîte bt08</c>. Absent parts are dropped with their separator. There are no further address lines.
/// - <c>streetname_*</c> and <c>municipality_name_*</c> keep FOD BOSA's casing. <c>postname_*</c> is title cased because the register supplies it in upper case (<c>GENT</c> becomes <c>Gent</c>). The street name inside <c>line_1</c> is normalised further: double quotes and a trailing parenthetical are removed, and in French the leading street type is lower cased, so a <c>streetname_fr</c> of <c>Rue Rodenbach</c> appears in <c>line_1</c> as <c>rue Rodenbach</c>.
/// - Only <c>current</c> addresses are indexed. The register's <c>proposed</c>, <c>retired</c> and <c>rejected</c> records, around 7% of the file, are not served.
/// - FOD BOSA re-surveys address points between vintages, so a coordinate can move by a metre or so between weekly refreshes.
/// </remarks>
public sealed class FodbosaAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Dataset the address originates from. Known values: <c>fodbosa</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Belgium</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>BEL</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>BE</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>de</c>, <c>fr</c>, <c>nl</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>House number, duplicated from <c>house_number</c> for consistency with other datasets. It does not identify the address on its own: boxes on the same number differ only by <c>box_number</c>.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line. Street name, house number and, where present, box number, rendered in the address language.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>X coordinate of the address in the BD72 / Belgian Lambert 72 (EPSG:31370) coordinate system.</summary>
    [JsonPropertyName("epsg_31370_x")]
    public string Epsg31370X { get; set; } = null!;

    /// <summary>Y coordinate of the address in the BD72 / Belgian Lambert 72 (EPSG:31370) coordinate system.</summary>
    [JsonPropertyName("epsg_31370_y")]
    public string Epsg31370Y { get; set; } = null!;

    /// <summary>Latitude of the address in the WGS84 (EPSG:4326) coordinate system. String form of <c>latitude</c>.</summary>
    [JsonPropertyName("epsg_4326_lat")]
    public string Epsg4326Lat { get; set; } = null!;

    /// <summary>Longitude of the address in the WGS84 (EPSG:4326) coordinate system. String form of <c>longitude</c>.</summary>
    [JsonPropertyName("epsg_4326_lon")]
    public string Epsg4326Lon { get; set; } = null!;

    /// <summary>Address local identifier assigned by the data supplier.</summary>
    [JsonPropertyName("address_id")]
    public string AddressId { get; set; } = null!;

    /// <summary>Box or apartment number.</summary>
    [JsonPropertyName("box_number")]
    public string BoxNumber { get; set; } = null!;

    /// <summary>House number.</summary>
    [JsonPropertyName("house_number")]
    public string HouseNumber { get; set; } = null!;

    /// <summary>Municipality local identifier (NIS code) assigned by the data supplier.</summary>
    [JsonPropertyName("municipality_id")]
    public string MunicipalityId { get; set; } = null!;

    /// <summary>Municipality name in German.</summary>
    [JsonPropertyName("municipality_name_de")]
    public string MunicipalityNameDe { get; set; } = null!;

    /// <summary>Municipality name in French.</summary>
    [JsonPropertyName("municipality_name_fr")]
    public string MunicipalityNameFr { get; set; } = null!;

    /// <summary>Municipality name in Dutch.</summary>
    [JsonPropertyName("municipality_name_nl")]
    public string MunicipalityNameNl { get; set; } = null!;

    /// <summary>Postal code. 4 digits, first digit non-zero.</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>Post town name in French.</summary>
    [JsonPropertyName("postname_fr")]
    public string PostnameFr { get; set; } = null!;

    /// <summary>Post town name in Dutch.</summary>
    [JsonPropertyName("postname_nl")]
    public string PostnameNl { get; set; } = null!;

    /// <summary>Street local identifier assigned by the data supplier.</summary>
    [JsonPropertyName("street_id")]
    public string StreetId { get; set; } = null!;

    /// <summary>Street name in German.</summary>
    [JsonPropertyName("streetname_de")]
    public string StreetnameDe { get; set; } = null!;

    /// <summary>Street name in French.</summary>
    [JsonPropertyName("streetname_fr")]
    public string StreetnameFr { get; set; } = null!;

    /// <summary>Street name in Dutch.</summary>
    [JsonPropertyName("streetname_nl")]
    public string StreetnameNl { get; set; } = null!;

    /// <summary>ISO 3166-2 code of the region in which the address is located. One of <c>BE-BRU</c> (Brussels Capital Region), <c>BE-VLG</c> (Flanders) or <c>BE-WAL</c> (Wallonia).</summary>
    [JsonPropertyName("region_code")]
    public string RegionCode { get; set; } = null!;

    /// <summary>Address lifecycle status assigned by the data supplier. Only <c>current</c> addresses are indexed and served, so this is always <c>current</c>. The supplier's remaining codes (<c>proposed</c>, <c>reserved</c>, <c>retired</c>, <c>rejected</c>) are filtered out.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
