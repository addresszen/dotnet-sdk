// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>AddressBase Premium Address</summary>
/// <remarks>
/// A property record from Ordnance Survey's AddressBase Premium, Ordnance Survey's most detailed address dataset for Great Britain. Each record is a Basic Land and Property Unit (BLPU) keyed by its UPRN. Alongside the Royal Mail delivery point it carries the local authority address (<c>pao_*</c>, <c>sao_*</c>, <c>usrn</c>), classification (<c>classification_code</c>), lifecycle (<c>logical_status</c>, <c>blpu_state</c>), coordinates, Welsh alternatives (<c>welsh_*</c>), the street record (<c>street_*</c>) and cross references to OS MasterMap (<c>toid</c>), the Valuation Office Agency (<c>council_tax_ref</c>, <c>ndr_ref</c>) and ONS (<c>ons_ward_code</c>, <c>ons_parish_code</c>). Ordnance Survey publishes around 40 million records and refreshes them every six weeks.
///
/// How it differs from the neighbouring datasets:
///
/// - **AddressBase Core** (<c>ab</c>) is a weekly, flat cut of the current approved records: one row per UPRN with coordinates, a two-character classification and the key identifiers. It carries no history, no provisional records, no Welsh alternatives, no local authority address breakdown and no street, VOA or ONS cross references.
/// - **Royal Mail PAF** (<c>paf</c>) lists delivery points, keyed by UDPRN. The vast majority of PAF addresses are matched to a UPRN, but there will always be a small number (~1%) with no corresponding record on AddressBase Premium. PAF holds around 30 million GB delivery points against AddressBase Premium's 40 million UPRNs; the difference is non-postal objects (substations, car parks, sites under construction), provisional and historic records. Every GB PAF delivery point appears here as the <c>dpa_*</c> record.
/// - **OS NGD Address** carries the same content restructured into feature types with daily currency. AddressBase Premium is not being retired. The Ordnance Survey end of life notice for autumn 2027 covers AddressBase and AddressBase Plus only.
/// </remarks>
public sealed class AbpAddress : INativeRecord
{
    /// <summary>Unique Property Reference Number - a persistent identifier for a Basic Land and Property Unit (BLPU). Up to 12 digits. Primary key for the BLPU spine. Carried as a string to preserve precision (12-digit values can exceed Number.MAX_SAFE_INTEGER).</summary>
    [JsonPropertyName("uprn")]
    public string Uprn { get; set; } = null!;

    /// <summary>UPRN of the parent record where a parent-child relationship exists (flats sharing a building entrance, sub-units of a parent property).</summary>
    [JsonPropertyName("parent_uprn")]
    public string? ParentUprn { get; set; }

    /// <summary>Logical lifecycle status of the BLPU. <c>1</c> Approved, <c>6</c> Provisional, <c>8</c> Historical. BLPU records do not take value <c>3</c> (alternative).</summary>
    [JsonPropertyName("logical_status")]
    public long LogicalStatus { get; set; }

    /// <summary>Physical state of the BLPU. <c>1</c> Under construction, <c>2</c> In use, <c>3</c> Unoccupied / vacant / derelict, <c>4</c> No longer existing, <c>6</c> Planning permission granted.</summary>
    [JsonPropertyName("blpu_state")]
    public string? BlpuState { get; set; }

    /// <summary>Date the BLPU achieved its current state.</summary>
    [JsonPropertyName("blpu_state_date")]
    public string? BlpuStateDate { get; set; }

    /// <summary>Country containing the BLPU, determined by intersection with OS Boundary-Line. <c>E</c> England, <c>W</c> Wales, <c>S</c> Scotland, <c>N</c> Northern Ireland, <c>L</c> Channel Islands, <c>M</c> Isle of Man, <c>J</c> not assigned to a country.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Latitude coordinate in the ETRS89 coordinate reference system.</summary>
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    /// <summary>Longitude coordinate in the ETRS89 coordinate reference system.</summary>
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    /// <summary>X location in metres on the OSGB36 British National Grid (precision 8, scale 2).</summary>
    [JsonPropertyName("x_coordinate")]
    public double XCoordinate { get; set; }

