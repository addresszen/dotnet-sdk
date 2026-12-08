// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Netherlands Kadaster Address</summary>
/// <remarks>
/// A Netherlands address as recorded in the Kadaster BAG (Basisregistratie Adressen en Gebouwen), the Dutch national register of addresses and buildings.
///
/// Fields are grouped by the BAG object they originate from: the verblijfsobject (unprefixed) and the related <c>nummeraanduidingen_</c>, <c>pand_</c>, <c>openbare_ruimte_</c> and <c>woonplaats_</c> objects.
/// </remarks>
public sealed class KadasterAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Dataset the address originates from. Known values: <c>kadaster</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Netherlands</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>NLD</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>NL</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>First address line: street name followed by house number.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>nl</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>House number, uniquely identifying the address along the specified street. Combines huisnummer, huisletter and huisnummertoevoeging.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>The unique identifier of a BAG verblijfsobject.</summary>
    [JsonPropertyName("identificatie")]
    public string Identificatie { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The purpose of use of the verblijfsobject. E.g. <c>woonfunctie</c> (residential), <c>kantoorfunctie</c> (office), <c>winkelfunctie</c> (retail).</summary>
    [JsonPropertyName("gebruiksdoel")]
    public string Gebruiksdoel { get; set; } = null!;

    /// <summary>The floor area of the verblijfsobject in square metres.</summary>
    [JsonPropertyName("oppervlakte")]
    public long Oppervlakte { get; set; }

    /// <summary>Verblijfsobject status. E.g. <c>Verblijfsobject in gebruik</c> (in use).</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    /// <summary>Indicates that a verblijfsobject has been included in the registry as a result of an observation, without there being a regular source document for this inclusion at the time of registration.</summary>
    [JsonPropertyName("geconstateerd")]
    public bool Geconstateerd { get; set; }

    /// <summary>Date on which the verblijfsobject source document was created.</summary>
    [JsonPropertyName("documentdatum")]
    public string Documentdatum { get; set; } = null!;

    /// <summary>The unique identifier of the verblijfsobject source document.</summary>
    [JsonPropertyName("documentnummer")]
    public string Documentnummer { get; set; } = null!;

    [JsonPropertyName("voorkomenidentificatie")]
    public Scalar Voorkomenidentificatie { get; set; }

    /// <summary>The time at which a version of a verblijfsobject is valid in reality in accordance with the effective date in the source document. ISO 8601 timestamp.</summary>
    [JsonPropertyName("begin_geldigheid")]
    public string BeginGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a verblijfsobject is no longer valid in reality. ISO 8601 timestamp.</summary>
    [JsonPropertyName("eind_geldigheid")]
    public string EindGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a verblijfsobject is registered by the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("tijdstip_registratie")]
    public string TijdstipRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a verblijfsobject is no longer valid according to the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("eind_registratie")]
    public string EindRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a verblijfsobject is registered in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("tijdstip_registratie_lv")]
    public string TijdstipRegistratieLv { get; set; } = null!;

    /// <summary>The time at which a version of a verblijfsobject is no longer valid in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("tijdstip_eind_registratie_lv")]
    public string TijdstipEindRegistratieLv { get; set; } = null!;

    /// <summary>The unique identifier of a BAG nummeraanduidingen object.</summary>
    [JsonPropertyName("nummeraanduidingen_identificatie")]
    public string NummeraanduidingenIdentificatie { get; set; } = null!;

    /// <summary>The house number assigned to a nummeraanduiding object by or on behalf of the municipal council.</summary>
    [JsonPropertyName("nummeraanduidingen_huisnummer")]
    public string NummeraanduidingenHuisnummer { get; set; } = null!;

    /// <summary>A further addition to a house number, or to a combination of house number and house letter, granted by or on behalf of the municipal council with regard to a nummeraanduiding object.</summary>
    [JsonPropertyName("nummeraanduidingen_huisnummertoevoeging")]
    public string NummeraanduidingenHuisnummertoevoeging { get; set; } = null!;

    /// <summary>An addition to a house number in the form of an alphanumeric character assigned by or on behalf of the municipal council with regard to a nummeraanduiding object.</summary>
    [JsonPropertyName("nummeraanduidingen_huisletter")]
    public string NummeraanduidingenHuisletter { get; set; } = null!;

    /// <summary>A code determined by PostNL associated with a specific combination of a street name and a house number. Normalised to <c>1234 AB</c>.</summary>
    [JsonPropertyName("nummeraanduidingen_postcode")]
    public string NummeraanduidingenPostcode { get; set; } = null!;

    /// <summary>The nature of the nummeraanduiding object. Currently always <c>Verblijfsobject</c>.</summary>
    [JsonPropertyName("nummeraanduidingen_type_adresseerbaar_object")]
    public string NummeraanduidingenTypeAdresseerbaarObject { get; set; } = null!;

    /// <summary>The status of the nummeraanduiding object. E.g. <c>Naamgeving uitgegeven</c> (name issued), <c>Naamgeving ingetrokken</c> (name withdrawn).</summary>
    [JsonPropertyName("nummeraanduidingen_status")]
    public string NummeraanduidingenStatus { get; set; } = null!;

    /// <summary>Indicates that a nummeraanduidingen object has been included in the registry as a result of an observation, without there being a regular source document for this inclusion at the time of registration.</summary>
    [JsonPropertyName("nummeraanduidingen_geconstateerd")]
    public bool NummeraanduidingenGeconstateerd { get; set; }

    /// <summary>Date on which the nummeraanduidingen object source document was created. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_documentdatum")]
    public string NummeraanduidingenDocumentdatum { get; set; } = null!;

    /// <summary>The unique identifier of the nummeraanduidingen object source document.</summary>
    [JsonPropertyName("nummeraanduidingen_documentnummer")]
    public string NummeraanduidingenDocumentnummer { get; set; } = null!;

    [JsonPropertyName("nummeraanduidingen_voorkomenidentificatie")]
    public Scalar NummeraanduidingenVoorkomenidentificatie { get; set; }

    /// <summary>The time at which a version of a nummeraanduidingen object is valid in reality in accordance with the effective date in the source document. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_begin_geldigheid")]
    public string NummeraanduidingenBeginGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a nummeraanduidingen object is no longer valid in reality. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_eind_geldigheid")]
    public string NummeraanduidingenEindGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a nummeraanduidingen object is registered by the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_tijdstip_registratie")]
    public string NummeraanduidingenTijdstipRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a nummeraanduidingen object is no longer valid according to the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_eind_registratie")]
    public string NummeraanduidingenEindRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a nummeraanduidingen object is registered in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_tijdstip_registratie_lv")]
    public string NummeraanduidingenTijdstipRegistratieLv { get; set; } = null!;

    /// <summary>The time at which a version of a nummeraanduidingen object is no longer valid in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("nummeraanduidingen_tijdstip_eind_registratie_lv")]
    public string NummeraanduidingenTijdstipEindRegistratieLv { get; set; } = null!;

    /// <summary>The unique identifier of a BAG pand object.</summary>
    [JsonPropertyName("pand_identificatie")]
    public string PandIdentificatie { get; set; } = null!;

    [JsonPropertyName("pand_oorspronkelijk_bouwjaar")]
    public Scalar PandOorspronkelijkBouwjaar { get; set; }

    /// <summary>The status of the pand object. E.g. <c>Pand in gebruik</c> (building in use).</summary>
    [JsonPropertyName("pand_status")]
    public string PandStatus { get; set; } = null!;

    /// <summary>Indicates that a pand object has been included in the registry as a result of an observation, without there being a regular source document for this inclusion at the time of registration.</summary>
    [JsonPropertyName("pand_geconstateerd")]
    public bool PandGeconstateerd { get; set; }

    /// <summary>Date on which the pand object source document was created. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_documentdatum")]
    public string PandDocumentdatum { get; set; } = null!;

    /// <summary>The unique identifier of the pand object source document.</summary>
    [JsonPropertyName("pand_documentnummer")]
    public string PandDocumentnummer { get; set; } = null!;

    [JsonPropertyName("pand_voorkomenidentificatie")]
    public Scalar PandVoorkomenidentificatie { get; set; }

    /// <summary>The time at which a version of a pand object is valid in reality in accordance with the effective date in the source document. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_begin_geldigheid")]
    public string PandBeginGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a pand object is no longer valid in reality. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_eind_geldigheid")]
    public string PandEindGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a pand object is registered by the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_tijdstip_registratie")]
    public string PandTijdstipRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a pand object is no longer valid according to the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_eind_registratie")]
    public string PandEindRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a pand object is registered in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_tijdstip_registratie_lv")]
    public string PandTijdstipRegistratieLv { get; set; } = null!;

    /// <summary>The time at which a version of a pand object is no longer valid in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("pand_tijdstip_eind_registratie_lv")]
    public string PandTijdstipEindRegistratieLv { get; set; } = null!;

    /// <summary>The unique identifier of a BAG openbare ruimte object.</summary>
    [JsonPropertyName("openbare_ruimte_identificatie")]
    public string OpenbareRuimteIdentificatie { get; set; } = null!;

    /// <summary>The name assigned to an openbare ruimte object by or on behalf of the municipal council. Usually the street name.</summary>
    [JsonPropertyName("openbare_ruimte_naam")]
    public string OpenbareRuimteNaam { get; set; } = null!;

    /// <summary>The nature of the openbare ruimte object. E.g. <c>Weg</c> (road), <c>Water</c>, <c>Spoorbaan</c> (railway).</summary>
    [JsonPropertyName("openbare_ruimte_type")]
    public string OpenbareRuimteType { get; set; } = null!;

    /// <summary>The status of the openbare ruimte object. E.g. <c>Naamgeving uitgegeven</c> (name issued).</summary>
    [JsonPropertyName("openbare_ruimte_status")]
    public string OpenbareRuimteStatus { get; set; } = null!;

    /// <summary>Indicates that an openbare ruimte object has been included in the registry as a result of an observation, without there being a regular source document for this inclusion at the time of registration.</summary>
    [JsonPropertyName("openbare_ruimte_geconstateerd")]
    public bool OpenbareRuimteGeconstateerd { get; set; }

    /// <summary>Date on which the openbare ruimte object source document was created. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_documentdatum")]
    public string OpenbareRuimteDocumentdatum { get; set; } = null!;

    /// <summary>The unique identifier of the openbare ruimte object source document.</summary>
    [JsonPropertyName("openbare_ruimte_documentnummer")]
    public string OpenbareRuimteDocumentnummer { get; set; } = null!;

    [JsonPropertyName("openbare_ruimte_voorkomenidentificatie")]
    public Scalar OpenbareRuimteVoorkomenidentificatie { get; set; }

    /// <summary>The time at which a version of an openbare ruimte object is valid in reality in accordance with the effective date in the source document. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_begin_geldigheid")]
    public string OpenbareRuimteBeginGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of an openbare ruimte object is no longer valid in reality. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_eind_geldigheid")]
    public string OpenbareRuimteEindGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of an openbare ruimte object is registered by the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_tijdstip_registratie")]
    public string OpenbareRuimteTijdstipRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of an openbare ruimte object is no longer valid according to the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_eind_registratie")]
    public string OpenbareRuimteEindRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of an openbare ruimte object is registered in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_tijdstip_registratie_lv")]
    public string OpenbareRuimteTijdstipRegistratieLv { get; set; } = null!;

    /// <summary>The time at which a version of an openbare ruimte object is no longer valid in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("openbare_ruimte_tijdstip_eind_registratie_lv")]
    public string OpenbareRuimteTijdstipEindRegistratieLv { get; set; } = null!;

    /// <summary>An abbreviated name assigned to an openbare ruimte object if its name is longer than 24 characters.</summary>
    [JsonPropertyName("openbare_ruimte_verkorte_naam")]
    public string OpenbareRuimteVerkorteNaam { get; set; } = null!;

    /// <summary>The unique identifier of a BAG woonplaats object.</summary>
    [JsonPropertyName("woonplaats_identificatie")]
    public string WoonplaatsIdentificatie { get; set; } = null!;

    /// <summary>The name assigned to a woonplaats object by or on behalf of the municipal council. The town or city name.</summary>
    [JsonPropertyName("woonplaats_naam")]
    public string WoonplaatsNaam { get; set; } = null!;

    /// <summary>The status of the woonplaats object. E.g. <c>Woonplaats aangewezen</c> (place of residence designated).</summary>
    [JsonPropertyName("woonplaats_status")]
    public string WoonplaatsStatus { get; set; } = null!;

    /// <summary>Indicates that a woonplaats object has been included in the registry as a result of an observation, without there being a regular source document for this inclusion at the time of registration.</summary>
    [JsonPropertyName("woonplaats_geconstateerd")]
    public bool WoonplaatsGeconstateerd { get; set; }

    /// <summary>Date on which the woonplaats object source document was created. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_documentdatum")]
    public string WoonplaatsDocumentdatum { get; set; } = null!;

    /// <summary>The unique identifier of the woonplaats object source document.</summary>
    [JsonPropertyName("woonplaats_documentnummer")]
    public string WoonplaatsDocumentnummer { get; set; } = null!;

    [JsonPropertyName("woonplaats_voorkomenidentificatie")]
    public Scalar WoonplaatsVoorkomenidentificatie { get; set; }

    /// <summary>The time at which a version of a woonplaats object is valid in reality in accordance with the effective date in the source document. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_begin_geldigheid")]
    public string WoonplaatsBeginGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a woonplaats object is no longer valid in reality. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_eind_geldigheid")]
    public string WoonplaatsEindGeldigheid { get; set; } = null!;

    /// <summary>The time at which a version of a woonplaats object is registered by the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_tijdstip_registratie")]
    public string WoonplaatsTijdstipRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a woonplaats object is no longer valid according to the bronhouder. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_eind_registratie")]
    public string WoonplaatsEindRegistratie { get; set; } = null!;

    /// <summary>The time at which a version of a woonplaats object is registered in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_tijdstip_registratie_lv")]
    public string WoonplaatsTijdstipRegistratieLv { get; set; } = null!;

    /// <summary>The time at which a version of a woonplaats object is no longer valid in the Landelijke Voorziening BAG. ISO 8601 timestamp.</summary>
    [JsonPropertyName("woonplaats_tijdstip_eind_registratie_lv")]
    public string WoonplaatsTijdstipEindRegistratieLv { get; set; } = null!;

    /// <summary>Province the address falls in, derived from the postcode. Known values: <c>Drenthe</c>, <c>Flevoland</c>, <c>Friesland</c>, <c>Gelderland</c>, <c>Groningen</c>, <c>Limburg</c>, <c>Noord-Brabant</c>, <c>Noord-Holland</c>, <c>Overijssel</c>, <c>Utrecht</c>, <c>Zeeland</c>, <c>Zuid-Holland</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("provincie")]
    public string Provincie { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
