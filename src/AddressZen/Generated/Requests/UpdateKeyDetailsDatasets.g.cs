// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>The JSON <c>datasets</c> object of <c>UpdateKeyDetails</c>.</summary>
public sealed class UpdateKeyDetailsDatasets
{
    /// <summary>UK Property Alias dataset</summary>
    [JsonPropertyName("pafa")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Pafa { get; set; }

    /// <summary>UK Welsh Language Dataset</summary>
    [JsonPropertyName("pafw")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Pafw { get; set; }

    /// <summary>US Address Dataset</summary>
    [JsonPropertyName("usps")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Usps { get; set; }

    /// <summary>Asia Pacific Address File</summary>
    [JsonPropertyName("hereap")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hereap { get; set; }

    /// <summary>Hong Kong Address File</summary>
    [JsonPropertyName("herehk")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Herehk { get; set; }

    /// <summary>India Address File</summary>
    [JsonPropertyName("herei")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Herei { get; set; }

    /// <summary>Macau Address File</summary>
    [JsonPropertyName("herem")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Herem { get; set; }

    /// <summary>Middle East and Africa Address File</summary>
    [JsonPropertyName("heremea")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Heremea { get; set; }

    /// <summary>Middle East and Africa Extended File</summary>
    [JsonPropertyName("heremeas")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Heremeas { get; set; }

    /// <summary>North America Address File</summary>
    [JsonPropertyName("herena")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Herena { get; set; }

    /// <summary>Oceania Address File</summary>
    [JsonPropertyName("hereo")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hereo { get; set; }

    /// <summary>South America Address File</summary>
    [JsonPropertyName("heresa")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Heresa { get; set; }

    /// <summary>Taiwan Address File</summary>
    [JsonPropertyName("heret")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Heret { get; set; }

    /// <summary>Eastern Europe Address File</summary>
    [JsonPropertyName("hereee")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Hereee { get; set; }

    /// <summary>Western Europe Address File</summary>
    [JsonPropertyName("herewe")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Herewe { get; set; }

    /// <summary>Phone validation is enabled</summary>
    [JsonPropertyName("phone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Phone { get; set; }

    /// <summary>Email validation is enabled</summary>
    [JsonPropertyName("email")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Email { get; set; }

    /// <summary>Australia: Geoscape Geocoded National Address File</summary>
    [JsonPropertyName("gnaf")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Gnaf { get; set; }

    /// <summary>Netherlands: Kadaster BAG 2.0 Address File</summary>
    [JsonPropertyName("kadaster")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Kadaster { get; set; }

    /// <summary>Norway: Kartverket Address File</summary>
    [JsonPropertyName("kartverket")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Kartverket { get; set; }

    /// <summary>Denmark: SDFI Address File</summary>
    [JsonPropertyName("sdfi")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Sdfi { get; set; }

    /// <summary>Canada: Statistics Canada National Address Register</summary>
    [JsonPropertyName("cannar")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Cannar { get; set; }

    /// <summary>Belgium: FOD BOSA Address File</summary>
    [JsonPropertyName("fodbosa")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Fodbosa { get; set; }

    /// <summary>South Korea: MOIS Address File</summary>
    [JsonPropertyName("mois")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Mois { get; set; }

    /// <summary>Japan: UPU Address File</summary>
    [JsonPropertyName("upujp")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Upujp { get; set; }

    /// <summary>Austria: BEV Address File</summary>
    [JsonPropertyName("bev")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bev { get; set; }

    /// <summary>France: BAN (Base Adresse Nationale)</summary>
    [JsonPropertyName("ban")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Ban { get; set; }

    /// <summary>Switzerland and Liechtenstein: Swisstopo Address File</summary>
    [JsonPropertyName("swt")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Swt { get; set; }

    /// <summary>UK AddressBase dataset</summary>
    [JsonPropertyName("ab")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Ab { get; set; }

    /// <summary>UK AddressBase Premium dataset</summary>
    [JsonPropertyName("abp")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Abp { get; set; }

    /// <summary>Northern Ireland Pointer Dataset</summary>
    [JsonPropertyName("nip")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Nip { get; set; }

    /// <summary>UK GBR Cleanse</summary>
    [JsonPropertyName("gbrcleanse")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Gbrcleanse { get; set; }

    /// <summary>US CASS Cleanse</summary>
    [JsonPropertyName("uspscleanse")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Uspscleanse { get; set; }

    /// <summary>Canada: address validation against Canada Post data</summary>
    [JsonPropertyName("serp")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Serp { get; set; }
}