    /// <summary>Y location in metres on the OSGB36 British National Grid (precision 9, scale 2).</summary>
    [JsonPropertyName("y_coordinate")]
    public double YCoordinate { get; set; }

    /// <summary>Representative Point Code - reliability of the BLPU's coordinate, as assessed by the local authority custodian. <c>1</c> Central internal, <c>2</c> General internal, <c>3</c> Transitional, <c>4</c> Street location, <c>5</c> Postcode unit, <c>9</c> Low accuracy.</summary>
    [JsonPropertyName("rpc")]
    public long? Rpc { get; set; }

    /// <summary>4-digit identifier of the Local Authority responsible for maintaining the record.</summary>
    [JsonPropertyName("local_custodian_code")]
    public long LocalCustodianCode { get; set; }

    /// <summary>Whether the address can receive mail per AddressBase rules. <c>D</c> linked to PAF, <c>N</c> not a postal address, <c>C</c> postal with a PAF-linked parent, <c>L</c> postal based on Local Authority information.</summary>
    [JsonPropertyName("addressbase_postal")]
    public string AddressbasePostal { get; set; } = null!;

    /// <summary>Royal Mail PAF postcode, locally assigned by the custodian, or spatially derived where no PAF match exists. Up to 8 characters.</summary>
    [JsonPropertyName("postcode_locator")]
    public string PostcodeLocator { get; set; } = null!;

    /// <summary>Count of child UPRNs for this record where parent-child relationships exist.</summary>
    [JsonPropertyName("multi_occ_count")]
    public long MultiOccCount { get; set; }

    /// <summary>Date the address record was inserted into the database.</summary>
    [JsonPropertyName("blpu_start_date")]
    public string? BlpuStartDate { get; set; }

    /// <summary>Date the address record was closed in the database.</summary>
    [JsonPropertyName("blpu_end_date")]
    public string? BlpuEndDate { get; set; }

    /// <summary>Date of the most recent attribute change on the BLPU record.</summary>
    [JsonPropertyName("blpu_last_update_date")]
    public string? BlpuLastUpdateDate { get; set; }

    /// <summary>Date the record was inserted into the Local Authority database.</summary>
    [JsonPropertyName("blpu_entry_date")]
    public string? BlpuEntryDate { get; set; }

    /// <summary>Royal Mail's Unique Delivery Point Reference Number - primary key for the Delivery Point Address (DPA) record. Up to 8 digits. NULL for non-postal UPRNs.</summary>
    [JsonPropertyName("udprn")]
    public string? Udprn { get; set; }

    /// <summary>Royal Mail-recognised organisation name from DPA, falling back to the AddressBase Organisation record's <c>organisation</c> when DPA is absent. Title-cased.</summary>
    [JsonPropertyName("organisation_name")]
    public string? OrganisationName { get; set; }

    /// <summary>Registered legal name from the AddressBase Organisation record.</summary>
    [JsonPropertyName("legal_name")]
    public string? LegalName { get; set; }

    /// <summary>Subdivision of an organisation that receives mail at a distinct delivery point. Requires <c>organisation_name</c> to be present. Title-cased.</summary>
    [JsonPropertyName("department_name")]
    public string? DepartmentName { get; set; }

    /// <summary>Property subdivision identifier (e.g. flat number). Requires <c>building_name</c> or <c>building_number</c>. Title-cased. Falls back to the LPI's <c>sao_text</c> when there is no delivery point.</summary>
    [JsonPropertyName("sub_building_name")]
    public string? SubBuildingName { get; set; }

    /// <summary>Descriptive name applied to a single building or small group of buildings. Title-cased. Falls back to the LPI's SAO number/range plus <c>pao_text</c> when there is no delivery point.</summary>
    [JsonPropertyName("building_name")]
    public string? BuildingName { get; set; }

