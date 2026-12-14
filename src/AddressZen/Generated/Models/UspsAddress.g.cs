// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>USPS Address</summary>
/// <remarks>
/// The USPS ZIP + 4 record backing a <c>usps</c> address.
/// Carries the complete USPS field set for the delivery point, including elements the standard address format does not expose.
/// </remarks>
public sealed class UspsAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Identifies the address as sourced from USPS Known values: <c>usps</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>American Samoa</c>, <c>Federated States of Micronesia</c>, <c>Guam</c>, <c>Marshall Islands</c>, <c>Northern Mariana Islands</c>, <c>Palau</c>, <c>Puerto Rico</c>, <c>United States</c>, <c>United States Virgin Islands</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3-letter country code (ISO 3166-1) Known values: <c>ASM</c>, <c>FSM</c>, <c>GUM</c>, <c>MHL</c>, <c>MNP</c>, <c>PLW</c>, <c>PRI</c>, <c>USA</c>, <c>VIR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2-letter country code (ISO 3166-1) Known values: <c>AS</c>, <c>FM</c>, <c>GU</c>, <c>MH</c>, <c>MP</c>, <c>PR</c>, <c>PW</c>, <c>US</c>, <c>VI</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2-letter ISO Code (639-1) Known values: <c>en</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>A house, rural route, contract box or Post Office Box number. The numeric or alphanumeric component of an address preceding the street name. Often referred to as house number.</summary>
    [JsonPropertyName("primary_number")]
    public string PrimaryNumber { get; set; } = null!;

    /// <summary>Number of the subunit, apartment, suite etc</summary>
    [JsonPropertyName("secondary_number")]
    public string SecondaryNumber { get; set; } = null!;

    /// <summary>4-digit ZIP add-on code.</summary>
    [JsonPropertyName("plus_4_code")]
    public string Plus4Code { get; set; } = null!;

    /// <summary>The primary delivery line (usually the street address) of the address.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Secondary delivery line of the address. Typically populated if the first line is the firm or building name.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Last line of the address comprising city, state, ZIP Code and ZIP+4</summary>
    [JsonPropertyName("last_line")]
    public string LastLine { get; set; } = null!;

    /// <summary>A 5-digit code that identifies a specific geographic delivery area. ZIP Codes can represent an area within a state, or a single building or company that has a very high mail volume.</summary>
    [JsonPropertyName("zip_code")]
    public string ZipCode { get; set; } = null!;

    /// <summary>Nine-digit code that identifies a small geographic delivery area that is serviceable by a single carrier; appears in the last line of the address on a mail piece.</summary>
    [JsonPropertyName("zip_plus_4_code")]
    public string ZipPlus4Code { get; set; } = null!;

    /// <summary>Field that contains a number that uniquely identifies a record; used to identify the base record to which an add or delete transaction is being directed. The Update Key Number field is used only when applying transactions to the base file; it is not used in address matching and remains fixed for the life of the record. The field is alphanumeric and consists of the database segment code (V1, V2, W1, W2, X1, X2, Y1, Y2, Z1 or Z2) and eight characters containing an alphanumeric value ranging from 00000001 to AAAAAAAA.</summary>
    [JsonPropertyName("update_key_number")]
    public string UpdateKeyNumber { get; set; } = null!;

    /// <summary>An alphabetic value that identifies the type of data in the record. - G = General delivery (5-Digit ZIP, ZIP + 4 and Carrier Route products) - H = High-rise (ZIP + 4 only) - F = Firm (ZIP + 4 only) - S = Street (5-Digit ZIP, ZIP + 4 and Carrier Route products) - P = PO Box (5-Digit ZIP, ZIP + 4 and Carrier Route products) - R = Rural route/contract (5-Digit ZIP, ZIP + 4 and Carrier Route products) - M = Multi-carrier (Carrier Route product only) Known values: <c>G</c>, <c>H</c>, <c>F</c>, <c>S</c>, <c>P</c>, <c>R</c>, <c>M</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("record_type_code")]
    public string RecordTypeCode { get; set; } = null!;

    /// <summary>A 4-character ID identifying the postal route for the address. The first character indicates the route type. Specifically: - "B" indicates PO Box - "H" indicates highway - "C" indicates city - "G" indicates general - "R" indicates rural</summary>
    [JsonPropertyName("carrier_route_id")]
    public string CarrierRouteId { get; set; } = null!;

    /// <summary>A geographic direction that precedes the street name.</summary>
    [JsonPropertyName("street_pre_directional_abbreviation")]
    public string StreetPreDirectionalAbbreviation { get; set; } = null!;

    /// <summary>The official name of a street as assigned by a local governing authority. The Street Name field contains only the street name and does not include directionals (EAST, WEST, etc.) or suffixes (ST, DR, BLVD, etc.). This element may also contain literals, such as PO BOX, GENERAL DELIVERY, USS, PSC or UNIT.</summary>
    [JsonPropertyName("street_name")]
    public string StreetName { get; set; } = null!;

    /// <summary>Code that is the standard USPS abbreviation for the trailing designator in a street address.</summary>
    [JsonPropertyName("street_suffix_abbreviation")]
    public string StreetSuffixAbbreviation { get; set; } = null!;

    /// <summary>A geographic direction that follows the street name.</summary>
    [JsonPropertyName("street_post_directional_abbreviation")]
    public string StreetPostDirectionalAbbreviation { get; set; } = null!;

    /// <summary>The name of a company, building, apartment complex, shopping center or other distinguishing secondary address information. This field is normally used with firm and highrise records but may also contain literals such as “Postmaster” or “United States Postal Service.”</summary>
    [JsonPropertyName("building_or_firm_name")]
    public string BuildingOrFirmName { get; set; } = null!;

    /// <summary>A descriptive code used to identify the type of address secondary range information in the Address Secondary Range field. This code may be useful in address matching, e.g., the secondary address numbers may indicate apartment, suite or trailer numbers.</summary>
    [JsonPropertyName("address_secondary_abbreviation")]
    public string AddressSecondaryAbbreviation { get; set; } = null!;

    /// <summary>Code that specifies whether a record is a base (preferred) or alternate record. Base records (represented as "B") can represent a range of addresses or an individual address, such as a firm record, while alternate records (represented as "A") are individual delivery points. Base records are generally preferred over alternate records. Government deliveries will only be listed on alternate records with the appropriate government building indicator (federal, state or city) set. Known values: <c>A</c>, <c>B</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("base_alternate_code")]
    public string BaseAlternateCode { get; set; } = null!;

    /// <summary>The Locatable Address Conversion Service (LACS) indicator describes records that have been converted to the LACS system (a product/system in a different USPS® product line that allows mailers to identify and convert a rural route address to a city-style address). Rural route and some city addresses are being modified to city-style addresses so that emergency services (e.g., ambulances, police) can find these addresses more efficiently. - L = LACS address: The old (usually rural-route) address that has been converted for the LACS system. - Blank = Not applicable Known values: <c>""</c>, <c>L</c>. Others may appear.</summary>
    [JsonPropertyName("lacs_status_indicator")]
    public string LacsStatusIndicator { get; set; } = null!;

    /// <summary>An alphabetic value that identifies the type of government agency at the delivery point and/or whether a firm is the only delivery at an address. For this purpose, "address" is defined as the complete delivery line (e.g., complete street address and, if included as part of the firm record, the secondary abbreviation and/or address secondary number). - A = City government building - alternates only - B = Federal government building - alternates only - C = State government building - alternates only - D = Firm only - base and alternates - E = City government building and firm only - alternates only - F = Federal government building and firm only - alternates only - G = State government building and firm only - alternates only Known values: <c>""</c>, <c>A</c>, <c>B</c>, <c>C</c>, <c>D</c>, <c>E</c>, <c>F</c>, <c>G</c>. Others may appear.</summary>
    [JsonPropertyName("government_building_indicator")]
    public string GovernmentBuildingIndicator { get; set; } = null!;

    /// <summary>A 2-character abbreviation for the name of a state, U.S. territory or armed forces ZIP Code designation. If APO/FPO/DPO, then the state abbreviation will be “AA,” “AE” or “AP.”</summary>
    [JsonPropertyName("state_abbreviation")]
    public string StateAbbreviation { get; set; } = null!;

    /// <summary>Full name of a state, U.S. territory or armed forces ZIP Code designation.</summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = null!;

    /// <summary>Municipality City State Key. Currently blank.</summary>
    [JsonPropertyName("municipality_city_state_key")]
    public string MunicipalityCityStateKey { get; set; } = null!;

    /// <summary>An index to the City State file that provides the urbanization name for this delivery range.</summary>
    [JsonPropertyName("urbanization_city_state_key")]
    public string UrbanizationCityStateKey { get; set; } = null!;

    /// <summary>In the Carrier Route, Five-Digit ZIP Code, Delivery Statistics and ZIP + 4 products, an index to the City State product record that provides the preferred last-line name for this address range. In the City State product, the preferred last line city/state key contains the key value of a City State product record that has the default preferred or alternate preferred last-line key for a given ZIP Code.</summary>
    [JsonPropertyName("preferred_last_line_city_state_key")]
    public string PreferredLastLineCityStateKey { get; set; } = null!;

    /// <summary>The name of the county or parish in which the 5-digit ZIP Code resides. If APO/FPO/DPO, then the county name will be blank.</summary>
    [JsonPropertyName("county")]
    public string County { get; set; } = null!;

    /// <summary>A valid city name for mailing purposes; appears in the last line of an address on a mail piece.</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>A standard 13-character abbreviation for a city/state name. This field is only used for names that are greater than 13 characters in length and have a city/state mailing name indicator of "Y." If the field is longer than 13 characters and the city/state mailing name indicator is "N," the field will be blank.</summary>
    [JsonPropertyName("city_abbreviation")]
    public string CityAbbreviation { get; set; } = null!;

    /// <summary>Field that contains the default preferred or alternate preferred last-line name for a ZIP Code.</summary>
    [JsonPropertyName("preferred_city")]
    public string PreferredCity { get; set; } = null!;

    /// <summary>The type of locale identified in the city/state name. The facility may be a USPS facility, such as a post office, station or branch, or it may be a non-postal place name. City/state name facility codes include the following: - B = Branch - C = Community post office (CPO) - N = Non-postal community name, former USPS facility or place name - P = Post Office - S = Station - U = Urbanization Known values: <c>B</c>, <c>C</c>, <c>N</c>, <c>P</c>, <c>S</c>, <c>U</c>, <c>Y</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("city_state_name_facility_code")]
    public string CityStateNameFacilityCode { get; set; } = null!;

    /// <summary>A field that describes the type of ZIP area that a 5-digit ZIP Code serves, e.g., a single educational institution, post office boxes only or a single address that has unusually high mail volume or many different addresses. - M = Military ZIP Code - P = ZIP Code having only Post Office Boxes - U = Unique ZIP Code (ZIP assigned to a single organization) - Blank = Standard ZIP with many addresses assigned to it Known values: <c>""</c>, <c>M</c>, <c>P</c>, <c>U</c>. Others may appear.</summary>
    [JsonPropertyName("zip_classification_code")]
    public string ZipClassificationCode { get; set; } = null!;

    /// <summary>Specifies whether or not the city state name can be used as a last line of address on a mail piece. - "Y = City/state name is a USPS-approved mailing name." - "N = City/state name is not approved for mailing purposes."</summary>
    [JsonPropertyName("city_state_mailing_name_indicator")]
    public string CityStateMailingNameIndicator { get; set; } = null!;

    /// <summary>Identifies where automation Carrier Route rates are available and where the commingling of automation and non-automation mail, including Enhanced Carrier Routes and 5-digit presort, on the same pallet or in the same container is allowed.</summary>
    [JsonPropertyName("carrier_route_rate_sortation")]
    public string CarrierRouteRateSortation { get; set; } = null!;

    /// <summary>A code assigned to Postal Service facilities (primarily Post Offices) to collect cost and statistical data and compile revenue and expense data. Returned as an integer, so leading zeros are dropped: pad to 6 digits to recover the code. An empty string if not available.</summary>
    [JsonPropertyName("finance_number")]
    public Scalar FinanceNumber { get; set; }

    /// <summary>A standard value identifying a geographic area within the United States served by a member of the U.S. House of Representatives, returned as an integer, e.g. <c>12</c>. An empty string for APO/FPO/DPO addresses and for states with a single at-large member.</summary>
    [JsonPropertyName("congressional_district_number")]
    public Scalar CongressionalDistrictNumber { get; set; }

    /// <summary>The 3-digit Federal Information Processing Standard (FIPS) code of the county or parish within its state. In Alaska it identifies a region within the state. Returned as an integer, so leading zeros are dropped: <c>61</c> is FIPS code <c>061</c>. Pad to 3 digits to recover the code. An empty string for APO/FPO/DPO addresses whose record type is "S", "H" or "F".</summary>
    [JsonPropertyName("county_number")]
    public Scalar CountyNumber { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
