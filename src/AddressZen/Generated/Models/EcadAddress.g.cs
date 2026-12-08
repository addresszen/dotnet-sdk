// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Ireland ECAD Address</summary>
/// <remarks>
/// ECAD is the Eircode Address Database. It carries every ECAF postal address element plus GeoDirectory identifiers, building and organisation attributes, administrative area references and An Post sorting information. English and Irish language versions of each address are indexed separately and distinguished by <c>language</c>.
///
/// Unavailable elements are returned as an empty string, never <c>null</c>.
/// </remarks>
public sealed class EcadAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>ecad</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>IRL</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>IE</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Ireland</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>en</c>, <c>ga</c>. Others may appear.</summary>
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

    /// <summary>The seven character Eircode has an A65 F4E2 format. The Eircode is a mandatory address element. The last line of a Postal Address will contain the Eircode, displayed with a space. e.g. <c>A65 F4E2</c>.</summary>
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

    /// <summary>Unique ECAD identifier for the postal address. Up to 10 digits.</summary>
    [JsonPropertyName("ecad_id")]
    public string? EcadId { get; set; }

    /// <summary>GeoDirectory identifier for the organisation. Empty string if the address has no organisation.</summary>
    [JsonPropertyName("organisation_id")]
    public string? OrganisationId { get; set; }

    /// <summary>GeoDirectory identifier for the address point.</summary>
    [JsonPropertyName("address_point_id")]
    public string? AddressPointId { get; set; }

    /// <summary>GeoDirectory identifier for the building.</summary>
    [JsonPropertyName("building_id")]
    public string? BuildingId { get; set; }

    /// <summary>GeoDirectory identifier for the building group. Empty string if the address has no building group.</summary>
    [JsonPropertyName("building_group_id")]
    public string? BuildingGroupId { get; set; }

    /// <summary>GeoDirectory identifier for the primary thoroughfare.</summary>
    [JsonPropertyName("primary_thoroughfare_id")]
    public string? PrimaryThoroughfareId { get; set; }

    /// <summary>GeoDirectory identifier for the secondary thoroughfare. Empty string if the address has no secondary thoroughfare.</summary>
    [JsonPropertyName("secondary_thoroughfare_id")]
    public string? SecondaryThoroughfareId { get; set; }

    /// <summary>GeoDirectory identifier for the primary locality. Empty string if the address has no primary locality.</summary>
    [JsonPropertyName("primary_locality_id")]
    public string? PrimaryLocalityId { get; set; }

    /// <summary>GeoDirectory identifier for the secondary locality. Empty string if the address has no secondary locality.</summary>
    [JsonPropertyName("secondary_locality_id")]
    public string? SecondaryLocalityId { get; set; }

    /// <summary>The name of the post town associated with the premises for postal delivery purposes. Returned in the language given by <c>language</c>, and mirrors <c>tertiary_locality</c> for this dataset.</summary>
    [JsonPropertyName("post_town")]
    public string? PostTown { get; set; }

    /// <summary>GeoDirectory identifier for the post town.</summary>
    [JsonPropertyName("post_town_id")]
    public string? PostTownId { get; set; }

    /// <summary>GeoDirectory identifier for the post county. Empty string if the address has no post county.</summary>
    [JsonPropertyName("post_county_id")]
    public string? PostCountyId { get; set; }

    /// <summary>NUA means "non-unique address".</summary>
    [JsonPropertyName("nua")]
    public bool? Nua { get; set; }

    /// <summary>Gaeltacht refers to a district where the Irish government recognises that the Irish language is the predominant language.</summary>
    [JsonPropertyName("gaeltacht")]
    public bool? Gaeltacht { get; set; }

    /// <summary>Addresses points can assume one of the following values:</summary>
    [JsonPropertyName("address_type")]
    public string? AddressType { get; set; }

    /// <summary>The building type can assume one of the following values:</summary>
    [JsonPropertyName("building_address_type")]
    public string? BuildingAddressType { get; set; }

    /// <summary>The building group type can be:</summary>
    [JsonPropertyName("building_group_address_type")]
    public string? BuildingGroupAddressType { get; set; }

    /// <summary>The locality type can be: - Rural Locality. This is generally a townland. - Industrial Estate. Industrial Estate, Industrial Park, Business Campus, etc. - Shopping District. Shopping Centre. - Housing Estate. Residential Housing Estate. - Village. Based on Census 2011 population &lt; 1,500. - Town. Based on Census 2011 population &gt; 1,500. - Urban Area. Wholly within a village/town/city e.g. Rathmines. - Suburban Locality. This is an area that is both rural and urban, as it is both a townland, and also an area name applied to houses in a town, as the town has extended partially into the townland.</summary>
    [JsonPropertyName("primary_locality_address_type")]
    public string? PrimaryLocalityAddressType { get; set; }

    /// <summary>The locality type can be: - Rural Locality. This is generally a townland. - Industrial Estate. Industrial Estate, Industrial Park, Business Campus, etc. - Shopping District. Shopping Centre. - Housing Estate. Residential Housing Estate. - Village. Based on Census 2011 population &lt; 1,500. - Town. Based on Census 2011 population &gt; 1,500. - Urban Area. Wholly within a village/town/city e.g. Rathmines. - Suburban Locality. This is an area that is both rural and urban, as it is both a townland, and also an area name applied to houses in a town, as the town has extended partially into the townland.</summary>
    [JsonPropertyName("secondary_locality_address_type")]
    public string? SecondaryLocalityAddressType { get; set; }

    /// <summary>Describes the type of building, e.g. detached, semi-detached, bungalow.</summary>
    [JsonPropertyName("building_type")]
    public string? BuildingType { get; set; }

    /// <summary>A Yes/No field, indicating whether or not the building is a holiday home. Empty string if unknown. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("holiday_home")]
    public string? HolidayHome { get; set; }

    /// <summary>A Yes/No field, indicating whether or not the building is under construction. Empty string if unknown. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("under_construction")]
    public string? UnderConstruction { get; set; }

    /// <summary>Can be one of: Known values: <c>R</c>, <c>C</c>, <c>B</c>, <c>U</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("building_use")]
    public string? BuildingUse { get; set; }

    /// <summary>A Yes/No field, indicating whether the building is vacant. Empty string if unknown. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("vacant")]
    public string? Vacant { get; set; }

    /// <summary>A Yes/No field, indicating whether the organisation is vacant. Empty string if unknown or the address has no organisation. Known values: <c>Y</c>, <c>N</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("org_vacant")]
    public string? OrgVacant { get; set; }

    /// <summary>The NACE Code for the Category.</summary>
    [JsonPropertyName("nace_code")]
    public string? NaceCode { get; set; }

    /// <summary>Name of the NACE Category</summary>
    [JsonPropertyName("nace_category")]
    public string? NaceCategory { get; set; }

    /// <summary>Name of local authority</summary>
    [JsonPropertyName("local_authority")]
    public string? LocalAuthority { get; set; }

    /// <summary>Unique Identifier for the Electoral Division, from the 2017 data.</summary>
    [JsonPropertyName("ded_id")]
    public string? DedId { get; set; }

    /// <summary>Unique Identifier for the Small Area, from the 2017 data.</summary>
    [JsonPropertyName("small_area_id")]
    public string? SmallAreaId { get; set; }

    /// <summary>Unique Identifier for the townland, from the 2017 data.</summary>
    [JsonPropertyName("townland_id")]
    public string? TownlandId { get; set; }

    /// <summary>Unique Identifier for the Gaeltacht area, from the 2017 data. There are 7 Gaeltacht areas. Empty string if the address is not in a Gaeltacht.</summary>
    [JsonPropertyName("gaeltacht_id")]
    public string? GaeltachtId { get; set; }

    /// <summary>An Post sorting information.</summary>
    [JsonPropertyName("postaim_presort_61")]
    public string? PostaimPresort61 { get; set; }

    /// <summary>An Post sorting information.</summary>
    [JsonPropertyName("postaim_presort_152")]
    public string? PostaimPresort152 { get; set; }

    /// <summary>An Post publicity post zone information.</summary>
    [JsonPropertyName("publicity_post_zone")]
    public string? PublicityPostZone { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