    /// <summary>Numeric identifier for a single building or small group of buildings. Complex number formats (e.g. "12A") go in <c>building_name</c> or <c>sub_building_name</c>. Falls back to the LPI's <c>pao_start_number</c> when there is no delivery point and that number is a bare integer - a suffixed or ranged PAO number is folded onto <c>thoroughfare</c> instead.</summary>
    [JsonPropertyName("building_number")]
    public long? BuildingNumber { get; set; }

    /// <summary>Named thoroughfare within another named thoroughfare. Requires <c>thoroughfare</c> to be present. Title-cased.</summary>
    [JsonPropertyName("dependent_thoroughfare")]
    public string? DependentThoroughfare { get; set; }

    /// <summary>Road, track or named access route with Royal Mail delivery points. Title-cased. Falls back to the LPI street's <c>street_description</c> (with a suffixed or ranged PAO number prefixed) when there is no delivery point.</summary>
    [JsonPropertyName("thoroughfare")]
    public string? Thoroughfare { get; set; }

    /// <summary>Estate or area name used to distinguish similar thoroughfares within a dependent locality. Requires <c>dependent_locality</c>. Title-cased.</summary>
    [JsonPropertyName("double_dependent_locality")]
    public string? DoubleDependentLocality { get; set; }

    /// <summary>Subdivision of a post town to differentiate same-name thoroughfares. Title-cased. Falls back to the LPI street's <c>street_locality</c> when there is no delivery point.</summary>
    [JsonPropertyName("dependent_locality")]
    public string? DependentLocality { get; set; }

    /// <summary>Town or city of the Royal Mail sorting office serving this record. Capitalised. Falls back to the LPI street's <c>street_town</c> when there is no delivery point; NULL when neither is present.</summary>
    [JsonPropertyName("post_town")]
    public string? PostTown { get; set; }

    /// <summary>Royal Mail postcode from DPA, falling back to BLPU's <c>postcode_locator</c> when no Royal Mail delivery point exists. Uppercased, with single space between outward and inward portions.</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>Royal Mail postal-user category. <c>S</c> Small user (e.g. a residential property), <c>L</c> Large user (e.g. a large commercial company).</summary>
    [JsonPropertyName("postcode_type")]
    public string? PostcodeType { get; set; }

    /// <summary>Two-character code uniquely identifying an individual delivery point within a postcode (Royal Mail DPS).</summary>
    [JsonPropertyName("delivery_point_suffix")]
    public string? DeliveryPointSuffix { get; set; }

    /// <summary>Post Office Box number.</summary>
    [JsonPropertyName("po_box_number")]
    public string? PoBoxNumber { get; set; }

    /// <summary>Welsh translation of <c>dependent_thoroughfare</c>. Requires <c>welsh_thoroughfare</c>.</summary>
    [JsonPropertyName("welsh_dependent_thoroughfare")]
    public string? WelshDependentThoroughfare { get; set; }

    /// <summary>Welsh translation of <c>thoroughfare</c>.</summary>
    [JsonPropertyName("welsh_thoroughfare")]
    public string? WelshThoroughfare { get; set; }

    /// <summary>Welsh translation of <c>double_dependent_locality</c>. Requires <c>welsh_dependent_locality</c>.</summary>
    [JsonPropertyName("welsh_double_dependent_locality")]
    public string? WelshDoubleDependentLocality { get; set; }

    /// <summary>Welsh translation of <c>dependent_locality</c>.</summary>
    [JsonPropertyName("welsh_dependent_locality")]
    public string? WelshDependentLocality { get; set; }

    /// <summary>Welsh translation of <c>post_town</c>.</summary>
    [JsonPropertyName("welsh_post_town")]
    public string? WelshPostTown { get; set; }

    /// <summary>Date the PAF record was processed into the database.</summary>
    [JsonPropertyName("dpa_process_date")]
    public string? DpaProcessDate { get; set; }

