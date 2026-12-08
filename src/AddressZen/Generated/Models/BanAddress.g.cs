// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>France BAN Address</summary>
/// <remarks>
/// Address from France's Base Adresse Nationale (BAN), the official open national
/// address database published via Etalab.
///
/// BAN reaches house-number level only (<c>numero</c> + street + commune) - it carries
/// no sub-premise (unit, floor, building) data.
/// </remarks>
public sealed class BanAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>ban</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>France</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>FRA</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>FR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>fr</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>The house number of the address (<c>numero</c>), without any suffix.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line (house number, suffix, and street name).</summary>
    [JsonPropertyName("line_1")]
    public string? Line1 { get; set; }

    /// <summary>Second address line (postcode and municipality name).</summary>
    [JsonPropertyName("line_2")]
    public string? Line2 { get; set; }

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>FANTOIR street identifier</summary>
    [JsonPropertyName("id_fantoir")]
    public string? IdFantoir { get; set; }

    /// <summary>House number</summary>
    [JsonPropertyName("numero")]
    public long? Numero { get; set; }

    /// <summary>House number suffix / répétition (<c>bis</c>, <c>ter</c>, <c>quater</c>, etc.)</summary>
    [JsonPropertyName("rep")]
    public string? Rep { get; set; }

    /// <summary>Street name</summary>
    [JsonPropertyName("nom_voie")]
    public string NomVoie { get; set; } = null!;

    /// <summary>5-digit postal code</summary>
    [JsonPropertyName("code_postal")]
    public string? CodePostal { get; set; }

    /// <summary>INSEE commune code (2-digit département + 3-digit commune)</summary>
    [JsonPropertyName("code_insee")]
    public string CodeInsee { get; set; } = null!;

    /// <summary>Municipality name</summary>
    [JsonPropertyName("nom_commune")]
    public string NomCommune { get; set; } = null!;

    /// <summary>INSEE code of the pre-fusion commune (for merged municipalities)</summary>
    [JsonPropertyName("code_insee_ancienne_commune")]
    public string? CodeInseeAncienneCommune { get; set; }

    /// <summary>Name of the pre-fusion commune (for merged municipalities)</summary>
    [JsonPropertyName("nom_ancienne_commune")]
    public string? NomAncienneCommune { get; set; }

    /// <summary>Lambert 93 easting coordinate</summary>
    [JsonPropertyName("x")]
    public string? X { get; set; }

    /// <summary>Lambert 93 northing coordinate</summary>
    [JsonPropertyName("y")]
    public string? Y { get; set; }

    /// <summary>Longitude (WGS84) as returned from source data</summary>
    [JsonPropertyName("lon")]
    public string? Lon { get; set; }

    /// <summary>Latitude (WGS84) as returned from source data</summary>
    [JsonPropertyName("lat")]
    public string? Lat { get; set; }

    /// <summary>Positional accuracy type (<c>entrée</c>, <c>bâtiment</c>, <c>parcelle</c>, <c>délivrance postale</c>, etc.)</summary>
    [JsonPropertyName("type_position")]
    public string? TypePosition { get; set; }

    /// <summary>Address alias</summary>
    [JsonPropertyName("alias")]
    public string? Alias { get; set; }

    /// <summary>Lieu-dit (named place) label</summary>
    [JsonPropertyName("nom_ld")]
    public string? NomLd { get; set; }

    /// <summary>Postal routing label</summary>
    [JsonPropertyName("libelle_acheminement")]
    public string? LibelleAcheminement { get; set; }

    /// <summary>AFNOR-normalised street name</summary>
    [JsonPropertyName("nom_afnor")]
    public string? NomAfnor { get; set; }

    /// <summary>Source of position data (<c>commune</c>, <c>IGN</c>, etc.)</summary>
    [JsonPropertyName("source_position")]
    public string? SourcePosition { get; set; }

    /// <summary>Source of street name data</summary>
    [JsonPropertyName("source_nom_voie")]
    public string? SourceNomVoie { get; set; }

    /// <summary>Whether the municipality has certified this address</summary>
    [JsonPropertyName("certification_commune")]
    public bool? CertificationCommune { get; set; }

    /// <summary>Cadastral parcel reference(s)</summary>
    [JsonPropertyName("cad_parcelles")]
    public string? CadParcelles { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
