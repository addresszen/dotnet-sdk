// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Address</summary>
/// <remarks>
/// A single address.
///
/// Every address is returned in this shape, whatever dataset it came from. US and non-US addresses share the same fields, so an integration reads one format only.
///
/// - <c>dataset</c> identifies where the address came from. Fields a dataset does not carry are returned as an empty string (<c>""</c>)
/// - <c>native</c> carries the raw dataset record, exactly as the dataset supplies it. Retrieve Address returns it for every dataset except <c>usps</c>, whose address already is the USPS record
/// </remarks>
public sealed class Address : IUsaVerifyMatchMatch
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Indicates the provenance of an address. Known values: <c>paf</c>, <c>pafw</c>, <c>pafa</c>, <c>mr</c>, <c>nyb</c>, <c>usps</c>, <c>ecaf</c>, <c>ecad</c>, <c>ab</c>, <c>abp</c>, <c>herewe</c>, <c>heret</c>, <c>heresa</c>, <c>hereo</c>, <c>herena</c>, <c>heremeas</c>, <c>heremea</c>, <c>herem</c>, <c>herei</c>, <c>herehk</c>, <c>hereee</c>, <c>hereap</c>, <c>gnaf</c>, <c>kadaster</c>, <c>kartverket</c>, <c>sdfi</c>, <c>cannar</c>, <c>fodbosa</c>, <c>mois</c>, <c>upujp</c>, <c>bev</c>, <c>ban</c>, <c>swt</c>, <c>serp</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>3-letter country code (ISO 3166-1) Known values: <c>GBR</c>, <c>IMN</c>, <c>JEY</c>, <c>GGY</c>, <c>USA</c>, <c>PRI</c>, <c>GUM</c>, <c>IRL</c>, <c>VAT</c>, <c>FRA</c>, <c>GRL</c>, <c>NLD</c>, <c>LUX</c>, <c>AUT</c>, <c>GIB</c>, <c>LIE</c>, <c>FIN</c>, <c>ISL</c>, <c>CHE</c>, <c>PRT</c>, <c>BEL</c>, <c>MCO</c>, <c>ITA</c>, <c>FRO</c>, <c>NOR</c>, <c>DNK</c>, <c>SMR</c>, <c>MLT</c>, <c>AND</c>, <c>SWE</c>, <c>DEU</c>, <c>ESP</c>, <c>SJM</c>, <c>BRN</c>, <c>IDN</c>, <c>KHM</c>, <c>MMR</c>, <c>MYS</c>, <c>PHL</c>, <c>SGP</c>, <c>THA</c>, <c>TLS</c>, <c>VNM</c>, <c>ALB</c>, <c>ARM</c>, <c>AZE</c>, <c>BGR</c>, <c>BIH</c>, <c>BLR</c>, <c>CYP</c>, <c>CZE</c>, <c>EST</c>, <c>GEO</c>, <c>GRC</c>, <c>HRV</c>, <c>HUN</c>, <c>KAZ</c>, <c>KGZ</c>, <c>LTU</c>, <c>LVA</c>, <c>MDA</c>, <c>MKD</c>, <c>MNE</c>, <c>POL</c>, <c>ROU</c>, <c>RUS</c>, <c>SRB</c>, <c>SVK</c>, <c>SVN</c>, <c>TUR</c>, <c>UKR</c>, <c>UZB</c>, <c>XKX</c>, <c>HKG</c>, <c>BGD</c>, <c>IND</c>, <c>LKA</c>, <c>MAC</c>, <c>AGO</c>, <c>ARE</c>, <c>BFA</c>, <c>BHR</c>, <c>BWA</c>, <c>CMR</c>, <c>EGY</c>, <c>GHA</c>, <c>ISR</c>, <c>JOR</c>, <c>KEN</c>, <c>KWT</c>, <c>LBN</c>, <c>LSO</c>, <c>MAR</c>, <c>MOZ</c>, <c>MUS</c>, <c>MYT</c>, <c>NAM</c>, <c>NGA</c>, <c>OMN</c>, <c>QAT</c>, <c>REU</c>, <c>SAU</c>, <c>SEN</c>, <c>SWZ</c>, <c>TUN</c>, <c>ZAF</c>, <c>ZMB</c>, <c>ZWE</c>, <c>BHS</c>, <c>BLZ</c>, <c>BMU</c>, <c>CAN</c>, <c>CRI</c>, <c>CYM</c>, <c>DOM</c>, <c>GTM</c>, <c>HND</c>, <c>HTI</c>, <c>JAM</c>, <c>MEX</c>, <c>NIC</c>, <c>PAN</c>, <c>SLV</c>, <c>VGB</c>, <c>AUS</c>, <c>CCK</c>, <c>CXR</c>, <c>FJI</c>, <c>NCL</c>, <c>NFK</c>, <c>NZL</c>, <c>PYF</c>, <c>TON</c>, <c>VUT</c>, <c>ABW</c>, <c>ARG</c>, <c>BLM</c>, <c>BOL</c>, <c>BRA</c>, <c>BRB</c>, <c>CHL</c>, <c>COL</c>, <c>CUW</c>, <c>DMA</c>, <c>ECU</c>, <c>GLP</c>, <c>GUF</c>, <c>GUY</c>, <c>MAF</c>, <c>MTQ</c>, <c>PER</c>, <c>PRY</c>, <c>SUR</c>, <c>TTO</c>, <c>URY</c>, <c>VEN</c>, <c>TWN</c>, <c>CHN</c>, <c>JPN</c>, <c>KOR</c>, <c>LAO</c>, <c>MNG</c>, <c>PNG</c>, <c>PRK</c>, <c>SLB</c>, <c>TJK</c>, <c>TKM</c>, <c>BTN</c>, <c>IOT</c>, <c>MDV</c>, <c>NPL</c>, <c>PAK</c>, <c>AFG</c>, <c>BDI</c>, <c>BEN</c>, <c>CAF</c>, <c>CIV</c>, <c>COD</c>, <c>COG</c>, <c>COM</c>, <c>CPV</c>, <c>DJI</c>, <c>DZA</c>, <c>ERI</c>, <c>ESH</c>, <c>ETH</c>, <c>GAB</c>, <c>GIN</c>, <c>GMB</c>, <c>GNB</c>, <c>GNQ</c>, <c>IRN</c>, <c>IRQ</c>, <c>LBR</c>, <c>LBY</c>, <c>MDG</c>, <c>MLI</c>, <c>MRT</c>, <c>MWI</c>, <c>NER</c>, <c>RWA</c>, <c>SHN</c>, <c>SLE</c>, <c>SOM</c>, <c>SSD</c>, <c>STP</c>, <c>SYC</c>, <c>TCD</c>, <c>TGO</c>, <c>TZA</c>, <c>UGA</c>, <c>SDN</c>, <c>SYR</c>, <c>YEM</c>, <c>CUB</c>, <c>SPM</c>, <c>TCA</c>, <c>COK</c>, <c>KIR</c>, <c>NIU</c>, <c>NRU</c>, <c>PCN</c>, <c>TKL</c>, <c>TUV</c>, <c>WLF</c>, <c>WSM</c>, <c>AIA</c>, <c>ATG</c>, <c>BES</c>, <c>FLK</c>, <c>GRD</c>, <c>KNA</c>, <c>LCA</c>, <c>MSR</c>, <c>SGS</c>, <c>SXM</c>, <c>VCT</c>, <c>ASM</c>, <c>FSM</c>, <c>MHL</c>, <c>MNP</c>, <c>PLW</c>, <c>VIR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2-letter country code (ISO 3166-1) Known values: <c>GB</c>, <c>IM</c>, <c>JE</c>, <c>GG</c>, <c>US</c>, <c>PR</c>, <c>GU</c>, <c>IE</c>, <c>VA</c>, <c>FR</c>, <c>GL</c>, <c>NL</c>, <c>LU</c>, <c>AT</c>, <c>GI</c>, <c>LI</c>, <c>FI</c>, <c>IS</c>, <c>CH</c>, <c>PT</c>, <c>BE</c>, <c>MC</c>, <c>IT</c>, <c>FO</c>, <c>NO</c>, <c>DK</c>, <c>SM</c>, <c>MT</c>, <c>AD</c>, <c>SE</c>, <c>DE</c>, <c>ES</c>, <c>SJ</c>, <c>BS</c>, <c>BZ</c>, <c>BM</c>, <c>CA</c>, <c>CR</c>, <c>KY</c>, <c>DO</c>, <c>GT</c>, <c>HN</c>, <c>HT</c>, <c>JM</c>, <c>MX</c>, <c>NI</c>, <c>PA</c>, <c>SV</c>, <c>VG</c>, <c>AU</c>, <c>CC</c>, <c>CX</c>, <c>FJ</c>, <c>NC</c>, <c>NF</c>, <c>NZ</c>, <c>PF</c>, <c>TO</c>, <c>VU</c>, <c>AW</c>, <c>AR</c>, <c>BL</c>, <c>BO</c>, <c>BR</c>, <c>BB</c>, <c>CL</c>, <c>CO</c>, <c>CW</c>, <c>DM</c>, <c>EC</c>, <c>GP</c>, <c>GD</c>, <c>GF</c>, <c>GY</c>, <c>MF</c>, <c>MQ</c>, <c>PE</c>, <c>PY</c>, <c>SR</c>, <c>TT</c>, <c>UY</c>, <c>VE</c>, <c>TW</c>, <c>BN</c>, <c>ID</c>, <c>KH</c>, <c>MM</c>, <c>MY</c>, <c>PH</c>, <c>SG</c>, <c>TH</c>, <c>TL</c>, <c>VN</c>, <c>AL</c>, <c>AM</c>, <c>AZ</c>, <c>BG</c>, <c>BA</c>, <c>BY</c>, <c>CY</c>, <c>CZ</c>, <c>EE</c>, <c>GE</c>, <c>GR</c>, <c>HR</c>, <c>HU</c>, <c>KZ</c>, <c>KG</c>, <c>XK</c>, <c>LT</c>, <c>LV</c>, <c>MD</c>, <c>MK</c>, <c>ME</c>, <c>PL</c>, <c>RO</c>, <c>RU</c>, <c>RS</c>, <c>SK</c>, <c>SI</c>, <c>TR</c>, <c>UA</c>, <c>UZ</c>, <c>HK</c>, <c>BD</c>, <c>IN</c>, <c>LK</c>, <c>MO</c>, <c>AO</c>, <c>AE</c>, <c>BF</c>, <c>BH</c>, <c>BW</c>, <c>CM</c>, <c>EG</c>, <c>GH</c>, <c>IL</c>, <c>JO</c>, <c>KE</c>, <c>KW</c>, <c>LB</c>, <c>LS</c>, <c>MA</c>, <c>MZ</c>, <c>MU</c>, <c>YT</c>, <c>NA</c>, <c>NG</c>, <c>OM</c>, <c>QA</c>, <c>RE</c>, <c>SA</c>, <c>SN</c>, <c>SZ</c>, <c>TN</c>, <c>ZA</c>, <c>ZM</c>, <c>ZW</c>, <c>CN</c>, <c>JP</c>, <c>KR</c>, <c>LA</c>, <c>MN</c>, <c>PG</c>, <c>KP</c>, <c>SB</c>, <c>TJ</c>, <c>TM</c>, <c>BT</c>, <c>IO</c>, <c>MV</c>, <c>NP</c>, <c>PK</c>, <c>AF</c>, <c>BI</c>, <c>BJ</c>, <c>CF</c>, <c>CI</c>, <c>CD</c>, <c>CG</c>, <c>KM</c>, <c>CV</c>, <c>DJ</c>, <c>DZ</c>, <c>ER</c>, <c>EH</c>, <c>ET</c>, <c>GA</c>, <c>GN</c>, <c>GM</c>, <c>GW</c>, <c>GQ</c>, <c>IR</c>, <c>IQ</c>, <c>LR</c>, <c>LY</c>, <c>MG</c>, <c>ML</c>, <c>MR</c>, <c>MW</c>, <c>NE</c>, <c>RW</c>, <c>SH</c>, <c>SL</c>, <c>SO</c>, <c>SS</c>, <c>ST</c>, <c>SC</c>, <c>TD</c>, <c>TG</c>, <c>TZ</c>, <c>UG</c>, <c>SD</c>, <c>SY</c>, <c>YE</c>, <c>CU</c>, <c>PM</c>, <c>TC</c>, <c>CK</c>, <c>KI</c>, <c>NU</c>, <c>NR</c>, <c>PN</c>, <c>TK</c>, <c>TV</c>, <c>WF</c>, <c>WS</c>, <c>AI</c>, <c>AG</c>, <c>BQ</c>, <c>FK</c>, <c>KN</c>, <c>LC</c>, <c>MS</c>, <c>GS</c>, <c>SX</c>, <c>VC</c>, <c>AS</c>, <c>FM</c>, <c>MH</c>, <c>MP</c>, <c>PW</c>, <c>VI</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>United Kingdom</c>, <c>England</c>, <c>Scotland</c>, <c>Wales</c>, <c>Northern Ireland</c>, <c>Isle of Man</c>, <c>Jersey</c>, <c>Guernsey</c>, <c>Channel Islands</c>, <c>Guam</c>, <c>United States</c>, <c>Puerto Rico</c>, <c>Ireland</c>, <c>Vatican City</c>, <c>France</c>, <c>Greenland</c>, <c>Netherlands</c>, <c>Luxembourg</c>, <c>Austria</c>, <c>Gibraltar</c>, <c>Liechtenstein</c>, <c>Finland</c>, <c>Iceland</c>, <c>Switzerland</c>, <c>Portugal</c>, <c>Belgium</c>, <c>Monaco</c>, <c>Italy</c>, <c>Faroe Islands</c>, <c>Norway</c>, <c>Denmark</c>, <c>San Marino</c>, <c>Malta</c>, <c>Andorra</c>, <c>Sweden</c>, <c>Germany</c>, <c>Spain</c>, <c>Svalbard and Jan Mayen</c>, <c>Bahamas</c>, <c>Belize</c>, <c>Bermuda</c>, <c>Canada</c>, <c>Costa Rica</c>, <c>Cayman Islands</c>, <c>Dominican Republic</c>, <c>Guatemala</c>, <c>Honduras</c>, <c>Haiti</c>, <c>Jamaica</c>, <c>Mexico</c>, <c>Nicaragua</c>, <c>Panama</c>, <c>El Salvador</c>, <c>British Virgin Islands</c>, <c>Australia</c>, <c>Cocos (Keeling) Islands</c>, <c>Christmas Island</c>, <c>Fiji</c>, <c>New Caledonia</c>, <c>Norfolk Island</c>, <c>New Zealand</c>, <c>French Polynesia</c>, <c>Tonga</c>, <c>Vanuatu</c>, <c>Aruba</c>, <c>Argentina</c>, <c>Saint Barthélemy</c>, <c>Bolivia</c>, <c>Brazil</c>, <c>Barbados</c>, <c>Chile</c>, <c>Colombia</c>, <c>Curaçao</c>, <c>Dominica</c>, <c>Ecuador</c>, <c>Guadeloupe</c>, <c>Grenada</c>, <c>French Guiana</c>, <c>Guyana</c>, <c>Saint Martin (French part)</c>, <c>Martinique</c>, <c>Peru</c>, <c>Paraguay</c>, <c>Suriname</c>, <c>Trinidad and Tobago</c>, <c>Uruguay</c>, <c>Venezuela</c>, <c>Taiwan</c>, <c>Brunei Darussalam</c>, <c>Indonesia</c>, <c>Cambodia</c>, <c>Myanmar</c>, <c>Malaysia</c>, <c>Philippines</c>, <c>Singapore</c>, <c>Thailand</c>, <c>Timor-Leste</c>, <c>Vietnam</c>, <c>Albania</c>, <c>Armenia</c>, <c>Azerbaijan</c>, <c>Bulgaria</c>, <c>Bosnia and Herzegovina</c>, <c>Belarus</c>, <c>Cyprus</c>, <c>Czech Republic</c>, <c>Estonia</c>, <c>Georgia</c>, <c>Greece</c>, <c>Croatia</c>, <c>Hungary</c>, <c>Kazakhstan</c>, <c>Kyrgyzstan</c>, <c>Kosovo</c>, <c>Lithuania</c>, <c>Latvia</c>, <c>Moldova</c>, <c>North Macedonia</c>, <c>Montenegro</c>, <c>Poland</c>, <c>Romania</c>, <c>Russia</c>, <c>Serbia</c>, <c>Slovakia</c>, <c>Slovenia</c>, <c>Turkey</c>, <c>Ukraine</c>, <c>Uzbekistan</c>, <c>Hong Kong</c>, <c>Bangladesh</c>, <c>India</c>, <c>Sri Lanka</c>, <c>Macau</c>, <c>Angola</c>, <c>United Arab Emirates</c>, <c>Burkina Faso</c>, <c>Bahrain</c>, <c>Botswana</c>, <c>Cameroon</c>, <c>Egypt</c>, <c>Ghana</c>, <c>Israel</c>, <c>Jordan</c>, <c>Kenya</c>, <c>Kuwait</c>, <c>Lebanon</c>, <c>Lesotho</c>, <c>Morocco</c>, <c>Mozambique</c>, <c>Mauritius</c>, <c>Mayotte</c>, <c>Namibia</c>, <c>Nigeria</c>, <c>Oman</c>, <c>Qatar</c>, <c>Réunion</c>, <c>Saudi Arabia</c>, <c>Senegal</c>, <c>Eswatini</c>, <c>Tunisia</c>, <c>South Africa</c>, <c>Zambia</c>, <c>Zimbabwe</c>, <c>China</c>, <c>Japan</c>, <c>South Korea</c>, <c>Laos</c>, <c>Mongolia</c>, <c>Papua New Guinea</c>, <c>North Korea</c>, <c>Solomon Islands</c>, <c>Tajikistan</c>, <c>Turkmenistan</c>, <c>Bhutan</c>, <c>British Indian Ocean Territory</c>, <c>Maldives</c>, <c>Nepal</c>, <c>Pakistan</c>, <c>Afghanistan</c>, <c>Burundi</c>, <c>Benin</c>, <c>Central African Republic</c>, <c>Côte d'Ivoire</c>, <c>Democratic Republic of the Congo</c>, <c>Republic of the Congo</c>, <c>Comoros</c>, <c>Cape Verde</c>, <c>Djibouti</c>, <c>Algeria</c>, <c>Eritrea</c>, <c>Western Sahara</c>, <c>Ethiopia</c>, <c>Gabon</c>, <c>Guinea</c>, <c>Gambia</c>, <c>Guinea-Bissau</c>, <c>Equatorial Guinea</c>, <c>Iran</c>, <c>Iraq</c>, <c>Liberia</c>, <c>Libya</c>, <c>Madagascar</c>, <c>Mali</c>, <c>Mauritania</c>, <c>Malawi</c>, <c>Niger</c>, <c>Rwanda</c>, <c>Saint Helena</c>, <c>Sierra Leone</c>, <c>Somalia</c>, <c>South Sudan</c>, <c>São Tomé and Príncipe</c>, <c>Seychelles</c>, <c>Chad</c>, <c>Togo</c>, <c>Tanzania</c>, <c>Uganda</c>, <c>Sudan</c>, <c>Syria</c>, <c>Yemen</c>, <c>Cuba</c>, <c>Saint Pierre and Miquelon</c>, <c>Turks and Caicos Islands</c>, <c>Cook Islands</c>, <c>Kiribati</c>, <c>Niue</c>, <c>Nauru</c>, <c>Pitcairn Islands</c>, <c>Tokelau</c>, <c>Tuvalu</c>, <c>Wallis and Futuna</c>, <c>Samoa</c>, <c>Anguilla</c>, <c>Antigua and Barbuda</c>, <c>Bonaire, Sint Eustatius and Saba</c>, <c>Falkland Islands (Malvinas)</c>, <c>Saint Kitts and Nevis</c>, <c>Saint Lucia</c>, <c>Montserrat</c>, <c>South Georgia and the South Sandwich Islands</c>, <c>Sint Maarten (Dutch part)</c>, <c>Saint Vincent and the Grenadines</c>, <c>American Samoa</c>, <c>Federated States of Micronesia</c>, <c>Marshall Islands</c>, <c>Northern Mariana Islands</c>, <c>Palau</c>, <c>United States Virgin Islands</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>Language represented by 2-letter ISO Code (639-1) Known values: <c>en</c>, <c>ar</c>, <c>as</c>, <c>az</c>, <c>be</c>, <c>bg</c>, <c>bn</c>, <c>bs</c>, <c>ca</c>, <c>cs</c>, <c>cy</c>, <c>da</c>, <c>de</c>, <c>el</c>, <c>es</c>, <c>et</c>, <c>eu</c>, <c>fi</c>, <c>fo</c>, <c>fr</c>, <c>ga</c>, <c>gl</c>, <c>gn</c>, <c>he</c>, <c>hi</c>, <c>hr</c>, <c>hu</c>, <c>hy</c>, <c>id</c>, <c>is</c>, <c>it</c>, <c>ja</c>, <c>ka</c>, <c>kk</c>, <c>km</c>, <c>kn</c>, <c>ko</c>, <c>lt</c>, <c>lv</c>, <c>mk</c>, <c>mn</c>, <c>ms</c>, <c>mt</c>, <c>my</c>, <c>nl</c>, <c>no</c>, <c>pl</c>, <c>pt</c>, <c>rm</c>, <c>ro</c>, <c>ru</c>, <c>sk</c>, <c>sl</c>, <c>sq</c>, <c>sr</c>, <c>sv</c>, <c>ta</c>, <c>th</c>, <c>tr</c>, <c>uk</c>, <c>uz</c>, <c>vi</c>, <c>wa</c>, <c>zh</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Building, house, rural route, contract box or PO Box number. The numeric or alphanumeric component of an address preceding the street name.</summary>
    [JsonPropertyName("primary_number")]
    public string PrimaryNumber { get; set; } = null!;

    /// <summary>Number of the subunit, apartment, suite etc.</summary>
    [JsonPropertyName("secondary_number")]
    public string SecondaryNumber { get; set; } = null!;

    /// <summary>4-digit ZIP add-on code. USPS addresses only.</summary>
    [JsonPropertyName("plus_4_code")]
    public string Plus4Code { get; set; } = null!;

    /// <summary>The primary delivery line (usually the street address) of the address.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Secondary delivery line of the address. Typically populated if the first line is the firm or building name.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Final line of the address, comprising city, state or region and postal code.</summary>
    [JsonPropertyName("last_line")]
    public string LastLine { get; set; } = null!;

    /// <summary>Postal code identifying the delivery area. For US addresses this is the 5-digit ZIP Code. Outside the USA, the full postal code.</summary>
    [JsonPropertyName("zip_code")]
    public string ZipCode { get; set; } = null!;

    /// <summary>Nine-digit code that identifies a small geographic delivery area serviceable by a single carrier; appears in the last line of the address on a mail piece. Outside the USA, the full postal code, the same as <c>zip_code</c>.</summary>
    [JsonPropertyName("zip_plus_4_code")]
    public string ZipPlus4Code { get; set; } = null!;

    /// <summary>Key that uniquely identifies the source dataset record. For USPS this is the Update Key Number: a database segment code (V1, V2, W1, W2, X1, X2, Y1, Y2, Z1 or Z2) followed by eight alphanumeric characters. It is fixed for the life of the record and is not used in address matching.</summary>
    [JsonPropertyName("update_key_number")]
    public string UpdateKeyNumber { get; set; } = null!;

    /// <summary>An alphabetic value identifying the type of USPS record backing the address. Known values: <c>G</c>, <c>H</c>, <c>F</c>, <c>S</c>, <c>P</c>, <c>R</c>, <c>M</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("record_type_code")]
    public string RecordTypeCode { get; set; } = null!;

    /// <summary>A 4-character ID identifying the USPS postal route for the address. The first character indicates the route type:</summary>
    [JsonPropertyName("carrier_route_id")]
    public string CarrierRouteId { get; set; } = null!;

    /// <summary>A geographic direction that precedes the street name.</summary>
    [JsonPropertyName("street_pre_directional_abbreviation")]
    public string StreetPreDirectionalAbbreviation { get; set; } = null!;

    /// <summary>The official name of the street as assigned by the local governing authority. Contains the street name only, without directionals (EAST, WEST, etc.) or suffixes (ST, DR, BLVD, etc.). May also contain literals such as PO BOX, GENERAL DELIVERY, USS, PSC or UNIT.</summary>
    [JsonPropertyName("street_name")]
    public string StreetName { get; set; } = null!;

    /// <summary>Standard abbreviation for the trailing designator in a street address.</summary>
    [JsonPropertyName("street_suffix_abbreviation")]
    public string StreetSuffixAbbreviation { get; set; } = null!;

    /// <summary>A geographic direction that follows the street name.</summary>
    [JsonPropertyName("street_post_directional_abbreviation")]
    public string StreetPostDirectionalAbbreviation { get; set; } = null!;

    /// <summary>The name of a company, building, apartment complex, shopping center or other distinguishing secondary address information.</summary>
    [JsonPropertyName("building_or_firm_name")]
    public string BuildingOrFirmName { get; set; } = null!;

    /// <summary>A descriptive code identifying the type of secondary range held in the secondary number field, e.g. apartment, suite or trailer.</summary>
    [JsonPropertyName("address_secondary_abbreviation")]
    public string AddressSecondaryAbbreviation { get; set; } = null!;

    /// <summary>Code specifying whether the backing USPS record is a base (preferred) or alternate record. Known values: <c>A</c>, <c>B</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("base_alternate_code")]
    public string BaseAlternateCode { get; set; } = null!;

    /// <summary>The Locatable Address Conversion Service (LACS) indicator marks USPS records converted to the LACS system, which lets mailers convert a rural route address to a city-style address so emergency services can locate it. Known values: <c>""</c>, <c>L</c>. Others may appear.</summary>
    [JsonPropertyName("lacs_status_indicator")]
    public string LacsStatusIndicator { get; set; } = null!;

    /// <summary>An alphabetic value identifying the type of government agency at the delivery point and/or whether a firm is the only delivery at an address. Known values: <c>""</c>, <c>A</c>, <c>B</c>, <c>C</c>, <c>D</c>, <c>E</c>, <c>F</c>, <c>G</c>. Others may appear.</summary>
    [JsonPropertyName("government_building_indicator")]
    public string GovernmentBuildingIndicator { get; set; } = null!;

    /// <summary>Abbreviated name of the state, province or region. For US addresses this is the 2-character state, territory or armed forces designation ("AA", "AE" or "AP" for APO/FPO/DPO).</summary>
    [JsonPropertyName("state_abbreviation")]
    public string StateAbbreviation { get; set; } = null!;

    /// <summary>Full name of the state, province or region.</summary>
    [JsonPropertyName("state")]
    public string State { get; set; } = null!;

    /// <summary>Municipality City State Key. Currently blank.</summary>
    [JsonPropertyName("municipality_city_state_key")]
    public string MunicipalityCityStateKey { get; set; } = null!;

    /// <summary>An index to the USPS City State file that provides the urbanization name for this delivery range.</summary>
    [JsonPropertyName("urbanization_city_state_key")]
    public string UrbanizationCityStateKey { get; set; } = null!;

    /// <summary>An index to the USPS City State product record that provides the preferred last-line name for this address range.</summary>
    [JsonPropertyName("preferred_last_line_city_state_key")]
    public string PreferredLastLineCityStateKey { get; set; } = null!;

    /// <summary>Name of the county, parish or equivalent administrative area. Blank for APO/FPO/DPO addresses.</summary>
    [JsonPropertyName("county")]
    public string County { get; set; } = null!;

    /// <summary>City or town name used for mailing; appears in the last line of the address.</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>A standard 13-character abbreviation for a city/state name. Only used for names longer than 13 characters with a city state mailing name indicator of "Y"; blank otherwise.</summary>
    [JsonPropertyName("city_abbreviation")]
    public string CityAbbreviation { get; set; } = null!;

    /// <summary>The default preferred or alternate preferred last-line name for a ZIP Code.</summary>
    [JsonPropertyName("preferred_city")]
    public string PreferredCity { get; set; } = null!;

    /// <summary>The type of locale identified in the city/state name. The facility may be a USPS facility, such as a post office, station or branch, or a non-postal place name. Known values: <c>B</c>, <c>C</c>, <c>N</c>, <c>P</c>, <c>S</c>, <c>U</c>, <c>Y</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("city_state_name_facility_code")]
    public string CityStateNameFacilityCode { get; set; } = null!;

    /// <summary>Describes the type of ZIP area a 5-digit ZIP Code serves, e.g. a single educational institution, post office boxes only or a single address with unusually high mail volume. Known values: <c>""</c>, <c>M</c>, <c>P</c>, <c>U</c>. Others may appear.</summary>
    [JsonPropertyName("zip_classification_code")]
    public string ZipClassificationCode { get; set; } = null!;

    /// <summary>Specifies whether the city state name can be used as the last line of an address on a mail piece.</summary>
    [JsonPropertyName("city_state_mailing_name_indicator")]
    public string CityStateMailingNameIndicator { get; set; } = null!;

    /// <summary>Identifies where automation Carrier Route rates are available and where the commingling of automation and non-automation mail, including Enhanced Carrier Routes and 5-digit presort, on the same pallet or in the same container is allowed.</summary>
    [JsonPropertyName("carrier_route_rate_sortation")]
    public string CarrierRouteRateSortation { get; set; } = null!;

    /// <summary>A code assigned to USPS facilities (primarily Post Offices) to collect cost and statistical data and compile revenue and expense data. Returned as an integer, so leading zeros are dropped: pad to 6 digits to recover the code. An empty string if not available.</summary>
    [JsonPropertyName("finance_number")]
    public Scalar FinanceNumber { get; set; }

    /// <summary>A standard value identifying a geographic area within the United States served by a member of the U.S. House of Representatives, returned as an integer, e.g. <c>12</c>. An empty string for APO/FPO/DPO addresses and for states with a single at-large member.</summary>
    [JsonPropertyName("congressional_district_number")]
    public Scalar CongressionalDistrictNumber { get; set; }

    /// <summary>The 3-digit Federal Information Processing Standard (FIPS) code of the county or parish within its state. In Alaska it identifies a region within the state. Returned as an integer, so leading zeros are dropped: <c>61</c> is FIPS code <c>061</c>. Pad to 3 digits to recover the code. An empty string for APO/FPO/DPO addresses whose record type is "S", "H" or "F".</summary>
    [JsonPropertyName("county_number")]
    public Scalar CountyNumber { get; set; }

    /// <summary>The raw dataset record backing an address, exactly as the dataset supplies it. One schema per dataset; <c>dataset</c> on the record says which.</summary>
    [JsonPropertyName("native")]
    [JsonConverter(typeof(Json.LenientObjectConverter<INativeRecord>))]
    public INativeRecord? Native { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