    /// <summary>Date the address record was matched to the Delivery Point Address.</summary>
    [JsonPropertyName("dpa_start_date")]
    public string? DpaStartDate { get; set; }

    /// <summary>Date the PAF record no longer existed in the database.</summary>
    [JsonPropertyName("dpa_end_date")]
    public string? DpaEndDate { get; set; }

    /// <summary>Date any attribute on the DPA record was last changed.</summary>
    [JsonPropertyName("dpa_last_update_date")]
    public string? DpaLastUpdateDate { get; set; }

    /// <summary>Date the PAF record was first loaded by GeoPlace.</summary>
    [JsonPropertyName("dpa_entry_date")]
    public string? DpaEntryDate { get; set; }

    /// <summary>Current AddressBase classification code, passed through verbatim at whatever level the custodian recorded. Usually tertiary (e.g. <c>RD03</c> semi-detached, <c>RD04</c> terraced, <c>RD06</c> self-contained flat, <c>CR01</c> retail), but can be quaternary (<c>LP03PA</c>), secondary (<c>RD</c>) or primary (<c>C</c>). Match on prefix rather than equality. Top-level categories: <c>R</c> Residential, <c>C</c> Commercial, <c>L</c> Land, <c>M</c> Military, <c>O</c> Other, <c>P</c> Parent shell, <c>U</c> Unclassified, <c>X</c> Dual use, <c>Z</c> Object of interest. NULL when no current classification row exists for the UPRN.</summary>
    [JsonPropertyName("classification_code")]
    public string? ClassificationCode { get; set; }

    /// <summary>Name of the classification scheme applied to this record.</summary>
    [JsonPropertyName("class_scheme")]
    public string? ClassScheme { get; set; }

    /// <summary>Version number of the classification scheme in use (e.g. <c>1.0</c>).</summary>
    [JsonPropertyName("scheme_version")]
    public double? SchemeVersion { get; set; }

    /// <summary>Date the classification record was first loaded into the database.</summary>
    [JsonPropertyName("classification_start_date")]
    public string? ClassificationStartDate { get; set; }

    /// <summary>Date the classification record ceased to exist.</summary>
    [JsonPropertyName("classification_end_date")]
    public string? ClassificationEndDate { get; set; }

    /// <summary>Date of the most recent attribute change on the classification record.</summary>
    [JsonPropertyName("classification_last_update_date")]
    public string? ClassificationLastUpdateDate { get; set; }

    /// <summary>Date the associated address record was inserted into the Local Authority database.</summary>
    [JsonPropertyName("classification_entry_date")]
    public string? ClassificationEntryDate { get; set; }

    /// <summary>Date the organisation record was initially loaded into the database.</summary>
    [JsonPropertyName("organisation_start_date")]
    public string? OrganisationStartDate { get; set; }

    /// <summary>Date the organisation record ceased to exist.</summary>
    [JsonPropertyName("organisation_end_date")]
    public string? OrganisationEndDate { get; set; }

    /// <summary>Date of the most recent attribute change on the organisation record.</summary>
    [JsonPropertyName("organisation_last_update_date")]
    public string? OrganisationLastUpdateDate { get; set; }

    /// <summary>Date the UPRN was entered into the Local Authority database.</summary>
    [JsonPropertyName("organisation_entry_date")]
    public string? OrganisationEntryDate { get; set; }

    /// <summary>Unique identifier and primary key for the LPI record.</summary>
    [JsonPropertyName("lpi_key")]
    public string? LpiKey { get; set; }

    /// <summary>Language used for this LPI record. <c>ENG</c> English, <c>CYM</c> Welsh, <c>GAE</c> Gaelic (Scottish), <c>BIL</c> Bilingual.</summary>
    [JsonPropertyName("lpi_language")]
    public string? LpiLanguage { get; set; }

