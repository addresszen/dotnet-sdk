// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Canada NAR Address</summary>
/// <remarks>
/// A Canadian civic address from the National Address Register (NAR), published by Statistics Canada under the Statistics Canada Open Licence. Each address carries its civic number, street, municipality, province and postal code, a point coordinate, and its census subdivision, federal electoral district and economic region, in English and French. Statistics Canada publishes around 17.2 million addresses and refreshes them annually. 99.5% carry a full postal code and 95.7% carry a latitude and longitude.
///
/// Conventions:
///
/// - One record per address. <c>id</c> is <c>cannar_</c> followed by <c>addr_guid</c>, a pipe and the language code (<c>cannar_&lt;addr_guid&gt;|en</c>). The suffix selects the English or French form of the record, so preserve it verbatim when resolving an address.
/// - <c>language</c> is <c>en</c> or <c>fr</c>. The API derives it rather than reading it from the file: a French street type gives <c>fr</c>, and the types both languages share (<c>AV</c>, <c>PROM</c>, <c>ROUTE</c>, <c>RTE</c>) give <c>fr</c> in Quebec and New Brunswick and <c>en</c> elsewhere. An address appears under one language only. There is no paired English and French copy of the same record. The <c>csd_*</c>, <c>fed_*</c> and <c>er_*</c> name pairs are returned in both languages whatever the record's <c>language</c>.
/// - <c>line_1</c> is the number and street. A hyphen joins the apartment or suite number to the civic number (<c>306-1 Finch Bay</c>). A letter civic number suffix joins without a space (<c>5A</c>), a numeric one with a space (<c>1 1/2</c>). The street comes from the <c>mail_street_*</c> fields where <c>mail_street_name</c> is present and from the <c>official_street_*</c> fields otherwise. In English the street type follows the name (<c>Iron Horse Dr</c>), except <c>Route</c>, which precedes it. In French the type is lower cased and precedes the name (<c>rue d'Andermatt</c>).
/// - <c>line_2</c> carries the PO Box or Rural Route line from <c>bu_n_civic_add</c> (<c>PO Box 377</c>, <c>RR 4</c>). There is no third line. <c>address</c> is the number component of <c>line_1</c> on its own, apartment included (<c>5A</c>, <c>306-1</c>).
/// - The API title cases <c>mail_street_name</c>, <c>mail_street_type</c>, <c>mail_mun_name</c> and <c>official_street_type</c>. Every other text field is as Statistics Canada ships it, so <c>mail_prov_abvn</c>, <c>mail_postal_code</c>, <c>mail_street_dir</c> and <c>official_street_dir</c> stay upper case and the <c>csd_*</c>, <c>fed_*</c> and <c>er_*</c> names keep their supplied case.
/// - No field is null. A value absent upstream is an empty string <c>""</c>, including <c>latitude</c> and <c>longitude</c> where the location has no coordinate.
/// - <c>latitude</c> and <c>longitude</c> repeat <c>reppoint_latitude</c> and <c>reppoint_longitude</c>: the WGS84 representative point of the location record, shared by every address at the same <c>loc_guid</c>. <c>bg_x</c> and <c>bg_y</c> are the building's coordinates in EPSG:3347, returned as strings.
/// </remarks>
public sealed class CannarAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>cannar</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Canada</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>CAN</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>CA</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>en</c>, <c>fr</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>House number, prefixed with the apartment or suite number and a hyphen where one is present. E.g. <c>1425</c> or <c>10-123 1/2</c>.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line. House number and street.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line. Carries the PO Box or Rural Route delivery information where present.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>Globally unique identifier for location.</summary>
    [JsonPropertyName("loc_guid")]
    public string LocGuid { get; set; } = null!;

    /// <summary>Globally unique identifier for address.</summary>
    [JsonPropertyName("addr_guid")]
    public string AddrGuid { get; set; } = null!;

    /// <summary>Apartment or suite number.</summary>
    [JsonPropertyName("apt_no_label")]
    public string AptNoLabel { get; set; } = null!;

    /// <summary>The building number assigned to the address.</summary>
    [JsonPropertyName("civic_no")]
    public string CivicNo { get; set; } = null!;

    /// <summary>A suffix attached to the civic number. E.g. <c>A</c> or <c>1/2</c>.</summary>
    [JsonPropertyName("civic_no_suffix")]
    public string CivicNoSuffix { get; set; } = null!;

    /// <summary>Official street name.</summary>
    [JsonPropertyName("official_street_name")]
    public string OfficialStreetName { get; set; } = null!;

    /// <summary>Official street designator. E.g. <c>St</c>, <c>Ave</c>.</summary>
    [JsonPropertyName("official_street_type")]
    public string OfficialStreetType { get; set; } = null!;

    /// <summary>Official street direction. E.g. <c>N</c>, <c>SE</c>.</summary>
    [JsonPropertyName("official_street_dir")]
    public string OfficialStreetDir { get; set; } = null!;

    /// <summary>Province code. E.g. <c>59</c> for British Columbia.</summary>
    [JsonPropertyName("prov_code")]
    public string ProvCode { get; set; } = null!;

    /// <summary>Census subdivision English name.</summary>
    [JsonPropertyName("csd_eng_name")]
    public string CsdEngName { get; set; } = null!;

    /// <summary>Census subdivision French name.</summary>
    [JsonPropertyName("csd_fre_name")]
    public string CsdFreName { get; set; } = null!;

    /// <summary>English code indicating the type of Census Subdivision.</summary>
    [JsonPropertyName("csd_type_eng_code")]
    public string CsdTypeEngCode { get; set; } = null!;

    /// <summary>French code indicating the type of Census Subdivision.</summary>
    [JsonPropertyName("csd_type_fre_code")]
    public string CsdTypeFreCode { get; set; } = null!;

    /// <summary>Name of the street used in the mailing address.</summary>
    [JsonPropertyName("mail_street_name")]
    public string MailStreetName { get; set; } = null!;

    /// <summary>Designator of the street used in the mailing address.</summary>
    [JsonPropertyName("mail_street_type")]
    public string MailStreetType { get; set; } = null!;

    /// <summary>Direction of the street used in the mailing address.</summary>
    [JsonPropertyName("mail_street_dir")]
    public string MailStreetDir { get; set; } = null!;

    /// <summary>Municipality name used in the mailing address.</summary>
    [JsonPropertyName("mail_mun_name")]
    public string MailMunName { get; set; } = null!;

    /// <summary>Province abbreviation used in the mailing address.</summary>
    [JsonPropertyName("mail_prov_abvn")]
    public string MailProvAbvn { get; set; } = null!;

    /// <summary>Postal code used in the mailing address. Returned as supplied by the provider, without a space between the forward sortation area and local delivery unit.</summary>
    [JsonPropertyName("mail_postal_code")]
    public string MailPostalCode { get; set; } = null!;

    /// <summary>Legal Subdivision number within the Dominion Land Survey system for the address location.</summary>
    [JsonPropertyName("bg_dls_lsd")]
    public string BgDlsLsd { get; set; } = null!;

    /// <summary>Quarter section within a section of the Dominion Land Survey system for the address location.</summary>
    [JsonPropertyName("bg_dls_qtr")]
    public string BgDlsQtr { get; set; } = null!;

    /// <summary>Section number within a township of the Dominion Land Survey system for the address location.</summary>
    [JsonPropertyName("bg_dls_sctn")]
    public string BgDlsSctn { get; set; } = null!;

    /// <summary>Township number within the Dominion Land Survey system for the address location.</summary>
    [JsonPropertyName("bg_dls_twnshp")]
    public string BgDlsTwnshp { get; set; } = null!;

    /// <summary>Range number within a meridian of the Dominion Land Survey system for the address location.</summary>
    [JsonPropertyName("bg_dls_rng")]
    public string BgDlsRng { get; set; } = null!;

    /// <summary>Meridian number within the Dominion Land Survey system for the address location.</summary>
    [JsonPropertyName("bg_dls_mrd")]
    public string BgDlsMrd { get; set; } = null!;

    /// <summary>X coordinate of the building in the EPSG:3347 projected grid, in metres, returned as a string.</summary>
    [JsonPropertyName("bg_x")]
    public string BgX { get; set; } = null!;

    /// <summary>Y coordinate of the building in the EPSG:3347 projected grid, in metres, returned as a string.</summary>
    [JsonPropertyName("bg_y")]
    public string BgY { get; set; } = null!;

    /// <summary>Additional delivery information for the mailing address, such as a PO Box or Rural Route. Upper cased, with the first <c>BOX</c> token recased to <c>Box</c> (<c>PO Box 377</c>).</summary>
    [JsonPropertyName("bu_n_civic_add")]
    public string BuNCivicAdd { get; set; } = null!;

    /// <summary>Building usage code.</summary>
    [JsonPropertyName("bu_use")]
    public string BuUse { get; set; } = null!;

    /// <summary>Unique identifier code for a Census Subdivision (CSD).</summary>
    [JsonPropertyName("csd_code")]
    public string CsdCode { get; set; } = null!;

    /// <summary>Unique identifier code for a federal electoral district.</summary>
    [JsonPropertyName("fed_code")]
    public string FedCode { get; set; } = null!;

    /// <summary>Name of the federal electoral district in English.</summary>
    [JsonPropertyName("fed_eng_name")]
    public string FedEngName { get; set; } = null!;

    /// <summary>Name of the federal electoral district in French.</summary>
    [JsonPropertyName("fed_fre_name")]
    public string FedFreName { get; set; } = null!;

    /// <summary>Unique identifier code for an economic region.</summary>
    [JsonPropertyName("er_code")]
    public string ErCode { get; set; } = null!;

    /// <summary>Name of the economic region in English.</summary>
    [JsonPropertyName("er_eng_name")]
    public string ErEngName { get; set; } = null!;

    /// <summary>Name of the economic region in French.</summary>
    [JsonPropertyName("er_fre_name")]
    public string ErFreName { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("reppoint_latitude")]
    public Scalar ReppointLatitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("reppoint_longitude")]
    public Scalar ReppointLongitude { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
