// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>AddressBase Core Address</summary>
/// <remarks>
/// An address from Ordnance Survey's AddressBase Core, a flat cut of the approved addresses in Great Britain. Each record is one UPRN drawn from the local authority gazetteers: the National Land and Property Gazetteer for England and Wales, the One Scotland Address Gazetteer for Scotland. It carries the Royal Mail delivery point where one has been matched, property-level coordinates, a classification (<c>classification_code</c>), the key identifiers (<c>uprn</c>, <c>parent_uprn</c>, <c>udprn</c>, <c>usrn</c>, <c>toid</c>), the contributing authority (<c>gss_code</c>), coordinate quality (<c>rpc</c>) and the change the latest supply applied (<c>change_code</c>). Ordnance Survey publishes around 35 million records and refreshes them weekly.
///
/// How it differs from the neighbouring datasets:
///
/// - **AddressBase Premium** (<c>abp</c>) is the full gazetteer: around 40 million UPRNs including historic and provisional records, the local authority address breakdown (<c>pao_*</c>, <c>sao_*</c>), lifecycle (<c>logical_status</c>, <c>blpu_state</c>), Welsh alternatives, the street record and cross references to the Valuation Office Agency and ONS, refreshed every six weeks. AddressBase Core carries none of these. Use it when one approved address per UPRN, with coordinates and a classification, is enough.
/// - **Royal Mail PAF** (<c>paf</c>) lists delivery points only, keyed by UDPRN. AddressBase Core keys on UPRN and also holds non-postal objects (substations, car parks, land parcels, parent shells) with no delivery point. On those records <c>udprn</c> is <c>0</c> and <c>delivery_point_suffix</c> is empty. Where a record matches PAF, <c>ab</c> renders the same <c>line_1</c> to <c>line_3</c> as <c>paf</c> for that UDPRN, bar a handful of records with a trailing range in the building name, which AddressBase Core keeps whole.
/// - The Ordnance Survey end of life notice for autumn 2027 covers AddressBase and AddressBase Plus, not AddressBase Core.
/// </remarks>
public sealed class AbAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>3-letter country code (ISO 3166-1)</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>Indicates the provenance of an address Known values: <c>ab</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Language represented by 2-letter ISO Code (639-1) Known values: <c>en</c>, <c>ar</c>, <c>as</c>, <c>az</c>, <c>be</c>, <c>bg</c>, <c>bn</c>, <c>bs</c>, <c>ca</c>, <c>cs</c>, <c>cy</c>, <c>da</c>, <c>de</c>, <c>el</c>, <c>es</c>, <c>et</c>, <c>eu</c>, <c>fi</c>, <c>fo</c>, <c>fr</c>, <c>ga</c>, <c>gl</c>, <c>gn</c>, <c>he</c>, <c>hi</c>, <c>hr</c>, <c>hu</c>, <c>hy</c>, <c>id</c>, <c>is</c>, <c>it</c>, <c>ja</c>, <c>ka</c>, <c>kk</c>, <c>km</c>, <c>kn</c>, <c>ko</c>, <c>lt</c>, <c>lv</c>, <c>mk</c>, <c>mn</c>, <c>ms</c>, <c>mt</c>, <c>my</c>, <c>nl</c>, <c>no</c>, <c>pl</c>, <c>pt</c>, <c>rm</c>, <c>ro</c>, <c>ru</c>, <c>sk</c>, <c>sl</c>, <c>sq</c>, <c>sr</c>, <c>sv</c>, <c>ta</c>, <c>th</c>, <c>tr</c>, <c>uk</c>, <c>uz</c>, <c>vi</c>, <c>wa</c>, <c>zh</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>First Address Line. Often contains premise and thoroughfare information. In the case of a commercial premise, the first line is always the full name of the registered organisation. Never empty.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second Address Line. Often contains thoroughfare and locality information. May be empty</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Third address line. Takes the address elements left after <c>line_1</c> and <c>line_2</c> are filled; where the address needs more than three lines the remaining elements are joined into <c>line_3</c>, comma separated. May be empty.</summary>
    [JsonPropertyName("line_3")]
    public string Line3 { get; set; } = null!;

    /// <summary>A pre-computed string which sensibly combines the building name, sub-building and building number fields into a single, simple premise string. Ideal if you want to pull premise information and thoroughfare information separately instead of using the address lines.</summary>
    [JsonPropertyName("premise")]
    public string Premise { get; set; } = null!;

    /// <summary>Unique Property Reference Number (UPRN) assigned by the LLPG Custodian or Ordnance Survey.</summary>
    [JsonPropertyName("uprn")]
    public string Uprn { get; set; } = null!;

    /// <summary>Royal Mail's Unique Delivery Point Reference Number (UDPRN). <c>0</c> where the record has no matching PAF delivery point.</summary>
    [JsonPropertyName("udprn")]
    public long Udprn { get; set; }

    /// <summary>UPRN of the parent record where a parent-child relationship exists. Empty where the record has no parent.</summary>
    [JsonPropertyName("parent_uprn")]
    public string ParentUprn { get; set; } = null!;

    /// <summary>Unique Street Reference Number assigned by the Street Name and Numbering Custodian or by Ordnance Survey, depending on the address record.</summary>
    [JsonPropertyName("usrn")]
    public long Usrn { get; set; }

    /// <summary>The Topographic Identifier taken from OS MasterMap Topography Layer. This TOID is assigned to the UPRN by performing a spatial intersection between the two identifiers. It consists of the letters 'osgb' followed by up to sixteen digits. May be empty.</summary>
    [JsonPropertyName("toid")]
    public string Toid { get; set; } = null!;

    /// <summary>A code that describes the classification of the address record to a maximum of a secondary level. The first letter is the primary class (e.g. <c>R</c> residential, <c>C</c> commercial, <c>L</c> land), the second the secondary class (e.g. <c>RD</c> dwelling).</summary>
    [JsonPropertyName("classification_code")]
    public string ClassificationCode { get; set; } = null!;

    /// <summary>A value in metres defining the x location in accordance with the British National Grid.</summary>
    [JsonPropertyName("eastings")]
    public double Eastings { get; set; }

    /// <summary>A value in metres defining the y location in accordance with the British National Grid.</summary>
    [JsonPropertyName("northings")]
    public double Northings { get; set; }

    /// <summary>A value defining the Latitude location in accordance with the ETRS89 coordinate reference system.</summary>
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    /// <summary>A value defining the Longitude location in accordance with the ETRS89 coordinate reference system.</summary>
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    /// <summary>A single attribute containing text concatenation of the address elements separated by a comma.</summary>
    [JsonPropertyName("single_address_line")]
    public string SingleAddressLine { get; set; } = null!;

    /// <summary>Street / Road name for the address record.</summary>
    [JsonPropertyName("street_name")]
    public string StreetName { get; set; } = null!;

    /// <summary>A locality defines an area or geographical identifier within a town, village or hamlet. Locality represents the lower level geographical area. The locality field should be used in conjunction with the town name and street description fields to uniquely identify a geographic area where there may be more than one within an administrative area.</summary>
    [JsonPropertyName("locality")]
    public string Locality { get; set; } = null!;

    /// <summary>Geographical town name assigned by the Local Authority. Note this can differ from the post town assigned by Royal Mail.</summary>
    [JsonPropertyName("town_name")]
    public string TownName { get; set; } = null!;

    /// <summary>A two-character code uniquely identifying an individual delivery point within a postcode, assigned by Royal Mail. May be empty.</summary>
    [JsonPropertyName("delivery_point_suffix")]
    public string DeliveryPointSuffix { get; set; } = null!;

    /// <summary>The town or city in which the Royal Mail sorting office servicing this address record is located.</summary>
    [JsonPropertyName("post_town")]
    public string PostTown { get; set; } = null!;

    /// <summary>The Office for National Statistics Governmental Statistical Service (GSS) code representing the contributing Local Authority.</summary>
    [JsonPropertyName("gss_code")]
    public string GssCode { get; set; } = null!;

    /// <summary>Representative Point Code describes the accuracy of the coordinate that has been allocated to the UPRN as indicated by the Local Authority and enhanced using large scale OS data.</summary>
    [JsonPropertyName("rpc")]
    public long Rpc { get; set; }

    /// <summary>The latest date on which any of the attributes on this record were last changed.</summary>
    [JsonPropertyName("last_update_date")]
    public string LastUpdateDate { get; set; } = null!;

    /// <summary>Third level of geographic area name to record island names where appropriate. May be empty.</summary>
    [JsonPropertyName("island")]
    public string Island { get; set; } = null!;

    /// <summary>The type of change last applied to the record. <c>I</c> insert, <c>U</c> update, <c>D</c> delete. Known values: <c>I</c>, <c>U</c>, <c>D</c>. Others may appear.</summary>
    [JsonPropertyName("change_code")]
    public string ChangeCode { get; set; } = null!;

    /// <summary>The building name is a description applied to a single address or a group of addresses. May be empty.</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    /// <summary>The building number is a number or range of numbers given to a single address or a group of addresses. May be empty.</summary>
    [JsonPropertyName("building_number")]
    public string BuildingNumber { get; set; } = null!;

    /// <summary>The sub-building name and/or number for the address record. May be empty.</summary>
    [JsonPropertyName("sub_building")]
    public string SubBuilding { get; set; } = null!;

    /// <summary>A postcode assigned by Royal Mail for the address record.</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>Text concatenation of 'PO BOX' and the Post Office Box (PO Box) number or 'BFPO' and the British Forces Post Office number. May be empty.</summary>
    [JsonPropertyName("po_box")]
    public string PoBox { get; set; } = null!;

    /// <summary>The organisation name is the business name given, when appropriate, to an address record. May be empty.</summary>
    [JsonPropertyName("organisation")]
    public string Organisation { get; set; } = null!;

    /// <summary>Full country names (ISO 3166)</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Since postal, administrative or traditional counties may not apply to some addresses, the county field is designed to return whatever county data is available. Normally, the postal county is returned. If this is not present, the county field will fall back to the administrative county. If the administrative county is also not present, the county field will fall back to the traditional county. May be empty in cases where no administrative, postal or traditional county is present.</summary>
    [JsonPropertyName("county")]
    public string County { get; set; } = null!;

    /// <summary>The current district/unitary authority to which the postcode has been assigned.</summary>
    [JsonPropertyName("district")]
    public string District { get; set; } = null!;

    /// <summary>The current administrative/electoral area to which the postcode has been assigned. May be empty for a small number of addresses.</summary>
    [JsonPropertyName("ward")]
    public string Ward { get; set; } = null!;

    /// <summary>Traditional counties are provided by the Association of British Counties. It is historical data, and can date from the 1800s. May be empty.</summary>
    [JsonPropertyName("traditional_county")]
    public string TraditionalCounty { get; set; } = null!;

    /// <summary>The current administrative county to which the postcode has been assigned.</summary>
    [JsonPropertyName("administrative_county")]
    public string AdministrativeCounty { get; set; } = null!;

    /// <summary>Postal counties were used for the distribution of mail before the Postcode system was introduced in the 1970s. The Former Postal County was the Administrative County at the time. This data rarely changes. May be empty.</summary>
    [JsonPropertyName("postal_county")]
    public string PostalCounty { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