    /// <summary>Logical status of the LPI record. <c>1</c> Approved, <c>3</c> Alternative, <c>6</c> Provisional, <c>8</c> Historical.</summary>
    [JsonPropertyName("lpi_logical_status")]
    public long? LpiLogicalStatus { get; set; }

    /// <summary>Date the LPI was first loaded into the database.</summary>
    [JsonPropertyName("lpi_start_date")]
    public string? LpiStartDate { get; set; }

    /// <summary>Date the LPI record ceased to exist.</summary>
    [JsonPropertyName("lpi_end_date")]
    public string? LpiEndDate { get; set; }

    /// <summary>Date of the most recent attribute change on the LPI record.</summary>
    [JsonPropertyName("lpi_last_update_date")]
    public string? LpiLastUpdateDate { get; set; }

    /// <summary>Date the LPI record was inserted into the Local Authority database.</summary>
    [JsonPropertyName("lpi_entry_date")]
    public string? LpiEntryDate { get; set; }

    /// <summary>Number of the Secondary Addressable Object, or range start. Requires <c>pao_start_number</c> or <c>pao_text</c> to be present.</summary>
    [JsonPropertyName("sao_start_number")]
    public long? SaoStartNumber { get; set; }

    /// <summary>Suffix appended to <c>sao_start_number</c>. Requires <c>sao_start_number</c>.</summary>
    [JsonPropertyName("sao_start_suffix")]
    public string? SaoStartSuffix { get; set; }

    /// <summary>End number of the SAO range. Requires <c>sao_start_number</c>.</summary>
    [JsonPropertyName("sao_end_number")]
    public long? SaoEndNumber { get; set; }

    /// <summary>Suffix appended to <c>sao_end_number</c>. Requires <c>sao_end_number</c>.</summary>
    [JsonPropertyName("sao_end_suffix")]
    public string? SaoEndSuffix { get; set; }

    /// <summary>Building name or description for the Secondary Addressable Object (e.g. "FLAT 1", "UNIT B"). Requires <c>pao_start_number</c> or <c>pao_text</c>.</summary>
    [JsonPropertyName("sao_text")]
    public string? SaoText { get; set; }

    /// <summary>Number of the Primary Addressable Object, or range start. Mandatory if <c>pao_text</c> is absent.</summary>
    [JsonPropertyName("pao_start_number")]
    public long? PaoStartNumber { get; set; }

    /// <summary>Suffix appended to <c>pao_start_number</c>. Requires <c>pao_start_number</c>.</summary>
    [JsonPropertyName("pao_start_suffix")]
    public string? PaoStartSuffix { get; set; }

    /// <summary>End number of the PAO range. Requires <c>pao_start_number</c>.</summary>
    [JsonPropertyName("pao_end_number")]
    public long? PaoEndNumber { get; set; }

    /// <summary>Suffix appended to <c>pao_end_number</c>. Requires <c>pao_end_number</c>.</summary>
    [JsonPropertyName("pao_end_suffix")]
    public string? PaoEndSuffix { get; set; }

    /// <summary>Building name or description for the Primary Addressable Object. Mandatory if <c>pao_start_number</c> is absent.</summary>
    [JsonPropertyName("pao_text")]
    public string? PaoText { get; set; }

    /// <summary>Unique Street Reference Number linking this LPI to its Street record. Up to 8 digits.</summary>
    [JsonPropertyName("usrn")]
    public string? Usrn { get; set; }

    /// <summary>Confidence of the LPI to Street linkage. <c>1</c> Matched manually to the nearest accessible Street, <c>2</c> Matched spatially to the nearest USRN.</summary>
    [JsonPropertyName("usrn_match_indicator")]
    public string? UsrnMatchIndicator { get; set; }

    /// <summary>Third-level geographic area name such as island or property group.</summary>
    [JsonPropertyName("area_name")]
    public string? AreaName { get; set; }

    /// <summary>Vertical position of the property (e.g. "GROUND FLOOR").</summary>
    [JsonPropertyName("level")]
    public string? Level { get; set; }

