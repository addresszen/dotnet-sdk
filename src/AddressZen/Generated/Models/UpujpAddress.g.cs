// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Japan UPU Address</summary>
/// <remarks>
/// A Japanese address from the Universal Postal Union's address file for Japan. Each address carries its postal code, prefecture, city, district and neighbourhood, a block or house number range and, where present, a building and an organisation name, in kanji, hiragana and Hepburn romanisation.
///
/// - Records are number ranges, not delivery points. One record covers <c>str_from_num</c> to <c>str_to_num</c> under the <c>str_evenodd</c> scheme, so a single record can stand for many premises. <c>address</c> is the one number selected from that range for the query, and <c>id</c> carries it after a <c>|</c>.
/// - There is no sub-premise detail. The finest elements are the block or house number and a building name. There is no unit, floor or sub-building field.
/// - The dataset carries no coordinates. <c>latitude</c> and <c>longitude</c> are always the empty string.
/// - The API indexes every address once per script, so the same address comes back as separate records with separate <c>id</c>s. <c>script</c> is <c>Hani</c> (kanji), <c>Hira</c> (hiragana) or <c>Latn</c> (Hepburn romanisation), and <c>language</c> is <c>ja</c> on all three. <c>en</c> is reserved for English building name synonyms and is not expected in practice.
///
/// Conventions:
///
/// - <c>line_1</c> is the block or house number alone and repeats <c>address</c>. There is no <c>line_2</c> or <c>line_3</c>. Build the rest of the address from <c>prefecture</c>, <c>city</c>, <c>district</c>, <c>neighbourhood</c> and <c>building_name</c>.
/// - A kanji or hiragana address is written as <c>〒</c>, the postcode, a space, then prefecture, city, district, neighbourhood, number and building name run together with no separators: <c>〒070-8006 北海道旭川市神楽六条十三丁目12-2</c>. A romanised address is the same elements comma separated after a bare postcode: <c>070-8006, Hokkaido, Asahikawa-shi, Kagura 6jo 13-Chome, 12-2</c>.
/// - On the romanised variant the API title cases the display fields and lower cases the Latin locality suffix before joining it on, giving <c>Asahikawa-shi</c> and <c>Nasu-machi</c>. The raw source fields are as supplied, so every <c>*_trans</c> field stays upper case.
/// - No field is null. A value the source does not carry is the empty string, and every field is present on every record.
/// - <c>id</c> is <c>upujp_</c> followed by a URL-safe base64 MD5 of the address line, suffixed <c>|</c> and the number when the record covers a range and one number has been resolved (<c>upujp_2ry6tOmv4gOAWU2v5CVxBw|12-2</c>).
/// - Alongside the resolved fields the record carries the source columns under their original names: <c>org_*</c> (organisation), <c>str_*</c> (street, number range and building), <c>sub_*</c> (district and neighbourhood) and <c>loc_*</c> (locality and administrative divisions 1 to 3). Most are empty for a typical residential address.
/// </remarks>
public sealed class UpujpAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Indicates the provenance of an address Known values: <c>upujp</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>Japan</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>JPN</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>JP</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>ja</c>, <c>en</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>ISO 15924 script of the address elements. Known values: <c>Hani</c>, <c>Hira</c>, <c>Latn</c>. Others may appear.</summary>
    [JsonPropertyName("script")]
    public string Script { get; set; } = null!;

    /// <summary>Address / House Number uniquely identifying the address along the specified street.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>The block or house number alone, identical to <c>address</c>. There is no <c>line_2</c> or <c>line_3</c>; build the rest of the address from <c>prefecture</c>, <c>city</c>, <c>district</c>, <c>neighbourhood</c> and <c>building_name</c>.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Preferred building name.</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    /// <summary>Preferred neighbourhood name.</summary>
    [JsonPropertyName("neighbourhood")]
    public string Neighbourhood { get; set; } = null!;

    /// <summary>Preferred district name.</summary>
    [JsonPropertyName("district")]
    public string District { get; set; } = null!;

    /// <summary>Preferred city name.</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>Preferred prefecture name.</summary>
    [JsonPropertyName("prefecture")]
    public string Prefecture { get; set; } = null!;

    /// <summary>Preferred postal code.</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>The latitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("latitude")]
    public Scalar Latitude { get; set; }

    /// <summary>The longitude of the address or postcode (WGS84).</summary>
    [JsonPropertyName("longitude")]
    public Scalar Longitude { get; set; }

    /// <summary>The unique identifier of an organisation.</summary>
    [JsonPropertyName("org_id")]
    public string OrgId { get; set; } = null!;

    /// <summary>Indicates the type of organisation.</summary>
    [JsonPropertyName("org_type_ind")]
    public Scalar OrgTypeInd { get; set; }

    /// <summary>Indicates the sub-type of the organisation.</summary>
    [JsonPropertyName("org_sub_type_ind")]
    public Scalar OrgSubTypeInd { get; set; }

    /// <summary>Locality identifier for the organisation.</summary>
    [JsonPropertyName("org_loc_id")]
    public string OrgLocId { get; set; } = null!;

    /// <summary>District identifier for the organisation.</summary>
    [JsonPropertyName("org_dis_id")]
    public string OrgDisId { get; set; } = null!;

    /// <summary>Neighbourhood identifier for the organisation.</summary>
    [JsonPropertyName("org_nei_id")]
    public string OrgNeiId { get; set; } = null!;

    /// <summary>Associated organisation identifier for the organisation.</summary>
    [JsonPropertyName("org_org_id")]
    public string OrgOrgId { get; set; } = null!;

    /// <summary>Name of the organisation.</summary>
    [JsonPropertyName("org_name")]
    public string OrgName { get; set; } = null!;

    /// <summary>Translated name of the organisation in Latin script.</summary>
    [JsonPropertyName("org_name_trans")]
    public string OrgNameTrans { get; set; } = null!;

    /// <summary>Suffix of the locality for the organisation.</summary>
    [JsonPropertyName("org_loc_sfx")]
    public string OrgLocSfx { get; set; } = null!;

    /// <summary>Translated suffix of the locality for the organisation in Latin script.</summary>
    [JsonPropertyName("org_loc_sfx_trans")]
    public string OrgLocSfxTrans { get; set; } = null!;

    /// <summary>Address of the organisation.</summary>
    [JsonPropertyName("org_adr")]
    public string OrgAdr { get; set; } = null!;

    /// <summary>Translated address of the organisation in Latin script.</summary>
    [JsonPropertyName("org_adr_trans")]
    public string OrgAdrTrans { get; set; } = null!;

    /// <summary>Indicates whether the organisation has a post office box.</summary>
    [JsonPropertyName("org_po_ind")]
    public Scalar OrgPoInd { get; set; }

    /// <summary>Post office box number or start of the post office box range associated with the organisation.</summary>
    [JsonPropertyName("org_po_start")]
    public string OrgPoStart { get; set; } = null!;

    /// <summary>End of the post office box range associated with the organisation.</summary>
    [JsonPropertyName("org_po_end")]
    public string OrgPoEnd { get; set; } = null!;

    /// <summary>Additional information about the organisation.</summary>
    [JsonPropertyName("org_dsc")]
    public string OrgDsc { get; set; } = null!;

    /// <summary>Translated additional information about the organisation in Latin script.</summary>
    [JsonPropertyName("org_dsc_trans")]
    public string OrgDscTrans { get; set; } = null!;

    /// <summary>Postal code for the organisation.</summary>
    [JsonPropertyName("org_pcode")]
    public string OrgPcode { get; set; } = null!;

    /// <summary>Final postal code for the organisation.</summary>
    [JsonPropertyName("org_pcode_fin")]
    public string OrgPcodeFin { get; set; } = null!;

    /// <summary>Script used for the organisation name.</summary>
    [JsonPropertyName("org_script")]
    public string OrgScript { get; set; } = null!;

    /// <summary>Language used for the organisation name.</summary>
    [JsonPropertyName("org_language")]
    public string OrgLanguage { get; set; } = null!;

    /// <summary>Identifier of the street (not unique).</summary>
    [JsonPropertyName("str_id")]
    public string StrId { get; set; } = null!;

    /// <summary>Permanent identifier of the street.</summary>
    [JsonPropertyName("str_key")]
    public string StrKey { get; set; } = null!;

    /// <summary>Locality identifier for the street.</summary>
    [JsonPropertyName("str_loc_id")]
    public string StrLocId { get; set; } = null!;

    /// <summary>District identifier for the street.</summary>
    [JsonPropertyName("str_dis_id")]
    public string StrDisId { get; set; } = null!;

    /// <summary>Neighbourhood identifier for the street.</summary>
    [JsonPropertyName("str_nei_id")]
    public string StrNeiId { get; set; } = null!;

    /// <summary>Associated organisation identifier for the street.</summary>
    [JsonPropertyName("str_org_id")]
    public string StrOrgId { get; set; } = null!;

    /// <summary>Prefix of the street name.</summary>
    [JsonPropertyName("str_pfx")]
    public string StrPfx { get; set; } = null!;

    /// <summary>Translated prefix of the street name in Latin script.</summary>
    [JsonPropertyName("str_pfx_trans")]
    public string StrPfxTrans { get; set; } = null!;

    /// <summary>Preceding qualifier of the street name.</summary>
    [JsonPropertyName("str_qlf_pre")]
    public string StrQlfPre { get; set; } = null!;

    /// <summary>Translated preceding qualifier of the street name in Latin script.</summary>
    [JsonPropertyName("str_qlf_pre_trans")]
    public string StrQlfPreTrans { get; set; } = null!;

    /// <summary>Succeeding qualifier of the street name.</summary>
    [JsonPropertyName("str_qlf_suc")]
    public string StrQlfSuc { get; set; } = null!;

    /// <summary>Translated succeeding qualifier of the street name in Latin script.</summary>
    [JsonPropertyName("str_qlf_suc_trans")]
    public string StrQlfSucTrans { get; set; } = null!;

    /// <summary>Name of the street.</summary>
    [JsonPropertyName("str_name")]
    public string StrName { get; set; } = null!;

    /// <summary>Translated name of the street in Latin script.</summary>
    [JsonPropertyName("str_name_trans")]
    public string StrNameTrans { get; set; } = null!;

    /// <summary>Suffix of the locality for the street.</summary>
    [JsonPropertyName("str_loc_sfx")]
    public string StrLocSfx { get; set; } = null!;

    /// <summary>Translated suffix of the locality for the street in Latin script.</summary>
    [JsonPropertyName("str_loc_sfx_trans")]
    public string StrLocSfxTrans { get; set; } = null!;

    /// <summary>Type of the street.</summary>
    [JsonPropertyName("str_type")]
    public string StrType { get; set; } = null!;

    /// <summary>Translated type of the street in Latin script.</summary>
    [JsonPropertyName("str_type_trans")]
    public string StrTypeTrans { get; set; } = null!;

    /// <summary>Abbreviation of the street type.</summary>
    [JsonPropertyName("str_type_abv")]
    public string StrTypeAbv { get; set; } = null!;

    /// <summary>Translated abbreviation of the street type in Latin script.</summary>
    [JsonPropertyName("str_type_abv_trans")]
    public string StrTypeAbvTrans { get; set; } = null!;

    /// <summary>Permanent identifier of the address.</summary>
    [JsonPropertyName("str_adr_num_key")]
    public string StrAdrNumKey { get; set; } = null!;

    /// <summary>Lowest address number on the street.</summary>
    [JsonPropertyName("str_from_num")]
    public Scalar StrFromNum { get; set; }

    /// <summary>Lowest unit number on the street.</summary>
    [JsonPropertyName("str_from_unit")]
    public string StrFromUnit { get; set; } = null!;

    /// <summary>Extension of the lowest address number on the street.</summary>
    [JsonPropertyName("str_from_alph")]
    public string StrFromAlph { get; set; } = null!;

    /// <summary>Highest address number on the street.</summary>
    [JsonPropertyName("str_to_num")]
    public Scalar StrToNum { get; set; }

    /// <summary>Highest unit number on the street.</summary>
    [JsonPropertyName("str_to_unit")]
    public string StrToUnit { get; set; } = null!;

    /// <summary>Extension of the highest address number on the street.</summary>
    [JsonPropertyName("str_to_alph")]
    public string StrToAlph { get; set; } = null!;

    /// <summary>Indicates whether the address range for this street contains even numbers, odd numbers, or both.</summary>
    [JsonPropertyName("str_evenodd")]
    public Scalar StrEvenodd { get; set; }

    /// <summary>Additional information about the street.</summary>
    [JsonPropertyName("str_dsc")]
    public string StrDsc { get; set; } = null!;

    /// <summary>Translated additional information about the street in Latin script.</summary>
    [JsonPropertyName("str_dsc_trans")]
    public string StrDscTrans { get; set; } = null!;

    /// <summary>Identifier of the building for the street.</summary>
    [JsonPropertyName("str_blg_id")]
    public string StrBlgId { get; set; } = null!;

    /// <summary>Name of the building for the street.</summary>
    [JsonPropertyName("str_blg_name")]
    public string StrBlgName { get; set; } = null!;

    /// <summary>Translated name of the building for the street in Latin script.</summary>
    [JsonPropertyName("str_blg_name_trans")]
    public string StrBlgNameTrans { get; set; } = null!;

    /// <summary>Type of the building for the street.</summary>
    [JsonPropertyName("str_blg_type")]
    public string StrBlgType { get; set; } = null!;

    /// <summary>Translated type of the building for the street in Latin script.</summary>
    [JsonPropertyName("str_blg_type_trans")]
    public string StrBlgTypeTrans { get; set; } = null!;

    /// <summary>Additional information about the building for the street.</summary>
    [JsonPropertyName("str_blg_dsc")]
    public string StrBlgDsc { get; set; } = null!;

    /// <summary>Translated additional information about the building for the street in Latin script.</summary>
    [JsonPropertyName("str_blg_dsc_trans")]
    public string StrBlgDscTrans { get; set; } = null!;

    /// <summary>Identifier of the associated street.</summary>
    [JsonPropertyName("str_ref_str_id")]
    public string StrRefStrId { get; set; } = null!;

    /// <summary>Postal code for the street.</summary>
    [JsonPropertyName("str_pcode")]
    public string StrPcode { get; set; } = null!;

    /// <summary>Script used for the street name.</summary>
    [JsonPropertyName("str_script")]
    public string StrScript { get; set; } = null!;

    /// <summary>Language used for the street name.</summary>
    [JsonPropertyName("str_language")]
    public string StrLanguage { get; set; } = null!;

    /// <summary>Unique identifier of the district.</summary>
    [JsonPropertyName("sub_dis_id")]
    public string SubDisId { get; set; } = null!;

    /// <summary>Permanent identifier of the district.</summary>
    [JsonPropertyName("sub_dis_key")]
    public string SubDisKey { get; set; } = null!;

    /// <summary>Locality identifier for the subdivision.</summary>
    [JsonPropertyName("sub_loc_id")]
    public string SubLocId { get; set; } = null!;

    /// <summary>Suffix of the locality for the subdivision.</summary>
    [JsonPropertyName("sub_loc_sfx")]
    public string SubLocSfx { get; set; } = null!;

    /// <summary>Translated suffix of the locality for the subdivision in Latin script.</summary>
    [JsonPropertyName("sub_loc_sfx_trans")]
    public string SubLocSfxTrans { get; set; } = null!;

    /// <summary>Name of the district.</summary>
    [JsonPropertyName("sub_dis_name")]
    public string SubDisName { get; set; } = null!;

    /// <summary>Translated name of the district in Latin script.</summary>
    [JsonPropertyName("sub_dis_name_trans")]
    public string SubDisNameTrans { get; set; } = null!;

    /// <summary>Suffix of the district.</summary>
    [JsonPropertyName("sub_dis_sfx")]
    public string SubDisSfx { get; set; } = null!;

    /// <summary>Translated suffix of the district in Latin script.</summary>
    [JsonPropertyName("sub_dis_sfx_trans")]
    public string SubDisSfxTrans { get; set; } = null!;

    /// <summary>Additional information about the district.</summary>
    [JsonPropertyName("sub_dis_dsc")]
    public string SubDisDsc { get; set; } = null!;

    /// <summary>Translated additional information about the district in Latin script.</summary>
    [JsonPropertyName("sub_dis_dsc_trans")]
    public string SubDisDscTrans { get; set; } = null!;

    /// <summary>Postal code for the district.</summary>
    [JsonPropertyName("sub_dis_pcode")]
    public string SubDisPcode { get; set; } = null!;

    /// <summary>Final postal code for the district.</summary>
    [JsonPropertyName("sub_dis_pcode_fin")]
    public string SubDisPcodeFin { get; set; } = null!;

    /// <summary>Identifier of the neighbourhood.</summary>
    [JsonPropertyName("sub_nei_id")]
    public string SubNeiId { get; set; } = null!;

    /// <summary>Permanent identifier of the neighbourhood.</summary>
    [JsonPropertyName("sub_nei_key")]
    public string SubNeiKey { get; set; } = null!;

    /// <summary>Name of the neighbourhood.</summary>
    [JsonPropertyName("sub_nei_name")]
    public string SubNeiName { get; set; } = null!;

    /// <summary>Translated name of the neighbourhood in Latin script.</summary>
    [JsonPropertyName("sub_nei_name_trans")]
    public string SubNeiNameTrans { get; set; } = null!;

    /// <summary>Suffix of the neighbourhood.</summary>
    [JsonPropertyName("sub_nei_sfx")]
    public string SubNeiSfx { get; set; } = null!;

    /// <summary>Translated suffix of the neighbourhood in Latin script.</summary>
    [JsonPropertyName("sub_nei_sfx_trans")]
    public string SubNeiSfxTrans { get; set; } = null!;

    /// <summary>Start of the range of zone numbers to which the neighbourhood postal code corresponds.</summary>
    [JsonPropertyName("sub_nei_zone_from")]
    public string SubNeiZoneFrom { get; set; } = null!;

    /// <summary>End of the range of zone numbers to which the neighbourhood postal code corresponds.</summary>
    [JsonPropertyName("sub_nei_zone_to")]
    public string SubNeiZoneTo { get; set; } = null!;

    /// <summary>Additional information about the neighbourhood.</summary>
    [JsonPropertyName("sub_nei_dsc")]
    public string SubNeiDsc { get; set; } = null!;

    /// <summary>Translated additional information about the neighbourhood in Latin script.</summary>
    [JsonPropertyName("sub_nei_dsc_trans")]
    public string SubNeiDscTrans { get; set; } = null!;

    /// <summary>Postal code for the neighbourhood.</summary>
    [JsonPropertyName("sub_nei_pcode")]
    public string SubNeiPcode { get; set; } = null!;

    /// <summary>Script used for the subdivision names.</summary>
    [JsonPropertyName("sub_script")]
    public string SubScript { get; set; } = null!;

    /// <summary>Language used for the subdivision names.</summary>
    [JsonPropertyName("sub_language")]
    public string SubLanguage { get; set; } = null!;

    /// <summary>Unique identifier of the locality.</summary>
    [JsonPropertyName("loc_id")]
    public string LocId { get; set; } = null!;

    /// <summary>Permanent identifier of the locality.</summary>
    [JsonPropertyName("loc_key")]
    public string LocKey { get; set; } = null!;

    /// <summary>Identifier of administrative division 1.</summary>
    [JsonPropertyName("loc_adm1_id")]
    public string LocAdm1Id { get; set; } = null!;

    /// <summary>Permanent identifier of administrative division 1.</summary>
    [JsonPropertyName("loc_adm1_key")]
    public string LocAdm1Key { get; set; } = null!;

    /// <summary>Name of administrative division 1.</summary>
    [JsonPropertyName("loc_adm1_name")]
    public string LocAdm1Name { get; set; } = null!;

    /// <summary>Translated name of administrative division 1 in Latin script.</summary>
    [JsonPropertyName("loc_adm1_name_trans")]
    public string LocAdm1NameTrans { get; set; } = null!;

    /// <summary>Suffix of administrative division 1.</summary>
    [JsonPropertyName("loc_adm1_sfx")]
    public string LocAdm1Sfx { get; set; } = null!;

    /// <summary>Translated suffix of administrative division 1 in Latin script.</summary>
    [JsonPropertyName("loc_adm1_sfx_trans")]
    public string LocAdm1SfxTrans { get; set; } = null!;

    /// <summary>Abbreviation of administrative division 1.</summary>
    [JsonPropertyName("loc_adm1_abv")]
    public string LocAdm1Abv { get; set; } = null!;

    /// <summary>Translated abbreviation of administrative division 1 in Latin script.</summary>
    [JsonPropertyName("loc_adm1_abv_trans")]
    public string LocAdm1AbvTrans { get; set; } = null!;

    /// <summary>Identifier of administrative division 2.</summary>
    [JsonPropertyName("loc_adm2_id")]
    public string LocAdm2Id { get; set; } = null!;

    /// <summary>Permanent identifier of administrative division 2.</summary>
    [JsonPropertyName("loc_adm2_key")]
    public string LocAdm2Key { get; set; } = null!;

    /// <summary>Name of administrative division 2.</summary>
    [JsonPropertyName("loc_adm2_name")]
    public string LocAdm2Name { get; set; } = null!;

    /// <summary>Translated name of administrative division 2 in Latin script.</summary>
    [JsonPropertyName("loc_adm2_name_trans")]
    public string LocAdm2NameTrans { get; set; } = null!;

    /// <summary>Suffix of administrative division 2.</summary>
    [JsonPropertyName("loc_adm2_sfx")]
    public string LocAdm2Sfx { get; set; } = null!;

    /// <summary>Translated suffix of administrative division 2 in Latin script.</summary>
    [JsonPropertyName("loc_adm2_sfx_trans")]
    public string LocAdm2SfxTrans { get; set; } = null!;

    /// <summary>Abbreviation of administrative division 2.</summary>
    [JsonPropertyName("loc_adm2_abv")]
    public string LocAdm2Abv { get; set; } = null!;

    /// <summary>Translated abbreviation of administrative division 2 in Latin script.</summary>
    [JsonPropertyName("loc_adm2_abv_trans")]
    public string LocAdm2AbvTrans { get; set; } = null!;

    /// <summary>Identifier of administrative division 3.</summary>
    [JsonPropertyName("loc_adm3_id")]
    public string LocAdm3Id { get; set; } = null!;

    /// <summary>Permanent identifier of administrative division 3.</summary>
    [JsonPropertyName("loc_adm3_key")]
    public string LocAdm3Key { get; set; } = null!;

    /// <summary>Name of administrative division 3.</summary>
    [JsonPropertyName("loc_adm3_name")]
    public string LocAdm3Name { get; set; } = null!;

    /// <summary>Translated name of administrative division 3 in Latin script.</summary>
    [JsonPropertyName("loc_adm3_name_trans")]
    public string LocAdm3NameTrans { get; set; } = null!;

    /// <summary>Suffix of administrative division 3.</summary>
    [JsonPropertyName("loc_adm3_sfx")]
    public string LocAdm3Sfx { get; set; } = null!;

    /// <summary>Translated suffix of administrative division 3 in Latin script.</summary>
    [JsonPropertyName("loc_adm3_sfx_trans")]
    public string LocAdm3SfxTrans { get; set; } = null!;

    /// <summary>Abbreviation of administrative division 3.</summary>
    [JsonPropertyName("loc_adm3_abv")]
    public string LocAdm3Abv { get; set; } = null!;

    /// <summary>Translated abbreviation of administrative division 3 in Latin script.</summary>
    [JsonPropertyName("loc_adm3_abv_trans")]
    public string LocAdm3AbvTrans { get; set; } = null!;

    /// <summary>Name of the locality.</summary>
    [JsonPropertyName("loc_name")]
    public string LocName { get; set; } = null!;

    /// <summary>Translated name of the locality in Latin script.</summary>
    [JsonPropertyName("loc_name_trans")]
    public string LocNameTrans { get; set; } = null!;

    /// <summary>Suffix of the locality.</summary>
    [JsonPropertyName("loc_sfx")]
    public string LocSfx { get; set; } = null!;

    /// <summary>Translated suffix of the locality in Latin script.</summary>
    [JsonPropertyName("loc_sfx_trans")]
    public string LocSfxTrans { get; set; } = null!;

    /// <summary>Postal code of the locality.</summary>
    [JsonPropertyName("loc_pcode")]
    public string LocPcode { get; set; } = null!;

    /// <summary>Final postal code of the locality.</summary>
    [JsonPropertyName("loc_pcode_fin")]
    public string LocPcodeFin { get; set; } = null!;

    /// <summary>Additional information about the locality.</summary>
    [JsonPropertyName("loc_dsc")]
    public string LocDsc { get; set; } = null!;

    /// <summary>Translated additional information about the locality in Latin script.</summary>
    [JsonPropertyName("loc_dsc_trans")]
    public string LocDscTrans { get; set; } = null!;

    /// <summary>Script used for the locality names.</summary>
    [JsonPropertyName("loc_script")]
    public string LocScript { get; set; } = null!;

    /// <summary>Language used for the locality names.</summary>
    [JsonPropertyName("loc_language")]
    public string LocLanguage { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
