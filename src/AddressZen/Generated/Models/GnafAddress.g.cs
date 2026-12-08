// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Australia G-NAF Address</summary>
/// <remarks>
/// An Australian address from the Geocoded National Address File (G-NAF), published by Geoscape. Covers Australia and the external territories of Cocos (Keeling) Islands, Christmas Island and Norfolk Island.
///
/// Every attribute is always present. The API returns fields with no value as an empty string <c>""</c>.
///
/// The API returns attributes sourced from a one-to-many table (address aliases, site geocodes, locality aliases, street locality aliases) as a single comma separated string, with one element per related record. Related lists share an ordering, so the nth element of each describes the same record.
/// </remarks>
public sealed class GnafAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>gnaf</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Australia</c>, <c>Cocos (Keeling) Islands</c>, <c>Christmas Island</c>, <c>Norfolk Island</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>AUS</c>, <c>CCK</c>, <c>CXR</c>, <c>NFK</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>AU</c>, <c>CC</c>, <c>CX</c>, <c>NF</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>First address line. The building name where one is recorded, otherwise the street line.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line. The street line where <c>line_1</c> carries a building name.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>en</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Address / House Number uniquely identifying the address along the specified street. For a ranged address this is the number matched from the query, not the whole range.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The Persistent Identifier is unique to the real world feature this record represents.</summary>
    [JsonPropertyName("address_detail_pid")]
    public string AddressDetailPid { get; set; } = null!;

    /// <summary>ISO 8601 date-time this record was created.</summary>
    [JsonPropertyName("date_created")]
    public string DateCreated { get; set; } = null!;

    /// <summary>ISO 8601 date-time this record was last modified (not retired/recreated in line with ICSM standard).</summary>
    [JsonPropertyName("date_last_modified")]
    public string DateLastModified { get; set; } = null!;

    /// <summary>ISO 8601 date-time this record was retired.</summary>
    [JsonPropertyName("date_retired")]
    public string DateRetired { get; set; } = null!;

    /// <summary>Combines both building/property name fields. Field length: up to 200 alphanumeric characters (AS4590:2006 5.7).</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    /// <summary>Lot number prefix. Field length: up to two alphanumeric characters (AS4590:2006 5.8.1).</summary>
    [JsonPropertyName("lot_number_prefix")]
    public string LotNumberPrefix { get; set; } = null!;

    /// <summary>Lot number. Field length: up to five alphanumeric characters (AS4590:2006 5.8.1).</summary>
    [JsonPropertyName("lot_number")]
    public string LotNumber { get; set; } = null!;

    /// <summary>Lot number suffix. Field length: up to two alphanumeric characters (AS4590:2006 5.8.1).</summary>
    [JsonPropertyName("lot_number_suffix")]
    public string LotNumberSuffix { get; set; } = null!;

    /// <summary>Specification of the type of a separately identifiable portion within a building/complex. Field Length: up to seven upper case alpha characters (AS4590:2006 5.5.1.1).</summary>
    [JsonPropertyName("flat_type_code")]
    public string FlatTypeCode { get; set; } = null!;

    /// <summary>Flat/unit number prefix. Field length: up to two alphanumeric characters (AS4590:2006 5.5.1.2).</summary>
    [JsonPropertyName("flat_number_prefix")]
    public string FlatNumberPrefix { get; set; } = null!;

    [JsonPropertyName("flat_number")]
    public Scalar FlatNumber { get; set; }

    /// <summary>Flat/unit number suffix. Field length: up to two alphanumeric characters (AS4590:2006 5.5.1.2).</summary>
    [JsonPropertyName("flat_number_suffix")]
    public string FlatNumberSuffix { get; set; } = null!;

    /// <summary>Level type. Field length: up to four alphanumeric characters (AS4590:2006 5.5.2.1).</summary>
    [JsonPropertyName("level_type_code")]
    public string LevelTypeCode { get; set; } = null!;

    /// <summary>Level number prefix. Field length: up to two alphanumeric characters (AS4590:2006 5.5.2.2).</summary>
    [JsonPropertyName("level_number_prefix")]
    public string LevelNumberPrefix { get; set; } = null!;

    [JsonPropertyName("level_number")]
    public Scalar LevelNumber { get; set; }

    /// <summary>Level number suffix. Field length: up to two alphanumeric characters (AS4590:2006 5.5.2.2).</summary>
    [JsonPropertyName("level_number_suffix")]
    public string LevelNumberSuffix { get; set; } = null!;

    /// <summary>Prefix for the first (or only) number in range. Field length: up to three uppercase alphanumeric characters (AS4590:2006 5.5.3.1).</summary>
    [JsonPropertyName("number_first_prefix")]
    public string NumberFirstPrefix { get; set; } = null!;

    [JsonPropertyName("number_first")]
    public Scalar NumberFirst { get; set; }

    /// <summary>Suffix for the first (or only) number in range. Field length: up to two uppercase alphanumeric characters (AS4590:2006 5.5.3.1).</summary>
    [JsonPropertyName("number_first_suffix")]
    public string NumberFirstSuffix { get; set; } = null!;

    /// <summary>Prefix for the last number in range. Field length: up to three uppercase alphanumeric characters (AS4590:2006 5.5.3.2).</summary>
    [JsonPropertyName("number_last_prefix")]
    public string NumberLastPrefix { get; set; } = null!;

    [JsonPropertyName("number_last")]
    public Scalar NumberLast { get; set; }

    /// <summary>Suffix for the last number in range. Field length: up to two uppercase alphanumeric characters (AS4590:2006 5.5.3.2).</summary>
    [JsonPropertyName("number_last_suffix")]
    public string NumberLastSuffix { get; set; } = null!;

    /// <summary>Identifier of the street locality this address sits on. Not mandatory - some G-NAF records do not require a street (e.g. a remote rural property).</summary>
    [JsonPropertyName("street_locality_pid")]
    public string StreetLocalityPid { get; set; } = null!;

    /// <summary>A = Alias record, P = Principal record.</summary>
    [JsonPropertyName("alias_principal")]
    public string AliasPrincipal { get; set; } = null!;

    /// <summary>Postcodes are optional as prescribed by AS4819 and AS4590:2006 5.13.</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>Private street information. This is not broken up into name/type/suffix. Field length: up to 75 alphanumeric characters. This is not currently populated.</summary>
    [JsonPropertyName("private_street")]
    public string PrivateStreet { get; set; } = null!;

    /// <summary>Generic parcel id field derived from the Geoscape Australia's Cadastre parcel where available.</summary>
    [JsonPropertyName("legal_parcel_id")]
    public string LegalParcelId { get; set; } = null!;

    [JsonPropertyName("confidence")]
    public Scalar Confidence { get; set; }

    /// <summary>Binary indicator of the level of geocoding this address has. e.g. 0 = 000 = (No geocode), 1 = 001 = (No Locality geocode, No Street geocode, Address geocode), etc.</summary>
    [JsonPropertyName("level_geocoded_code")]
    public long LevelGeocodedCode { get; set; }

    /// <summary>Indicator that identifies if the address is P (Primary) or S (secondary).</summary>
    [JsonPropertyName("primary_secondary")]
    public string PrimarySecondary { get; set; } = null!;

    /// <summary>Comma separated alias types for this address (e.g. "Synonym"), one per alias record.</summary>
    [JsonPropertyName("alias_type_code")]
    public string AliasTypeCode { get; set; } = null!;

    /// <summary>Unique abbreviation for the geocode type of the default geocode.</summary>
    [JsonPropertyName("geocode_type_code")]
    public string GeocodeTypeCode { get; set; } = null!;

    [JsonPropertyName("default_latitude")]
    public Scalar DefaultLatitude { get; set; }

    [JsonPropertyName("default_longitude")]
    public Scalar DefaultLongitude { get; set; }

    /// <summary>The code indicating the type of change, for example, LOC-STN for locality name and street name change.</summary>
    [JsonPropertyName("address_change_type_code")]
    public string AddressChangeTypeCode { get; set; } = null!;

    /// <summary>Code for the 2016 mesh block match e.g. 1.</summary>
    [JsonPropertyName("mb_2016_match_code")]
    public string Mb2016MatchCode { get; set; } = null!;

    /// <summary>Code for the 2021 mesh block match e.g. 1.</summary>
    [JsonPropertyName("mb_2021_match_code")]
    public string Mb2021MatchCode { get; set; } = null!;

    /// <summary>Address type (e.g. "Postal", "Physical").</summary>
    [JsonPropertyName("address_type")]
    public string AddressType { get; set; } = null!;

    /// <summary>Address site name. Field length: 200 alphanumeric characters.</summary>
    [JsonPropertyName("address_site_name")]
    public string AddressSiteName { get; set; } = null!;

    /// <summary>Comma separated identifiers relating to each geocoded site (e.g. "Transformer 75658"), one per site geocode record.</summary>
    [JsonPropertyName("geocode_site_name")]
    public string GeocodeSiteName { get; set; } = null!;

    /// <summary>Comma separated abbreviations for each site geocode feature (e.g. "PRCL") (SAWG 7.4.1), one per site geocode record.</summary>
    [JsonPropertyName("site_geocode_type_code")]
    public string SiteGeocodeTypeCode { get; set; } = null!;

    /// <summary>Comma separated spatial precision of each site geocode, expressed as a number in the range 1 (unique identification of feature) to 6 (feature associated to region i.e. postcode).</summary>
    [JsonPropertyName("reliability_code")]
    public string ReliabilityCode { get; set; } = null!;

    /// <summary>Comma separated measurements (metres) of each site geocode from other geocodes associated with the same address persistent identifier.</summary>
    [JsonPropertyName("site_boundary_extent")]
    public string SiteBoundaryExtent { get; set; } = null!;

    /// <summary>Comma separated planimetric accuracy of each site geocode.</summary>
    [JsonPropertyName("site_planimetric_accuracy")]
    public string SitePlanimetricAccuracy { get; set; } = null!;

    /// <summary>Comma separated elevation of each site geocode. This field is not currently populated.</summary>
    [JsonPropertyName("elevation")]
    public string Elevation { get; set; } = null!;

    /// <summary>Comma separated longitude of each site geocode (GDA2020).</summary>
    [JsonPropertyName("site_longitude")]
    public string SiteLongitude { get; set; } = null!;

    /// <summary>Comma separated latitude of each site geocode (GDA2020).</summary>
    [JsonPropertyName("site_latitude")]
    public string SiteLatitude { get; set; } = null!;

    [JsonPropertyName("geocode_type_priority_order")]
    public Scalar GeocodeTypePriorityOrder { get; set; }

    /// <summary>Comma separated priority order of each site geocode type, 1 (most precise) to 29 (least precise), one per site geocode record.</summary>
    [JsonPropertyName("site_geocode_priority_order")]
    public string SiteGeocodePriorityOrder { get; set; } = null!;

    /// <summary>The name of the locality or suburb.</summary>
    [JsonPropertyName("locality_name")]
    public string LocalityName { get; set; } = null!;

    /// <summary>Required to differentiate localities of the same name within a state.</summary>
    [JsonPropertyName("primary_postcode")]
    public string PrimaryPostcode { get; set; } = null!;

    /// <summary>Describes the class of locality (e.g. Gazetted, topographic feature etc.). Lookup to locality class.</summary>
    [JsonPropertyName("locality_class_code")]
    public string LocalityClassCode { get; set; } = null!;

    [JsonPropertyName("locality_gnaf_reliability_code")]
    public Scalar LocalityGnafReliabilityCode { get; set; }

    /// <summary>Comma separated alias names for the locality or suburb.</summary>
    [JsonPropertyName("locality_alias_name")]
    public string LocalityAliasName { get; set; } = null!;

    /// <summary>Comma separated postcodes, one per locality alias.</summary>
    [JsonPropertyName("locality_alias_postcode")]
    public string LocalityAliasPostcode { get; set; } = null!;

    /// <summary>Comma separated alias type codes, one per locality alias.</summary>
    [JsonPropertyName("locality_alias_type_code")]
    public string LocalityAliasTypeCode { get; set; } = null!;

    [JsonPropertyName("locality_planimetric_accuracy")]
    public Scalar LocalityPlanimetricAccuracy { get; set; }

    [JsonPropertyName("locality_latitude")]
    public Scalar LocalityLatitude { get; set; }

    [JsonPropertyName("locality_longitude")]
    public Scalar LocalityLongitude { get; set; }

    /// <summary>The 2016 mesh block code.</summary>
    [JsonPropertyName("mb_2016_code")]
    public string Mb2016Code { get; set; } = null!;

    /// <summary>The 2021 mesh block code.</summary>
    [JsonPropertyName("mb_2021_code")]
    public string Mb2021Code { get; set; } = null!;

    /// <summary>Comma separated join type codes, one per primary/secondary link on this address. Each is 1 OR 2 when the root address:-</summary>
    [JsonPropertyName("ps_join_type_code")]
    public string PsJoinTypeCode { get; set; } = null!;

    /// <summary>The state or territory name, title cased. E.g. Tasmania.</summary>
    [JsonPropertyName("state_name")]
    public string StateName { get; set; } = null!;

    /// <summary>The state or territory abbreviation.</summary>
    [JsonPropertyName("state_abbreviation")]
    public string StateAbbreviation { get; set; } = null!;

    /// <summary>Defines whether this street represents a confirmed or unconfirmed street.</summary>
    [JsonPropertyName("street_class_code")]
    public string StreetClassCode { get; set; } = null!;

    /// <summary>Street name. e.g. "Barney".</summary>
    [JsonPropertyName("street_name")]
    public string StreetName { get; set; } = null!;

    /// <summary>The street type code. e.g. "Street".</summary>
    [JsonPropertyName("street_type_code")]
    public string StreetTypeCode { get; set; } = null!;

    /// <summary>The street suffix code. e.g. "West".</summary>
    [JsonPropertyName("street_suffix_code")]
    public string StreetSuffixCode { get; set; } = null!;

    [JsonPropertyName("gnaf_street_confidence")]
    public Scalar GnafStreetConfidence { get; set; }

    [JsonPropertyName("street_locality_gnaf_reliability_code")]
    public Scalar StreetLocalityGnafReliabilityCode { get; set; }

    /// <summary>Comma separated street alias names. e.g. "Poplar".</summary>
    [JsonPropertyName("street_locality_alias_street_name")]
    public string StreetLocalityAliasStreetName { get; set; } = null!;

    /// <summary>Comma separated street type codes, one per street alias. e.g. "Place".</summary>
    [JsonPropertyName("street_locality_alias_street_type_code")]
    public string StreetLocalityAliasStreetTypeCode { get; set; } = null!;

    /// <summary>Comma separated street suffix codes, one per street alias. e.g. "West".</summary>
    [JsonPropertyName("street_locality_alias_street_suffix_code")]
    public string StreetLocalityAliasStreetSuffixCode { get; set; } = null!;

    /// <summary>Comma separated alias type codes, one per street alias.</summary>
    [JsonPropertyName("street_locality_alias_type_code")]
    public string StreetLocalityAliasTypeCode { get; set; } = null!;

    [JsonPropertyName("street_locality_boundary_extent")]
    public Scalar StreetLocalityBoundaryExtent { get; set; }

    [JsonPropertyName("street_locality_planimetric_accuracy")]
    public Scalar StreetLocalityPlanimetricAccuracy { get; set; }

    [JsonPropertyName("street_locality_latitude")]
    public Scalar StreetLocalityLatitude { get; set; }

    [JsonPropertyName("street_locality_longitude")]
    public Scalar StreetLocalityLongitude { get; set; }

    /// <summary>Abbreviation of the street type. e.g. "St".</summary>
    [JsonPropertyName("street_type_name")]
    public string StreetTypeName { get; set; } = null!;

    /// <summary>Comma separated abbreviations of the street type, one per street alias. e.g. "St".</summary>
    [JsonPropertyName("street_locality_alias_street_type_name")]
    public string StreetLocalityAliasStreetTypeName { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
