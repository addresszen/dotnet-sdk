// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Austria BEV Address</summary>
/// <remarks>
/// An address from the Adressregister, Austria's official address register published by the Bundesamt für Eich- und Vermessungswesen (BEV) under Open Government Data Austria.
///
/// One record per building at an address: the address (<c>adrcd</c>) is joined to its building (<c>subcd</c>, <c>objektnummer</c>), municipality, locality, street and census district lookups.
///
/// Field names follow the German source. House numbers are decomposed into up to four number/letter/connector parts (<c>hausnrzahl1</c>-<c>hausnrzahl4</c>) and supplied pre-combined (<c>hnr_adr_zusammen</c>, <c>hnr_geb_zusammen</c>, <c>address</c>). Values sourced from list columns (<c>kgnr</c>, <c>objfunktkennziffer</c>) are returned comma-separated.
/// </remarks>
public sealed class BevAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>bev</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Austria</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>AUT</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>AT</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>de</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Complete house number: <c>hnr_adr_zusammen</c> combined with <c>hnr_geb_zusammen</c>.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line. The building or farmstead name (<c>hofname</c>) where one is present, otherwise the street line (street name plus <c>address</c>).</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line. The street line (street name plus <c>address</c>) where <c>line_1</c> holds the building name.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>Unique identifier of the address</summary>
    [JsonPropertyName("adrcd")]
    public string Adrcd { get; set; } = null!;

    /// <summary>Comma-separated cadastral numbers (Katastralgemeindenummer) of the land parcels associated with the address</summary>
    [JsonPropertyName("kgnr")]
    public string Kgnr { get; set; } = null!;

    /// <summary>Municipality unique identifier</summary>
    [JsonPropertyName("gkz")]
    public string Gkz { get; set; } = null!;

    /// <summary>Locality unique identifier</summary>
    [JsonPropertyName("okz")]
    public string Okz { get; set; } = null!;

    /// <summary>Postal code</summary>
    [JsonPropertyName("plz")]
    public string Plz { get; set; } = null!;

    /// <summary>Street unique identifier</summary>
    [JsonPropertyName("skz")]
    public string Skz { get; set; } = null!;

    /// <summary>Census district unique identifier</summary>
    [JsonPropertyName("zaehlsprengel")]
    public string Zaehlsprengel { get; set; } = null!;

    /// <summary>Text before house number</summary>
    [JsonPropertyName("hausnrtext")]
    public string Hausnrtext { get; set; } = null!;

    /// <summary>House number part 1</summary>
    [JsonPropertyName("hausnrzahl1")]
    public long Hausnrzahl1 { get; set; }

    /// <summary>House letter part 1</summary>
    [JsonPropertyName("hausnrbuchstabe1")]
    public string Hausnrbuchstabe1 { get; set; } = null!;

    /// <summary>House number connector 1. <c>-</c> indicates <c>hausnrzahl1</c> to <c>hausnrzahl2</c> is a range.</summary>
    [JsonPropertyName("hausnrverbindung1")]
    public string Hausnrverbindung1 { get; set; } = null!;

    [JsonPropertyName("hausnrzahl2")]
    public Scalar Hausnrzahl2 { get; set; }

    /// <summary>House letter part 2</summary>
    [JsonPropertyName("hausnrbuchstabe2")]
    public string Hausnrbuchstabe2 { get; set; } = null!;

    /// <summary>House number range scheme (even, odd, all or not specified), as German source text</summary>
    [JsonPropertyName("hausnrbereich")]
    public string Hausnrbereich { get; set; } = null!;

    /// <summary>Complete house number of the address (combination of house number parts and letters)</summary>
    [JsonPropertyName("hnr_adr_zusammen")]
    public string HnrAdrZusammen { get; set; } = null!;

    /// <summary>Parcel number used as an address when no house number is present. <c>0</c> where unused.</summary>
    [JsonPropertyName("gnradresse")]
    public long Gnradresse { get; set; }

    /// <summary>Name of building or building complex (e.g. farmstead), title cased</summary>
    [JsonPropertyName("hofname")]
    public string Hofname { get; set; } = null!;

    /// <summary>Easting / X coordinate in the coordinate reference system given by <c>epsg</c></summary>
    [JsonPropertyName("rw")]
    public string Rw { get; set; } = null!;

    /// <summary>Northing / Y coordinate in the coordinate reference system given by <c>epsg</c></summary>
    [JsonPropertyName("hw")]
    public string Hw { get; set; } = null!;

    /// <summary>Coordinate reference system identifier for <c>rw</c> and <c>hw</c></summary>
    [JsonPropertyName("epsg")]
    public long Epsg { get; set; }

    /// <summary>Coordinate accuracy level (building level, parcel level, etc.)</summary>
    [JsonPropertyName("quelladresse")]
    public string Quelladresse { get; set; } = null!;

    /// <summary>Coordinate determination method (DKM, surveying office, municipality, etc.)</summary>
    [JsonPropertyName("bestimmungsart")]
    public string Bestimmungsart { get; set; } = null!;

    /// <summary>Subcode to distinguish multiple buildings at the same address</summary>
    [JsonPropertyName("subcd")]
    public string Subcd { get; set; } = null!;

    /// <summary>Object number of the building</summary>
    [JsonPropertyName("objektnummer")]
    public string Objektnummer { get; set; } = null!;

    /// <summary>Comma-separated building function codes for the building (e.g. <c>01</c> pharmacy, <c>04</c> fire department, <c>08</c> school, <c>99</c> no function assigned)</summary>
    [JsonPropertyName("objfunktkennziffer")]
    public string Objfunktkennziffer { get; set; } = null!;

    /// <summary><c>1</c> where this is the primary address for the associated building, <c>0</c> otherwise</summary>
    [JsonPropertyName("hauptadresse")]
    public long Hauptadresse { get; set; }

    /// <summary>House number connector 2</summary>
    [JsonPropertyName("hausnrverbindung2")]
    public string Hausnrverbindung2 { get; set; } = null!;

    [JsonPropertyName("hausnrzahl3")]
    public Scalar Hausnrzahl3 { get; set; }

    /// <summary>House letter part 3</summary>
    [JsonPropertyName("hausnrbuchstabe3")]
    public string Hausnrbuchstabe3 { get; set; } = null!;

    /// <summary>House number connector 3</summary>
    [JsonPropertyName("hausnrverbindung3")]
    public string Hausnrverbindung3 { get; set; } = null!;

    [JsonPropertyName("hausnrzahl4")]
    public Scalar Hausnrzahl4 { get; set; }

    /// <summary>House letter part 4</summary>
    [JsonPropertyName("hausnrbuchstabe4")]
    public string Hausnrbuchstabe4 { get; set; } = null!;

    /// <summary>Building description</summary>
    [JsonPropertyName("hausnrgebaeudebez")]
    public string Hausnrgebaeudebez { get; set; } = null!;

    /// <summary>Complete building designation (combination of house number and building designation)</summary>
    [JsonPropertyName("hnr_geb_zusammen")]
    public string HnrGebZusammen { get; set; } = null!;

    /// <summary>Code indicating the primary use or function of the building (e.g. <c>01</c> one apartment, <c>02</c> two or more apartments, <c>05</c> office building)</summary>
    [JsonPropertyName("eigenschaft")]
    public string Eigenschaft { get; set; } = null!;

    /// <summary>Name of the municipality</summary>
    [JsonPropertyName("gemeindename")]
    public string Gemeindename { get; set; } = null!;

    /// <summary>Name of the locality</summary>
    [JsonPropertyName("ortsname")]
    public string Ortsname { get; set; } = null!;

    /// <summary>Name of the street</summary>
    [JsonPropertyName("strassenname")]
    public string Strassenname { get; set; } = null!;

    /// <summary>Street type (e.g. "Allee", "Strasse")</summary>
    [JsonPropertyName("strassennamenzusatz")]
    public string Strassennamenzusatz { get; set; } = null!;

    /// <summary>Indicates whether the street type is included in the street name</summary>
    [JsonPropertyName("szusadrbest")]
    public long Szusadrbest { get; set; }

    /// <summary>Postal town name</summary>
    [JsonPropertyName("zustellort")]
    public string Zustellort { get; set; } = null!;

    /// <summary>Postal town identifier</summary>
    [JsonPropertyName("zustellort_id")]
    public string ZustellortId { get; set; } = null!;

    /// <summary>Name of the census district</summary>
    [JsonPropertyName("zaehlsprengelname")]
    public string Zaehlsprengelname { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