    /// <summary>Whether the LPI corresponds to an entry in the official Street Name and Numbering register. <c>Y</c> Official address, <c>N</c> Unofficial address.</summary>
    [JsonPropertyName("official_flag")]
    public string? OfficialFlag { get; set; }

    /// <summary>Description of the street record type. <c>1</c> Official designated Street Name, <c>2</c> Street Description, <c>3</c> Numbered Street, <c>4</c> Unofficial Street Description, <c>9</c> Description used for LLPG Access.</summary>
    [JsonPropertyName("street_record_type")]
    public long? StreetRecordType { get; set; }

    /// <summary>Code identifying the Street Naming and Numbering Authority or Local Highway Authority (DfT-allocated).</summary>
    [JsonPropertyName("swa_org_ref_naming")]
    public long? SwaOrgRefNaming { get; set; }

    /// <summary>Current state of the street. <c>1</c> Under construction, <c>2</c> Open, <c>4</c> Permanently closed.</summary>
    [JsonPropertyName("street_state")]
    public string? StreetState { get; set; }

    /// <summary>Date when the street achieved its current state.</summary>
    [JsonPropertyName("street_state_date")]
    public string? StreetStateDate { get; set; }

    /// <summary>Surface finish of the street. <c>1</c> Metalled, <c>2</c> Unmetalled, <c>3</c> Mixed.</summary>
    [JsonPropertyName("street_surface")]
    public string? StreetSurface { get; set; }

    /// <summary>Primary classification of the street record. <c>4</c> Pedestrian way or footpath, <c>6</c> Cycletrack or cycleway, <c>8</c> All vehicles, <c>9</c> Restricted byway, <c>10</c> Bridleway.</summary>
    [JsonPropertyName("street_classification")]
    public string? StreetClassification { get; set; }

    /// <summary>Date this street record or version was inserted into the database.</summary>
    [JsonPropertyName("street_start_date")]
    public string? StreetStartDate { get; set; }

    /// <summary>Date when any attribute of the street record was last changed.</summary>
    [JsonPropertyName("street_last_update_date")]
    public string? StreetLastUpdateDate { get; set; }

    /// <summary>Date the street record was entered into the Local Authority database.</summary>
    [JsonPropertyName("street_record_entry_date")]
    public string? StreetRecordEntryDate { get; set; }

    /// <summary>X coordinate (BNG) for the street start point.</summary>
    [JsonPropertyName("street_start_x")]
    public double? StreetStartX { get; set; }

    /// <summary>Y coordinate (BNG) for the street start point.</summary>
    [JsonPropertyName("street_start_y")]
    public double? StreetStartY { get; set; }

    /// <summary>Latitude (ETRS89) for the street start point.</summary>
    [JsonPropertyName("street_start_lat")]
    public double? StreetStartLat { get; set; }

    /// <summary>Longitude (ETRS89) for the street start point.</summary>
    [JsonPropertyName("street_start_long")]
    public double? StreetStartLong { get; set; }

    /// <summary>X coordinate (BNG) for the street end point.</summary>
    [JsonPropertyName("street_end_x")]
    public double? StreetEndX { get; set; }

    /// <summary>Y coordinate (BNG) for the street end point.</summary>
    [JsonPropertyName("street_end_y")]
    public double? StreetEndY { get; set; }

    /// <summary>Latitude (ETRS89) for the street end point.</summary>
    [JsonPropertyName("street_end_lat")]
    public double? StreetEndLat { get; set; }

    /// <summary>Longitude (ETRS89) for the street end point.</summary>
    [JsonPropertyName("street_end_long")]
    public double? StreetEndLong { get; set; }

    /// <summary>Accuracy of street-coordinate data capture, in metres.</summary>
    [JsonPropertyName("street_tolerance")]
    public long? StreetTolerance { get; set; }

    /// <summary>Street name, description or street number.</summary>
    [JsonPropertyName("street_description")]
    public string? StreetDescription { get; set; }

