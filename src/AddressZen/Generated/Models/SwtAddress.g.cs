// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Switzerland and Liechtenstein Address</summary>
/// <remarks>
/// An address in the Swisstopo dataset, which covers Switzerland and Liechtenstein.
///
/// Fields are grouped by the upstream Swisstopo product they come from: the building address directory (<c>gebaeudeadressverzeichnis</c>), the street directory (<c>strassenverzeichnis</c>) and the official directory of towns and cities (<c>amtovz</c>).
///
/// Records marked as multilingual upstream are split into one address per street name, so <c>language</c> identifies the language of the street name.
/// </remarks>
public sealed class SwtAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>swt</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Switzerland</c>, <c>Liechtenstein</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>CHE</c>, <c>LIE</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>CH</c>, <c>LI</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>de</c>, <c>fr</c>, <c>it</c>, <c>rm</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Canton name, in the language of the address (e.g. <c>"Basel-Stadt"</c>, <c>"Grigioni"</c>, <c>"Grischun"</c>). For Liechtenstein addresses this is the district.</summary>
    [JsonPropertyName("canton")]
    public string Canton { get; set; } = null!;

    /// <summary>House number. Same value as <c>adr_number</c>.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line. The building name where present, otherwise the street name and house number.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line. The street name and house number where <c>line_1</c> holds a building name.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>Federal building address identifier (Eidgenössischer Gebäudeadressidentifikator).</summary>
    [JsonPropertyName("adr_egaid")]
    public long AdrEgaid { get; set; }

    /// <summary>Federal street identifier (Eidgenössischer Strassenidentifikator). Joins the address to the street directory.</summary>
    [JsonPropertyName("str_esid")]
    public long StrEsid { get; set; }

    /// <summary>Federal building identifier (Eidgenössischer Gebäudeidentifikator).</summary>
    [JsonPropertyName("bdg_egid")]
    public long BdgEgid { get; set; }

    /// <summary>Entrance identifier within the building.</summary>
    [JsonPropertyName("adr_edid")]
    public long AdrEdid { get; set; }

    /// <summary>Street name label. For French and Italian addresses the leading street type is lowercased (e.g. <c>"rue de la Gare"</c>).</summary>
    [JsonPropertyName("stn_label")]
    public string StnLabel { get; set; } = null!;

    /// <summary>House/address number (e.g. <c>"12"</c>, <c>"12A"</c>).</summary>
    [JsonPropertyName("adr_number")]
    public string AdrNumber { get; set; } = null!;

    /// <summary>Building category from the Federal Building and Dwelling Register (GWR), e.g. <c>"residential"</c>, <c>"non_residential"</c>.</summary>
    [JsonPropertyName("bdg_category")]
    public string BdgCategory { get; set; } = null!;

    /// <summary>Building name.</summary>
    [JsonPropertyName("bdg_name")]
    public string BdgName { get; set; } = null!;

    /// <summary>Postal code and locality label (e.g. <c>"8001 Zürich"</c>).</summary>
    [JsonPropertyName("zip_label")]
    public string ZipLabel { get; set; } = null!;

    /// <summary>Federal municipality number assigned by the Federal Statistical Office (FSO/BFS).</summary>
    [JsonPropertyName("com_fosnr")]
    public long ComFosnr { get; set; }

    /// <summary>Municipality name.</summary>
    [JsonPropertyName("com_name")]
    public string ComName { get; set; } = null!;

    /// <summary>Canton abbreviation (e.g. <c>"ZH"</c>, <c>"BE"</c>).</summary>
    [JsonPropertyName("com_canton")]
    public string ComCanton { get; set; } = null!;

    /// <summary>Address status from the GWR, e.g. <c>"real"</c>, <c>"projected"</c>.</summary>
    [JsonPropertyName("adr_status")]
    public string AdrStatus { get; set; } = null!;

    /// <summary>Whether the address is an official address.</summary>
    [JsonPropertyName("adr_official")]
    public bool AdrOfficial { get; set; }

    /// <summary>Date the address record was last modified, formatted <c>DD.MM.YYYY</c>.</summary>
    [JsonPropertyName("adr_modified")]
    public string AdrModified { get; set; } = null!;

    /// <summary>Easting coordinate of the address in the Swiss coordinate system CH1903+/LV95 (EPSG:2056), in metres.</summary>
    [JsonPropertyName("adr_easting")]
    public string AdrEasting { get; set; } = null!;

    /// <summary>Northing coordinate of the address in the Swiss coordinate system CH1903+/LV95 (EPSG:2056), in metres.</summary>
    [JsonPropertyName("adr_northing")]
    public string AdrNorthing { get; set; } = null!;

    /// <summary>Street type, e.g. <c>"Street"</c>, <c>"Area"</c>.</summary>
    [JsonPropertyName("str_type")]
    public string StrType { get; set; } = null!;

    /// <summary>Street status, e.g. <c>"real"</c>, <c>"projected"</c>.</summary>
    [JsonPropertyName("str_status")]
    public string StrStatus { get; set; } = null!;

    /// <summary>Whether the street name is official.</summary>
    [JsonPropertyName("str_official")]
    public bool StrOfficial { get; set; }

    /// <summary>Date the street record was last modified, formatted <c>DD.MM.YYYY</c>.</summary>
    [JsonPropertyName("str_modified")]
    public string StrModified { get; set; } = null!;

    /// <summary>Easting coordinate of the street centroid in the Swiss coordinate system CH1903+/LV95 (EPSG:2056), in metres.</summary>
    [JsonPropertyName("str_easting")]
    public string StrEasting { get; set; } = null!;

    /// <summary>Northing coordinate of the street centroid in the Swiss coordinate system CH1903+/LV95 (EPSG:2056), in metres.</summary>
    [JsonPropertyName("str_northing")]
    public string StrNorthing { get; set; } = null!;

    /// <summary>Locality name from the Official Directory of Towns and Cities (Amtliches Ortschaftenverzeichnis).</summary>
    [JsonPropertyName("ortschaftsname")]
    public string Ortschaftsname { get; set; } = null!;

    /// <summary>4-digit Swiss postal code, zero padded.</summary>
    [JsonPropertyName("plz4")]
    public string Plz4 { get; set; } = null!;

    /// <summary>2-digit supplementary code distinguishing localities that share a 4-digit postal code.</summary>
    [JsonPropertyName("zusatzziffer")]
    public string? Zusatzziffer { get; set; }

    /// <summary>Unique identifier for the postal code record.</summary>
    [JsonPropertyName("zip_id")]
    public long? ZipId { get; set; }

    /// <summary>Municipality name (Gemeindename) from the locality directory.</summary>
    [JsonPropertyName("gemeindename")]
    public string? Gemeindename { get; set; }

    /// <summary>Federal municipality number assigned by the Federal Statistical Office (BFS-Nr).</summary>
    [JsonPropertyName("bfs_nr")]
    public long? BfsNr { get; set; }

    /// <summary>Canton abbreviation from the locality directory (e.g. <c>"ZH"</c>, <c>"GE"</c>).</summary>
    [JsonPropertyName("kantonskürzel")]
    public string Kantonskürzel { get; set; } = null!;

    /// <summary>Language of the address, mirroring <c>language</c>.</summary>
    [JsonPropertyName("sprache")]
    public string? Sprache { get; set; }

    /// <summary>Date the postal code record became valid, formatted <c>YYYY-MM-DD</c>.</summary>
    [JsonPropertyName("validity")]
    public string? Validity { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
