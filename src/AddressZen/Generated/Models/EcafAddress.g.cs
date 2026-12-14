// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Ireland ECAF Address</summary>
/// <remarks>
/// ECAF is the Eircode Address File, which holds one record per Irish postal address. English and Irish language versions of each address are indexed separately and distinguished by <c>language</c>.
///
/// Unavailable elements are returned as an empty string, never <c>null</c>. ECAF carries no coordinates, so <c>longitude</c> and <c>latitude</c> are always empty strings - use <c>EcadAddress</c> for geolocated Irish addresses.
/// </remarks>
public sealed class EcafAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>ecaf</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>3-letter country code (ISO 3166-1) Known values: <c>IRL</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2-letter country code (ISO 3166-1) Known values: <c>IE</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Ireland</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Language represented by 2-letter ISO Code (639-1) Known values: <c>en</c>, <c>ga</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Address Line 1</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Address Line 2</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Address Line 3</summary>
    [JsonPropertyName("line_3")]
    public string Line3 { get; set; } = null!;

    /// <summary>Address Line 4</summary>
    [JsonPropertyName("line_4")]
    public string Line4 { get; set; } = null!;

    /// <summary>Address Line 5</summary>
    [JsonPropertyName("line_5")]
    public string Line5 { get; set; } = null!;

    /// <summary>Address Line 6</summary>
    [JsonPropertyName("line_6")]
    public string Line6 { get; set; } = null!;

    /// <summary>Address Line 7</summary>
    [JsonPropertyName("line_7")]
    public string Line7 { get; set; } = null!;

    /// <summary>Address Line 8</summary>
    [JsonPropertyName("line_8")]
    public string Line8 { get; set; } = null!;

    /// <summary>Address Line 9</summary>
    [JsonPropertyName("line_9")]
    public string Line9 { get; set; } = null!;

    /// <summary>The department or division within an organisation, e.g. <c>Accounts Department</c>. If the department element exists, then the organisation must also exist.</summary>
    [JsonPropertyName("department")]
    public string Department { get; set; } = null!;

    /// <summary>Organisation name, e.g. <c>Oak Tree Limited</c>.</summary>
    [JsonPropertyName("organisation")]
    public string Organisation { get; set; } = null!;

    /// <summary>The sub-building refers to an apartment, flat or unit within a building, e.g. <c>Flat 1</c>.</summary>
    [JsonPropertyName("sub_building_name")]
    public string SubBuildingName { get; set; } = null!;

    /// <summary>The name given to the building, e.g. <c>Rose Cottage</c>. Prepended by sub building, if any, when the sub building does not appear on a line to itself. The building name is omitted if it is the same as either the Organisation or Building Group.</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    /// <summary>A number associated with the whole building. The building number may have a numeric and an alphanumeric component, which are concatenated e.g. 2A, or alternatively will have a simple building number or a complex building number. The building number always relates to the whole building and not a sub-unit within it. A complex building number may be one of the following: - Dual. Two numbers separated by '/' e.g. 63/64 = 63, 64 - Sequence. An odd or even sequence of numbers with lower and upper bound separated by an underscore '_' e.g. <c>1_5</c> = 1,3,5 and <c>2_6</c> = 2,4,6 - Range. A range of consecutive numbers with lower and upper bound separated by a dash '-' e.g. <c>63-66</c> = 63, 64, 65, 66 The building number never appears on a line by itself and can prepend Building Group, Primary Thoroughfare or Primary Locality.</summary>
    [JsonPropertyName("building_number")]
    public string BuildingNumber { get; set; } = null!;

    /// <summary>A building group is a collection of buildings with a collective name, located on or near the same thoroughfare, e.g. <c>Marrian Terrace</c>.</summary>
    [JsonPropertyName("building_group")]
    public string BuildingGroup { get; set; } = null!;

    /// <summary>The name of the thoroughfare on which premises are located, e.g. <c>Griffith Road</c>. It may appear on a line by itself or be appended to either a sub building or building number.</summary>
    [JsonPropertyName("primary_thoroughfare")]
    public string PrimaryThoroughfare { get; set; } = null!;

    /// <summary>It is never present without a primary thoroughfare. The primary thoroughfare is dependent on the secondary thoroughfare and appears before the secondary thoroughfare in any address.</summary>
    [JsonPropertyName("secondary_thoroughfare")]
    public string SecondaryThoroughfare { get; set; } = null!;

    /// <summary>First locality elements which can refer to areas, districts, industrial estates, towns, etc.</summary>
    [JsonPropertyName("primary_locality")]
    public string PrimaryLocality { get; set; } = null!;

    /// <summary>Never present without a primary locality. The secondary locality has a wider geographic scope than the primary locality.</summary>
    [JsonPropertyName("secondary_locality")]
    public string SecondaryLocality { get; set; } = null!;

    /// <summary>Also known as the Post Town.</summary>
    [JsonPropertyName("tertiary_locality")]
    public string TertiaryLocality { get; set; } = null!;

    /// <summary>One of the 26 Counties in the Republic of Ireland. These counties are sub-national divisions used for the purposes of administrative, geographical and political demarcation. Post County is the County associated with the Post Town, not the geographic county in which the building is located. The Post County is normally used as part of the Postal Address with some exceptions e.g. Dublin Postal Districts where the Post County is not used and some Post Towns (e.g. Tipperary, Kildare, etc.) that have the same name as the Post County.</summary>
    [JsonPropertyName("post_county")]
    public string PostCounty { get; set; } = null!;

    /// <summary>The seven-character Eircode has an A65 F4E2 format. The Eircode is a mandatory address element. The last line of a Postal Address will contain the Eircode, displayed with a space. e.g. <c>A65 F4E2</c>.</summary>
    [JsonPropertyName("eircode")]
    public string Eircode { get; set; } = null!;

    /// <summary>The address reference is the An Post GeoDirectory address reference identifier used by the Universal Service Provider.</summary>
    [JsonPropertyName("address_reference")]
    public string AddressReference { get; set; } = null!;

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The unique identifier in the ECAF is the <c>ecaf_id</c>. This unique identifier allows each address in the ECAF to be uniquely identified. It can also be used as an index once the data has been imported into a relational database. This is a numeric field that can store values from 0 to 2,147,483,647. It is represented as a number up to 10 digits long. All other fields in ECAF are alphanumeric.</summary>
    [JsonPropertyName("ecaf_id")]
    public string? EcafId { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