    /// <summary>Geographical area within a town.</summary>
    [JsonPropertyName("street_locality")]
    public string? StreetLocality { get; set; }

    /// <summary>Name of the town. Required for Street Record Types <c>1</c> and <c>2</c>; optional for types <c>3</c>, <c>4</c> and <c>9</c>.</summary>
    [JsonPropertyName("street_town")]
    public string? StreetTown { get; set; }

    /// <summary>Local Highway Authority name (administrative area / county / unitary authority). Field name spelling preserved verbatim from OS (<c>ADMINSTRATIVE_AREA</c>).</summary>
    [JsonPropertyName("adminstrative_area")]
    public string? AdminstrativeArea { get; set; }

    /// <summary>Language of the street descriptor. <c>ENG</c> English, <c>CYM</c> Welsh, <c>GAE</c> Gaelic (Scottish), <c>BIL</c> Bilingual.</summary>
    [JsonPropertyName("sd_language")]
    public string? SdLanguage { get; set; }

    /// <summary>Date the street descriptor record was first created in the database.</summary>
    [JsonPropertyName("sd_start_date")]
    public string? SdStartDate { get; set; }

    /// <summary>Date the street descriptor record ceased to exist.</summary>
    [JsonPropertyName("sd_end_date")]
    public string? SdEndDate { get; set; }

    /// <summary>Date of the most recent attribute change on the street descriptor record.</summary>
    [JsonPropertyName("sd_last_update_date")]
    public string? SdLastUpdateDate { get; set; }

    /// <summary>Date the street descriptor record was entered into the Local Authority database.</summary>
    [JsonPropertyName("sd_entry_date")]
    public string? SdEntryDate { get; set; }

    /// <summary>OS MasterMap Topography Layer TOID (cross-reference source <c>7666MT</c>) linked to the UPRN.</summary>
    [JsonPropertyName("toid")]
    public string? Toid { get; set; }

    /// <summary>OS MasterMap Address Layer 2 TOID (cross-reference source <c>7666MA</c>) linked to the UPRN.</summary>
    [JsonPropertyName("toid_address")]
    public string? ToidAddress { get; set; }

    /// <summary>OS MasterMap Highways TOID (cross-reference source <c>7666MI</c>) linked to the UPRN.</summary>
    [JsonPropertyName("toid_highways")]
    public string? ToidHighways { get; set; }

    /// <summary>Centrally created Valuation Office Agency council tax reference (cross-reference source <c>7666VC</c>) linked to the UPRN.</summary>
    [JsonPropertyName("council_tax_ref")]
    public string? CouncilTaxRef { get; set; }

    /// <summary>Centrally created Valuation Office Agency non-domestic rates reference (cross-reference source <c>7666VN</c>) linked to the UPRN.</summary>
    [JsonPropertyName("ndr_ref")]
    public string? NdrRef { get; set; }

    /// <summary>Office for National Statistics ward code (cross-reference source <c>7666OW</c>) linked to the UPRN.</summary>
    [JsonPropertyName("ons_ward_code")]
    public string? OnsWardCode { get; set; }

    /// <summary>Office for National Statistics parish code (cross-reference source <c>7666OP</c>) linked to the UPRN.</summary>
    [JsonPropertyName("ons_parish_code")]
    public string? OnsParishCode { get; set; }

    /// <summary>Stable identifier for the record, <c>abp_</c> prefixed to the UPRN. Accepted by the resolve endpoints.</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Dataset this record belongs to. Known values: <c>abp</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>ISO 3166-1 alpha-3 code for the country covered by the dataset. Always <c>GBR</c> - use <c>country</c> for the England / Wales / Scotland split. Known values: <c>GBR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>Single-line address used for autocomplete suggestions: the address line components, then the post town, then the outward half of the postcode, comma separated. Repeated components are collapsed.</summary>
    [JsonPropertyName("suggestion_line")]
    public string SuggestionLine { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
