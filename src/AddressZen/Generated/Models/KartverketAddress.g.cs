// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Norway Kartverket Address</summary>
/// <remarks>
/// An address from Matrikkelen, Norway's official cadastre and address register, published by Kartverket (the Norwegian Mapping Authority).
///
/// Covers Norway (<c>NOR</c>) and Svalbard and Jan Mayen (<c>SJM</c>). Records come from the cadastre address, apartment level and road address files, so the fields available depend on which file the address came from. Any field which is not present is returned as an empty string <c>""</c>.
/// </remarks>
public sealed class KartverketAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Known values: <c>kartverket</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Norway</c>, <c>Svalbard and Jan Mayen</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>NOR</c>, <c>SJM</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>NO</c>, <c>SJ</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>First address line. <c>adressetilleggsnavn</c> where present, otherwise the official address text without it.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line. The official address text without <c>adressetilleggsnavn</c>, where line 1 carries that name.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>no</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Number uniquely identifying the address within its street or farm. <c>nummer</c> and <c>bokstav</c> for a vegadresse, otherwise the cadastral <c>gardsnummer</c>/<c>bruksnummer</c>. Any <c>bruksenhetsnummer_tekst</c> is appended after a hyphen.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>Local identifier assigned by the data supplier.</summary>
    [JsonPropertyName("lokal_id")]
    public string LokalId { get; set; } = null!;

    /// <summary>Kommune (municipality) number.</summary>
    [JsonPropertyName("kommunenummer")]
    public string Kommunenummer { get; set; } = null!;

    /// <summary>Kommune (municipality) name.</summary>
    [JsonPropertyName("kommunenavn")]
    public string Kommunenavn { get; set; } = null!;

    /// <summary><c>vegadresse</c> = street address, <c>matrikkeladresse</c> = land registry address</summary>
    [JsonPropertyName("adressetype")]
    public string Adressetype { get; set; } = null!;

    /// <summary>A local place name used in a road address.</summary>
    [JsonPropertyName("adressetilleggsnavn")]
    public string Adressetilleggsnavn { get; set; } = null!;

    /// <summary>Code for adressetilleggsnavn origin.</summary>
    [JsonPropertyName("adressetilleggsnavn_kilde")]
    public string AdressetilleggsnavnKilde { get; set; } = null!;

    [JsonPropertyName("adressekode")]
    public Scalar Adressekode { get; set; }

    /// <summary>Name of street, road, path, place or area entered in the land register.</summary>
    [JsonPropertyName("adressenavn")]
    public string Adressenavn { get; set; } = null!;

    [JsonPropertyName("nummer")]
    public Scalar Nummer { get; set; }

    /// <summary>A subsequent letter that may be used in addition to a number.</summary>
    [JsonPropertyName("bokstav")]
    public string Bokstav { get; set; } = null!;

    /// <summary>The number of a farm unit in the land register, unique within each municipality.</summary>
    [JsonPropertyName("gardsnummer")]
    public long Gardsnummer { get; set; }

    /// <summary>A unique identification number automatically assigned to each individual unit within a farm.</summary>
    [JsonPropertyName("bruksnummer")]
    public long Bruksnummer { get; set; }

    [JsonPropertyName("festenummer")]
    public Scalar Festenummer { get; set; }

    [JsonPropertyName("seksjonsnummer")]
    public Scalar Seksjonsnummer { get; set; }

    [JsonPropertyName("undernummer")]
    public Scalar Undernummer { get; set; }

    /// <summary>Official address text without bruksenhetsnummer, unique within a kommune.</summary>
    [JsonPropertyName("adresse_tekst")]
    public string AdresseTekst { get; set; } = null!;

    /// <summary>Official address text without bruksenhetsnummer and adressetilleggsnavn, unique within a kommune.</summary>
    [JsonPropertyName("adresse_tekst_uten_adressetilleggsnavn")]
    public string AdresseTekstUtenAdressetilleggsnavn { get; set; } = null!;

    /// <summary>Local identifier for a unit within a building.</summary>
    [JsonPropertyName("bruksenhet_id")]
    public string BruksenhetId { get; set; } = null!;

    /// <summary>Unit number, e.g. an apartment in a multi-dwelling building.</summary>
    [JsonPropertyName("bruksenhetsnummer_tekst")]
    public string BruksenhetsnummerTekst { get; set; } = null!;

    /// <summary>Official address text with bruksenhetsnummer, unique within a kommune.</summary>
    [JsonPropertyName("offisiell_adresse_tekst")]
    public string OffisiellAdresseTekst { get; set; } = null!;

    /// <summary>Official address text with bruksenhetsnummer and without adressetilleggsnavn, unique within a kommune.</summary>
    [JsonPropertyName("offisiell_adresse_tekst_uten_adressetilleggsnavn")]
    public string OffisiellAdresseTekstUtenAdressetilleggsnavn { get; set; } = null!;

    /// <summary>EPSG code of the coordinate reference system used by <c>nord</c> and <c>oest</c>. <c>25833</c> = EUREF89 UTM zone 33.</summary>
    [JsonPropertyName("epsg_kode")]
    public long EpsgKode { get; set; }

    /// <summary>Northward (northing) coordinate of address, in the coordinate reference system given by <c>epsg_kode</c>.</summary>
    [JsonPropertyName("nord")]
    public string Nord { get; set; } = null!;

    /// <summary>Eastward (easting) coordinate of address, in the coordinate reference system given by <c>epsg_kode</c>.</summary>
    [JsonPropertyName("oest")]
    public string Oest { get; set; } = null!;

    /// <summary>Postal code.</summary>
    [JsonPropertyName("postnummer")]
    public string Postnummer { get; set; } = null!;

    /// <summary>Name of postal town according to Posten.</summary>
    [JsonPropertyName("poststed")]
    public string Poststed { get; set; } = null!;

    /// <summary>Identifier consisting of 8 digits, where the first four are the kommunenummer, the next two are the delområdenummer and the last two indicate the grunnkrets.</summary>
    [JsonPropertyName("grunnkretsnummer")]
    public string Grunnkretsnummer { get; set; } = null!;

    /// <summary>Official grunnkrets name from Statistics Norway (SSB).</summary>
    [JsonPropertyName("grunnkretsnavn")]
    public string Grunnkretsnavn { get; set; } = null!;

    /// <summary>Unique 8 digit identifier of a parish.</summary>
    [JsonPropertyName("soknenummer")]
    public string Soknenummer { get; set; } = null!;

    /// <summary>Parish name.</summary>
    [JsonPropertyName("soknenavn")]
    public string Soknenavn { get; set; } = null!;

    /// <summary>Unique identifier of organisation in the Brønnøysund Register.</summary>
    [JsonPropertyName("organisasjonsnummer")]
    public string Organisasjonsnummer { get; set; } = null!;

    /// <summary>4 digit code for tettsted (urban settlement).</summary>
    [JsonPropertyName("tettstednummer")]
    public string Tettstednummer { get; set; } = null!;

    /// <summary>Name of tettsted (urban settlement).</summary>
    [JsonPropertyName("tettstednavn")]
    public string Tettstednavn { get; set; } = null!;

    [JsonPropertyName("valgkretsnummer")]
    public Scalar Valgkretsnummer { get; set; }

    /// <summary>Name of constituency.</summary>
    [JsonPropertyName("valgkretsnavn")]
    public string Valgkretsnavn { get; set; } = null!;

    /// <summary>Date of last change to the object data.</summary>
    [JsonPropertyName("oppdateringsdato")]
    public string Oppdateringsdato { get; set; } = null!;

    /// <summary>Date of extraction from database.</summary>
    [JsonPropertyName("datauttaksdato")]
    public string Datauttaksdato { get; set; } = null!;

    /// <summary>Address local identifier assigned by the data supplier.</summary>
    [JsonPropertyName("adresse_id")]
    public string AdresseId { get; set; } = null!;

    /// <summary>Address identifier realised as UUID managed by the cadastral system.</summary>
    [JsonPropertyName("uuid_adresse")]
    public string UuidAdresse { get; set; } = null!;

    /// <summary>Unit of usage identifier realised as UUID managed by the cadastral system.</summary>
    [JsonPropertyName("uuid_bruksenhet")]
    public string UuidBruksenhet { get; set; } = null!;

    /// <summary>Local identifier for means of access to a property.</summary>
    [JsonPropertyName("atkomst_id")]
    public string AtkomstId { get; set; } = null!;

    /// <summary>Identifier of the means of access to a property realised as UUID in the cadastral system.</summary>
    [JsonPropertyName("uuid_atkomst")]
    public string UuidAtkomst { get; set; } = null!;

    /// <summary>Northward coordinate of the means of access to a property.</summary>
    [JsonPropertyName("atkomst_nord")]
    public string AtkomstNord { get; set; } = null!;

    /// <summary>Eastward coordinate of the means of access to a property.</summary>
    [JsonPropertyName("atkomst_oest")]
    public string AtkomstOest { get; set; } = null!;

    /// <summary>Local identifier for means of access to a property in summer.</summary>
    [JsonPropertyName("sommeratkomst_id")]
    public string SommeratkomstId { get; set; } = null!;

    /// <summary>Identifier of the means of access to a property in summer realised as UUID in the cadastral system.</summary>
    [JsonPropertyName("uuid_sommeratkomst")]
    public string UuidSommeratkomst { get; set; } = null!;

    /// <summary>Northward coordinate of the means of access to a property in summer.</summary>
    [JsonPropertyName("sommeratkomst_nord")]
    public string SommeratkomstNord { get; set; } = null!;

    /// <summary>Eastward coordinate of the means of access to a property in summer.</summary>
    [JsonPropertyName("sommeratkomst_oest")]
    public string SommeratkomstOest { get; set; } = null!;

    /// <summary>Local identifier for means of access to a property in winter.</summary>
    [JsonPropertyName("vinteratkomst_id")]
    public string VinteratkomstId { get; set; } = null!;

    /// <summary>Identifier of the means of access to a property in winter realised as UUID in the cadastral system.</summary>
    [JsonPropertyName("uuid_vinteratkomst")]
    public string UuidVinteratkomst { get; set; } = null!;

    /// <summary>Northward coordinate of the means of access to a property in winter.</summary>
    [JsonPropertyName("vinteratkomst_nord")]
    public string VinteratkomstNord { get; set; } = null!;

    /// <summary>Eastward coordinate of the means of access to a property in winter.</summary>
    [JsonPropertyName("vinteratkomst_oest")]
    public string VinteratkomstOest { get; set; } = null!;

    /// <summary>Name of county. Derived from <c>kommunenummer</c>.</summary>
    [JsonPropertyName("fylke")]
    public string Fylke { get; set; } = null!;

    /// <summary>Name of region. Derived from <c>fylke</c>.</summary>
    [JsonPropertyName("landsdel")]
    public string Landsdel { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
