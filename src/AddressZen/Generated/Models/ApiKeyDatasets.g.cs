// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>API Key Dataset Availability</summary>
/// <remarks>
/// Indicates which datasets are available and added by default to the address responses
/// </remarks>
public sealed class ApiKeyDatasets
{
    /// <summary>UK Main Address File (Postcode Address File)</summary>
    [JsonPropertyName("paf")]
    public bool Paf { get; set; }

    /// <summary>UK Property Alias dataset</summary>
    [JsonPropertyName("pafa")]
    public bool Pafa { get; set; }

    /// <summary>UK Welsh Language Dataset</summary>
    [JsonPropertyName("pafw")]
    public bool Pafw { get; set; }

    /// <summary>UK Multiple Residence Dataset</summary>
    [JsonPropertyName("mr")]
    public bool Mr { get; set; }

    /// <summary>UK Not Yet Built Dataset</summary>
    [JsonPropertyName("nyb")]
    public bool Nyb { get; set; }

    /// <summary>UK AddressBase dataset</summary>
    [JsonPropertyName("ab")]
    public bool Ab { get; set; }

    /// <summary>UK AddressBase Premium dataset</summary>
    [JsonPropertyName("abp")]
    public bool? Abp { get; set; }

    /// <summary>Northern Ireland Pointer Dataset</summary>
    [JsonPropertyName("nip")]
    public bool Nip { get; set; }

    /// <summary>US Address Dataset</summary>
    [JsonPropertyName("usps")]
    public bool Usps { get; set; }

    /// <summary>Republic of Ireland: Eircode Address Database</summary>
    [JsonPropertyName("ecad")]
    public bool Ecad { get; set; }

    /// <summary>Republic of Ireland: Eircode Address File</summary>
    [JsonPropertyName("ecaf")]
    public bool Ecaf { get; set; }

    /// <summary>Australia: Geocoded National Address File</summary>
    [JsonPropertyName("gnaf")]
    public bool Gnaf { get; set; }

    /// <summary>Asia Pacific Address File</summary>
    [JsonPropertyName("hereap")]
    public bool Hereap { get; set; }

    /// <summary>Hong Kong Address File</summary>
    [JsonPropertyName("herehk")]
    public bool Herehk { get; set; }

    /// <summary>India Address File</summary>
    [JsonPropertyName("herei")]
    public bool Herei { get; set; }

    /// <summary>Macau Address File</summary>
    [JsonPropertyName("herem")]
    public bool Herem { get; set; }

    /// <summary>Middle East and Africa Address File</summary>
    [JsonPropertyName("heremea")]
    public bool Heremea { get; set; }

    /// <summary>Middle East and Africa Standalone Intermediate Maps Address File</summary>
    [JsonPropertyName("heremeas")]
    public bool Heremeas { get; set; }

    /// <summary>North America Address File</summary>
    [JsonPropertyName("herena")]
    public bool Herena { get; set; }

    /// <summary>Oceania Address File</summary>
    [JsonPropertyName("hereo")]
    public bool Hereo { get; set; }

    /// <summary>South America Address File</summary>
    [JsonPropertyName("heresa")]
    public bool Heresa { get; set; }

    /// <summary>Taiwan Address File</summary>
    [JsonPropertyName("heret")]
    public bool Heret { get; set; }

    /// <summary>Eastern Europe Address File</summary>
    [JsonPropertyName("hereee")]
    public bool Hereee { get; set; }

    /// <summary>Western Europe Address File</summary>
    [JsonPropertyName("herewe")]
    public bool Herewe { get; set; }

    /// <summary>Phone validation is enabled</summary>
    [JsonPropertyName("phone")]
    public bool Phone { get; set; }

    /// <summary>Email validation is enabled</summary>
    [JsonPropertyName("email")]
    public bool Email { get; set; }

    /// <summary>Netherlands: Kadaster BAG 2.0 Address File</summary>
    [JsonPropertyName("kadaster")]
    public bool Kadaster { get; set; }

    /// <summary>Norway: Kartverket Address File</summary>
    [JsonPropertyName("kartverket")]
    public bool Kartverket { get; set; }

    /// <summary>South Korea: MOIS Address File</summary>
    [JsonPropertyName("mois")]
    public bool Mois { get; set; }

    /// <summary>Denmark: Danmarks Adresseregister (DAR)</summary>
    [JsonPropertyName("sdfi")]
    public bool Sdfi { get; set; }

    /// <summary>Canada: Statistics Canada National Address Register</summary>
    [JsonPropertyName("cannar")]
    public bool Cannar { get; set; }

    /// <summary>Belgium: FOD BOSA Address File</summary>
    [JsonPropertyName("fodbosa")]
    public bool Fodbosa { get; set; }

    /// <summary>Japan: UPU Address File</summary>
    [JsonPropertyName("upujp")]
    public bool Upujp { get; set; }

    /// <summary>Austria: BEV Address File</summary>
    [JsonPropertyName("bev")]
    public bool Bev { get; set; }

    /// <summary>France: BAN (Base Adresse Nationale)</summary>
    [JsonPropertyName("ban")]
    public bool Ban { get; set; }

    /// <summary>Switzerland and Liechtenstein: Swisstopo Address File</summary>
    [JsonPropertyName("swt")]
    public bool Swt { get; set; }

    /// <summary>UK GBR Cleanse</summary>
    [JsonPropertyName("gbrcleanse")]
    public bool Gbrcleanse { get; set; }

    /// <summary>US CASS Cleanse</summary>
    [JsonPropertyName("uspscleanse")]
    public bool Uspscleanse { get; set; }

    /// <summary>Canada: address validation against Canada Post data</summary>
    [JsonPropertyName("serp")]
    public bool Serp { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
