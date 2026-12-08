// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>HERE Address</summary>
/// <remarks>
/// An address from HERE Technologies' map data, covering 230 countries and territories across twelve regional datasets named in <c>dataset</c>. Each address carries its address lines, house number (<c>address</c>), street name, HERE's administrative hierarchy (<c>order1_name</c>, <c>order2_name</c>, <c>order8_name</c>, <c>builtup_name</c>), a postal code where the country has one, display and delivery coordinates and, where HERE holds them, the building, unit, level and unit name. Depth varies by country, from building level down to region level only. HERE refreshes the data quarterly.
///
/// Conventions:
///
/// - A record is one of four kinds, named after the dataset in <c>id</c>: <c>ap</c> an address point, <c>ar</c> an address range, <c>poi</c> a point of interest, <c>loc</c> a locality. Postal Addressing records are <c>pap</c> and <c>par</c>.
/// - <c>id</c> is the dataset, the kind, HERE's key and the language code. A range id carries a further segment holding the interpolated house number (<c>herewe_ar|74024700!27769096|8|de</c>).
/// - Text fields are empty strings, never null. Coordinates are empty strings when absent.
/// - Only <c>line_1</c> and <c>line_2</c> are ever populated. <c>line_1</c> is the building name line where the record has one, otherwise the street line. Ranges, points of interest and localities produce at most one line.
/// - Casing is as HERE ships it. Only the Postal Addressing fields are title cased.
/// - <c>language</c> is the ISO 639-1 code for the record. A street named in more than one language yields one record per language, identical but for the language segment of <c>id</c>.
/// </remarks>
public sealed class HereAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Three character country code based on ISO Standard 3166.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>HERE regional dataset the address was sourced from. Known values: <c>herewe</c>, <c>heret</c>, <c>heresa</c>, <c>hereo</c>, <c>herena</c>, <c>heremeas</c>, <c>heremea</c>, <c>herem</c>, <c>herei</c>, <c>herehk</c>, <c>hereee</c>, <c>hereap</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>ISO 639-1 language code of the record, mapped down from HERE's three-letter code. Taken from the address point, the road for a range, the point of interest or the administrative place for a locality.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>First address line.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Third address line. Always the empty string <c>""</c> for HERE records, which produce at most two lines.</summary>
    [JsonPropertyName("line_3")]
    public string Line3 { get; set; } = null!;

    /// <summary>Fourth address line. Always the empty string <c>""</c> for HERE records, which produce at most two lines.</summary>
    [JsonPropertyName("line_4")]
    public string Line4 { get; set; } = null!;

    /// <summary>Fifth address line. Always the empty string <c>""</c> for HERE records, which produce at most two lines.</summary>
    [JsonPropertyName("line_5")]
    public string Line5 { get; set; } = null!;

    /// <summary>Address / House Number uniquely identifying the address along the specified road link.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    [JsonPropertyName("delivery_latitude")]
    public Scalar DeliveryLatitude { get; set; }

    [JsonPropertyName("delivery_longitude")]
    public Scalar DeliveryLongitude { get; set; }

    /// <summary>Name of the Building to which the Point Address is associated.</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The full spelling of the street name, including Prefix, Base Name, Suffix, Street Type, and Direction on Sign.</summary>
    [JsonPropertyName("street_name")]
    public string StreetName { get; set; } = null!;

    /// <summary>Full postal code; could be numeric or alphanumeric postal code.</summary>
    [JsonPropertyName("postal_code")]
    public string PostalCode { get; set; } = null!;

    /// <summary>Identifies the highest administrative level in which a country can be subdivided.</summary>
    [JsonPropertyName("order1_name")]
    public string Order1Name { get; set; } = null!;

    /// <summary>Identifies an intermediate administrative level of a country and is a sub-division of an Order-1 area. Only countries with a five (or more) level administrative hierarchy have Order-2 administrative levels defined. This feature can be used for destination selection and map display.</summary>
    [JsonPropertyName("order2_name")]
    public string Order2Name { get; set; } = null!;

    /// <summary>Identifies the lowest level of the country's administrative hierarchy that is present country-wide. (No gaps exist in the coverage.)</summary>
    [JsonPropertyName("order8_name")]
    public string Order8Name { get; set; } = null!;

    /// <summary>Identifies the lowest administrative level for a country. This level does not cover the entire country, (as opposed to the Order-8 Area level which does cover the entire country). This feature should be used in conjunction with Zone and Order-8 Area for destination selection. The Built-up Area polygon, as published in RDF_CARTO, can also be used for map display.</summary>
    [JsonPropertyName("builtup_name")]
    public string BuiltupName { get; set; } = null!;

    /// <summary>Name of the point of interest. Populated for point of interest records only.</summary>
    [JsonPropertyName("poi_name")]
    public string PoiName { get; set; } = null!;

    /// <summary>Name of the Building associated with a Micro Point Address.</summary>
    [JsonPropertyName("building_unit_name")]
    public string BuildingUnitName { get; set; } = null!;

    /// <summary>Name of floor or level within a building associated with a Micro Point Address.</summary>
    [JsonPropertyName("level_name")]
    public string LevelName { get; set; } = null!;

    /// <summary>Name of the unit (suite, etc) associated with a Micro Point Address.</summary>
    [JsonPropertyName("unit_name")]
    public string UnitName { get; set; } = null!;

    /// <summary>Additional address or building information.</summary>
    [JsonPropertyName("suppl_address_info")]
    public string SupplAddressInfo { get; set; } = null!;

    /// <summary>Name of the group of buildings with which the address is associated.</summary>
    [JsonPropertyName("building_grp_name")]
    public string BuildingGrpName { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
