// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Denmark SDFI Address</summary>
/// <remarks>
/// An address from Danmarks Adresseregister (DAR), the official Danish address register maintained by the municipalities and distributed by Styrelsen for Dataforsyning og Infrastruktur (SDFI).
///
/// Covers both access addresses (<c>adgangsadresser</c>, a building entrance) and unit addresses (<c>adresser</c>, a flat or office within a building). Access addresses carry no floor, door, <c>kvh</c> or <c>adgangsadresse_*</c> values, which the API returns as empty strings.
///
/// Field names follow the Danish source. Fields the source spells with ASCII substitutions (<c>aendret</c>, <c>dor</c>) are returned with their Danish characters (<c>ændret</c>, <c>dør</c>).
/// </remarks>
public sealed class SdfiAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>sdfi</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Denmark</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>DNK</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>DK</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>House number uniquely identifying the address along the street. Same value as <c>husnr</c>.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line: street name and house number, followed by floor and door for a unit address.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line: the supplementary city name (<c>supplerendebynavn</c>) where present.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>da</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public Scalar Language { get; set; }

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>Unique address identifier assigned by the data supplier.</summary>
    [JsonPropertyName("adresse_id")]
    public string AdresseId { get; set; } = null!;

    /// <summary>Unique composite key for the address, containing codes for the municipality, road section, house number, floor and door.</summary>
    [JsonPropertyName("kvhx")]
    public string Kvhx { get; set; } = null!;

    /// <summary>Composite key for the address, containing codes for the municipality, road section and house number.</summary>
    [JsonPropertyName("kvh")]
    public string Kvh { get; set; } = null!;

    /// <summary>Indicates whether the address is an access address.</summary>
    [JsonPropertyName("adgangsadresse")]
    public bool Adgangsadresse { get; set; }

    /// <summary><c>1</c> = final address, <c>3</c> = provisional address.</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    /// <summary>Status of the address indicated by the status code in Danmarks Adresseregister (DAR): <c>2</c> = provisional, <c>3</c> = valid, <c>4</c> = retired, <c>5</c> = suspended.</summary>
    [JsonPropertyName("darstatus")]
    public string Darstatus { get; set; } = null!;

    /// <summary>Date and time of address creation in Danmarks Adresseregister (DAR).</summary>
    [JsonPropertyName("oprettet")]
    public string Oprettet { get; set; } = null!;

    /// <summary>Date and time of the last change to the address in Danmarks Adresseregister (DAR).</summary>
    [JsonPropertyName("ændret")]
    public string ændret { get; set; } = null!;

    /// <summary>Date and time at which the address became valid.</summary>
    [JsonPropertyName("ikrafttrædelse")]
    public string Ikrafttrædelse { get; set; } = null!;

    /// <summary>Date and time from which the address is retired or suspended (may be in the future).</summary>
    [JsonPropertyName("nedlagt")]
    public string Nedlagt { get; set; } = null!;

    /// <summary>Four digit street identifier.</summary>
    [JsonPropertyName("vejkode")]
    public string Vejkode { get; set; } = null!;

    /// <summary>Street name.</summary>
    [JsonPropertyName("vejnavn")]
    public string Vejnavn { get; set; } = null!;

    /// <summary>A possibly shortened version of the street name of no more than 20 characters, used where there is no space for the full street name.</summary>
    [JsonPropertyName("adresseringsvejnavn")]
    public string Adresseringsvejnavn { get; set; } = null!;

    /// <summary>House number.</summary>
    [JsonPropertyName("husnr")]
    public string Husnr { get; set; } = null!;

    /// <summary>Floor designation.</summary>
    [JsonPropertyName("etage")]
    public string Etage { get; set; } = null!;

    /// <summary>Door designation.</summary>
    [JsonPropertyName("dør")]
    public string Dør { get; set; } = null!;

    /// <summary>Unique identifier in Danmarks Administrative Geografiske Inddeling (DAGI) of the supplementary town or city name.</summary>
    [JsonPropertyName("supplerendebynavn_dagi_id")]
    public string SupplerendebynavnDagiId { get; set; } = null!;

    /// <summary>Supplementary city name.</summary>
    [JsonPropertyName("supplerendebynavn")]
    public string Supplerendebynavn { get; set; } = null!;

    /// <summary>Postal code.</summary>
    [JsonPropertyName("postnr")]
    public string Postnr { get; set; } = null!;

    /// <summary>The city or district name associated with the postal code.</summary>
    [JsonPropertyName("postnrnavn")]
    public string Postnrnavn { get; set; } = null!;

    /// <summary>Bulk recipient postal code (company postal code) which is associated with the address.</summary>
    [JsonPropertyName("stormodtagerpostnr")]
    public string Stormodtagerpostnr { get; set; } = null!;

    /// <summary>The city or district name associated with the bulk recipient postal code.</summary>
    [JsonPropertyName("stormodtagerpostnrnavn")]
    public string Stormodtagerpostnrnavn { get; set; } = null!;

    /// <summary>Full text of postal address.</summary>
    [JsonPropertyName("betegnelse")]
    public string Betegnelse { get; set; } = null!;

    /// <summary>Date and time of the last change to the address point.</summary>
    [JsonPropertyName("adressepunktændringsdato")]
    public string Adressepunktændringsdato { get; set; } = null!;

    /// <summary>Easting coordinate for the address in the ETRS89 system.</summary>
    [JsonPropertyName("etrs89koordinat_øst")]
    public string Etrs89koordinatøst { get; set; } = null!;

    /// <summary>Northing coordinate for the address in the ETRS89 system.</summary>
    [JsonPropertyName("etrs89koordinat_nord")]
    public string Etrs89koordinatNord { get; set; } = null!;

    /// <summary>Latitude of the address in the WGS84 system.</summary>
    [JsonPropertyName("wgs84koordinat_bredde")]
    public Scalar Wgs84koordinatBredde { get; set; }

    /// <summary>Longitude of the address in the WGS84 system.</summary>
    [JsonPropertyName("wgs84koordinat_længde")]
    public Scalar Wgs84koordinatLængde { get; set; }

    /// <summary>Height in metres from the mean water level in the seas on Denmark's coasts to ground level at the address, calculated according to the Danish Vertical Reference 1990 (DVR90).</summary>
    [JsonPropertyName("højde")]
    public string Højde { get; set; } = null!;

    /// <summary>Code indicating the accuracy of the address point. <c>A</c> = accurate to within 2 metres, <c>B</c> = accurate to within 100 metres, <c>U</c> = no address point.</summary>
    [JsonPropertyName("nøjagtighed")]
    public string Nøjagtighed { get; set; } = null!;

    /// <summary>Code indicating the source of the address point.</summary>
    [JsonPropertyName("kilde")]
    public string Kilde { get; set; } = null!;

    /// <summary>Technical classification code for the location of an address point.</summary>
    [JsonPropertyName("tekniskstandard")]
    public string Tekniskstandard { get; set; } = null!;

    /// <summary>Orientation for an address in gons, where a full circle is divided into 400 gons.</summary>
    [JsonPropertyName("tekstretning")]
    public string Tekstretning { get; set; } = null!;

    /// <summary>Identifier of the 100m cell in which the address is located in Det Danske Kvadratnet (DDKN).</summary>
    [JsonPropertyName("ddkn_m100")]
    public string DdknM100 { get; set; } = null!;

    /// <summary>Identifier of the 1km cell in which the address is located in Det Danske Kvadratnet (DDKN).</summary>
    [JsonPropertyName("ddkn_km1")]
    public string DdknKm1 { get; set; } = null!;

    /// <summary>Identifier of the 10km cell in which the address is located in Det Danske Kvadratnet (DDKN).</summary>
    [JsonPropertyName("ddkn_km10")]
    public string DdknKm10 { get; set; } = null!;

    /// <summary>Four digit identifier of the municipality in which the address is located.</summary>
    [JsonPropertyName("kommunekode")]
    public string Kommunekode { get; set; } = null!;

    /// <summary>Name of the municipality in which the address is located.</summary>
    [JsonPropertyName("kommunenavn")]
    public string Kommunenavn { get; set; } = null!;

    /// <summary>NUTS 3 code of the province in which the address is located.</summary>
    [JsonPropertyName("landsdelsnuts3")]
    public string Landsdelsnuts3 { get; set; } = null!;

    /// <summary>Name of the province in which the address is located.</summary>
    [JsonPropertyName("landsdelsnavn")]
    public string Landsdelsnavn { get; set; } = null!;

    /// <summary>Four digit identifier of the region in which the address is located.</summary>
    [JsonPropertyName("regionskode")]
    public string Regionskode { get; set; } = null!;

    /// <summary>Name of the region in which the address is located.</summary>
    [JsonPropertyName("regionsnavn")]
    public string Regionsnavn { get; set; } = null!;

    /// <summary>Identifier of the polling district in which the address is located.</summary>
    [JsonPropertyName("afstemningsområdenummer")]
    public string Afstemningsområdenummer { get; set; } = null!;

    /// <summary>Unique name of the polling district in which the address is located.</summary>
    [JsonPropertyName("afstemningsområdenavn")]
    public string Afstemningsområdenavn { get; set; } = null!;

    /// <summary>Identifier of the parish council polling district in which the address is located.</summary>
    [JsonPropertyName("menighedsrådsafstemningsområdenummer")]
    public string Menighedsrådsafstemningsområdenummer { get; set; } = null!;

    /// <summary>Name of the parish council polling district in which the address is located.</summary>
    [JsonPropertyName("menighedsrådsafstemningsområdenavn")]
    public string Menighedsrådsafstemningsområdenavn { get; set; } = null!;

    /// <summary>Identifier of the local electoral district in which the address is located.</summary>
    [JsonPropertyName("opstillingskredskode")]
    public string Opstillingskredskode { get; set; } = null!;

    /// <summary>Name of the local electoral district in which the address is located.</summary>
    [JsonPropertyName("opstillingskredsnavn")]
    public string Opstillingskredsnavn { get; set; } = null!;

    /// <summary>Identifier of the regional electoral district in which the address is located.</summary>
    [JsonPropertyName("storkredsnummer")]
    public string Storkredsnummer { get; set; } = null!;

    /// <summary>Name of the regional electoral district in which the address is located.</summary>
    [JsonPropertyName("storkredsnavn")]
    public string Storkredsnavn { get; set; } = null!;

    /// <summary>Letter identifier of the national electoral district in which the address is located: <c>A</c>, <c>B</c> or <c>C</c>.</summary>
    [JsonPropertyName("valglandsdelsbogstav")]
    public string Valglandsdelsbogstav { get; set; } = null!;

    /// <summary>Name of the national electoral district in which the address is located.</summary>
    [JsonPropertyName("valglandsdelsnavn")]
    public string Valglandsdelsnavn { get; set; } = null!;

    /// <summary>Identifier of the parish in which the address is located.</summary>
    [JsonPropertyName("sognekode")]
    public string Sognekode { get; set; } = null!;

    /// <summary>Name of the parish in which the address is located.</summary>
    [JsonPropertyName("sognenavn")]
    public string Sognenavn { get; set; } = null!;

    /// <summary>Identifier of the police district in which the address is located.</summary>
    [JsonPropertyName("politikredskode")]
    public string Politikredskode { get; set; } = null!;

    /// <summary>Name of the police district in which the address is located.</summary>
    [JsonPropertyName("politikredsnavn")]
    public string Politikredsnavn { get; set; } = null!;

    /// <summary>Four digit identifier of the judicial district in which the address is located.</summary>
    [JsonPropertyName("retskredskode")]
    public string Retskredskode { get; set; } = null!;

    /// <summary>Name of the judicial district in which the address is located.</summary>
    [JsonPropertyName("retskredsnavn")]
    public string Retskredsnavn { get; set; } = null!;

    /// <summary>Identifier of a cadastral unit with a single owner.</summary>
    [JsonPropertyName("jordstykke_ejerlavkode")]
    public string JordstykkeEjerlavkode { get; set; } = null!;

    /// <summary>Name of a cadastral unit with a single owner.</summary>
    [JsonPropertyName("jordstykke_ejerlavnavn")]
    public string JordstykkeEjerlavnavn { get; set; } = null!;

    /// <summary>Cadastre identifier for the plot of land on which the address is located, consisting of up to 7 characters.</summary>
    [JsonPropertyName("jordstykke_matrikelnr")]
    public string JordstykkeMatrikelnr { get; set; } = null!;

    /// <summary>Identifier for the property from the Ejendomsstamregisteret (ESR) property register, corresponding to the plot of land associated with the address, consisting of up to 7 characters.</summary>
    [JsonPropertyName("jordstykke_esrejendomsnr")]
    public string JordstykkeEsrejendomsnr { get; set; } = null!;

    /// <summary>Identifier of a cadastral unit with a single owner (deprecated).</summary>
    [JsonPropertyName("ejerlavkode")]
    public string Ejerlavkode { get; set; } = null!;

    /// <summary>Name of a cadastral unit with a single owner (deprecated).</summary>
    [JsonPropertyName("ejerlavnavn")]
    public string Ejerlavnavn { get; set; } = null!;

    /// <summary>Cadastre identifier for the plot of land on which the address is located, consisting of up to 7 characters.</summary>
    [JsonPropertyName("matrikelnr")]
    public string Matrikelnr { get; set; } = null!;

    /// <summary>Identifier for the property from the Ejendomsstamregisteret (ESR) property register, corresponding to the plot of land associated with the address, consisting of up to 7 characters.</summary>
    [JsonPropertyName("esrejendomsnr")]
    public string Esrejendomsnr { get; set; } = null!;

    /// <summary>Status of the address zone: <c>Byzone</c>, <c>Sommerhusområde</c> or <c>Landzone</c>.</summary>
    [JsonPropertyName("zone")]
    public string Zone { get; set; } = null!;

    /// <summary>Indicates whether the address is connected by a bridge.</summary>
    [JsonPropertyName("brofast")]
    public bool Brofast { get; set; }

    /// <summary>Identifier of the access address associated with the address.</summary>
    [JsonPropertyName("adgangsadresseid")]
    public string Adgangsadresseid { get; set; } = null!;

    /// <summary>Identifier of the access point for the address.</summary>
    [JsonPropertyName("adgangspunktid")]
    public string Adgangspunktid { get; set; } = null!;

    /// <summary>Identifier of the named road on which the access address is located.</summary>
    [JsonPropertyName("navngivenvej_id")]
    public string NavngivenvejId { get; set; } = null!;

    /// <summary>Status of the access address associated with the address: <c>1</c> = final address, <c>3</c> = provisional address.</summary>
    [JsonPropertyName("adgangsadresse_status")]
    public string AdgangsadresseStatus { get; set; } = null!;

    /// <summary>Status of the access address indicated by the status code in Danmarks Adresseregister (DAR): <c>2</c> = provisional, <c>3</c> = valid, <c>4</c> = retired, <c>5</c> = suspended.</summary>
    [JsonPropertyName("adgangsadresse_darstatus")]
    public string AdgangsadresseDarstatus { get; set; } = null!;

    /// <summary>Date and time of the creation of the access address associated with the address.</summary>
    [JsonPropertyName("adgangsadresse_oprettet")]
    public string AdgangsadresseOprettet { get; set; } = null!;

    /// <summary>Date and time of the last change to the access address associated with the address.</summary>
    [JsonPropertyName("adgangsadresse_ændret")]
    public string Adgangsadresseændret { get; set; } = null!;

    /// <summary>Date and time at which the access address became valid.</summary>
    [JsonPropertyName("adgangsadresse_ikrafttrædelse")]
    public string AdgangsadresseIkrafttrædelse { get; set; } = null!;

    /// <summary>Date and time from which the access address is retired or suspended (may be in the future).</summary>
    [JsonPropertyName("adgangsadresse_nedlagt")]
    public string AdgangsadresseNedlagt { get; set; } = null!;

    /// <summary>Unique identifier of the geographic point on the road network that represents the starting point of the access route leading to the access point for the address.</summary>
    [JsonPropertyName("vejpunkt_id")]
    public string VejpunktId { get; set; } = null!;

    /// <summary>Date and time of the last change in Danmarks Adresseregister (DAR) to the geographic point on the road network that represents the starting point of the access route leading to the access point for the address.</summary>
    [JsonPropertyName("vejpunkt_ændret")]
    public string Vejpunktændret { get; set; } = null!;

    /// <summary>Source of the geographic point on the road network that represents the starting point of the access route leading to the access point for the address.</summary>
    [JsonPropertyName("vejpunkt_kilde")]
    public string VejpunktKilde { get; set; } = null!;

    /// <summary>Accuracy of the geographic point on the road network that represents the starting point of the access route leading to the access point for the address: <c>A</c> = exact, <c>B</c> = approximate.</summary>
    [JsonPropertyName("vejpunkt_nøjagtighed")]
    public string VejpunktNøjagtighed { get; set; } = null!;

    /// <summary>Technical classification code for the geographic point on the road network that represents the starting point of the access route leading to the access point for the address.</summary>
    [JsonPropertyName("vejpunkt_tekniskstandard")]
    public string VejpunktTekniskstandard { get; set; } = null!;

    /// <summary>Longitude in the WGS84 system of the geographic point on the road network that represents the starting point of the access route leading to the access point for the address.</summary>
    [JsonPropertyName("vejpunkt_x")]
    public string VejpunktX { get; set; } = null!;

    /// <summary>Latitude in the WGS84 system of the geographic point on the road network that represents the starting point of the access route leading to the access point for the address.</summary>
    [JsonPropertyName("vejpunkt_y")]
    public string VejpunktY { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
