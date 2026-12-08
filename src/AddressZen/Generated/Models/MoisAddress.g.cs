// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>South Korea MOIS Address</summary>
/// <remarks>
/// A South Korean road name address (도로명주소) as published by the Ministry of the Interior and Safety (MOIS).
///
/// Every address is indexed twice, once in Hangul and once in Revised Romanization. <c>line_1</c> and <c>line_2</c> follow the language of the matched document; the API returns the underlying MOIS fields under their original Hangul names.
///
/// Korean-named fields are empty strings when the source record does not carry a value.
/// </remarks>
public sealed class MoisAddress : INativeRecord
{
    /// <summary>Globally unique internally generated identifier for an address</summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Dataset the address originates from. Known values: <c>mois</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Full country names (ISO 3166) Known values: <c>South Korea</c>. Others may appear.</summary>
    [JsonPropertyName("country")]
    public string Country { get; set; } = null!;

    /// <summary>3 letter country code (ISO 3166-1) Known values: <c>KOR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso")]
    public string CountryIso { get; set; } = null!;

    /// <summary>2 letter country code (ISO 3166-1) Known values: <c>KR</c>. Others may appear.</summary>
    [JsonPropertyName("country_iso_2")]
    public string CountryIso2 { get; set; } = null!;

    /// <summary>Language represented by 2 letter ISO Code (639-1) Known values: <c>ko</c>. Others may appear.</summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>Jibeon (land lot) number: <c>지번본번_번지</c> and <c>지번부번_호</c> joined by a hyphen.</summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = null!;

    /// <summary>First address line.</summary>
    [JsonPropertyName("line_1")]
    public string Line1 { get; set; } = null!;

    /// <summary>Second address line.</summary>
    [JsonPropertyName("line_2")]
    public string Line2 { get; set; } = null!;

    /// <summary>Preferred city name.</summary>
    [JsonPropertyName("city")]
    public string City { get; set; } = null!;

    /// <summary>Preferred province name.</summary>
    [JsonPropertyName("province")]
    public string Province { get; set; } = null!;

    /// <summary>Legal town name.</summary>
    [JsonPropertyName("법정읍면동명")]
    public string 법정읍면동명 { get; set; } = null!;

    /// <summary>Legal district code.</summary>
    [JsonPropertyName("법정동코드")]
    public string 법정동코드 { get; set; } = null!;

    /// <summary>Legal name.</summary>
    [JsonPropertyName("법정리명")]
    public string 법정리명 { get; set; } = null!;

    /// <summary>Note 1.</summary>
    [JsonPropertyName("비고1")]
    public string 비고1 { get; set; } = null!;

    /// <summary>Note 2.</summary>
    [JsonPropertyName("비고2")]
    public string 비고2 { get; set; } = null!;

    /// <summary>Changed street name address.</summary>
    [JsonPropertyName("변동전도로명주소")]
    public string 변동전도로명주소 { get; set; } = null!;

    /// <summary>Change history information.</summary>
    [JsonPropertyName("변경이력정보")]
    public string 변경이력정보 { get; set; } = null!;

    /// <summary>Change history reason.</summary>
    [JsonPropertyName("변경이력사유")]
    public string 변경이력사유 { get; set; } = null!;

    /// <summary>Previous road name address.</summary>
    [JsonPropertyName("변경전_도로명주소")]
    public string 변경전도로명주소 { get; set; } = null!;

    /// <summary>Change reason.</summary>
    [JsonPropertyName("변경사유")]
    public string 변경사유 { get; set; } = null!;

    /// <summary>Change reason code.</summary>
    [JsonPropertyName("변경사유코드")]
    public string 변경사유코드 { get; set; } = null!;

    /// <summary>Floor serial number.</summary>
    [JsonPropertyName("층일련번호")]
    public string 층일련번호 { get; set; } = null!;

    /// <summary>Floor name.</summary>
    [JsonPropertyName("층명칭")]
    public string 층명칭 { get; set; } = null!;

    /// <summary>Is representative address.</summary>
    [JsonPropertyName("대표지번여부")]
    public string 대표지번여부 { get; set; } = null!;

    /// <summary>Is representative.</summary>
    [JsonPropertyName("대표여부")]
    public string 대표여부 { get; set; } = null!;

    /// <summary>Bulk delivery location name.</summary>
    [JsonPropertyName("다량배달처명")]
    public string 다량배달처명 { get; set; } = null!;

    /// <summary>Building serial number.</summary>
    [JsonPropertyName("동일련번호")]
    public string 동일련번호 { get; set; } = null!;

    /// <summary>Building name.</summary>
    [JsonPropertyName("동명칭")]
    public string 동명칭 { get; set; } = null!;

    /// <summary>Road name.</summary>
    [JsonPropertyName("도로명")]
    public string 도로명 { get; set; } = null!;

    /// <summary>Romanised road name.</summary>
    [JsonPropertyName("도로명_로마자")]
    public string 도로명로마자 { get; set; } = null!;

    /// <summary>Road name number.</summary>
    [JsonPropertyName("도로명번호")]
    public string 도로명번호 { get; set; } = null!;

    /// <summary>Road name code.</summary>
    [JsonPropertyName("도로명코드")]
    public string 도로명코드 { get; set; } = null!;

    /// <summary>Road name code creation date.</summary>
    [JsonPropertyName("도로명코드_고시일자")]
    public string 도로명코드고시일자 { get; set; } = null!;

    /// <summary>Road name code deletion date.</summary>
    [JsonPropertyName("도로명코드_말소일자")]
    public string 도로명코드말소일자 { get; set; } = null!;

    /// <summary>Town classification.</summary>
    [JsonPropertyName("읍면동구분")]
    public string 읍면동구분 { get; set; } = null!;

    /// <summary>Town serial number.</summary>
    [JsonPropertyName("읍면동일련번호")]
    public string 읍면동일련번호 { get; set; } = null!;

    /// <summary>Town code.</summary>
    [JsonPropertyName("읍면동코드")]
    public string 읍면동코드 { get; set; } = null!;

    /// <summary>Town name.</summary>
    [JsonPropertyName("읍면동명")]
    public string 읍면동명 { get; set; } = null!;

    /// <summary>Romanised town name.</summary>
    [JsonPropertyName("읍면동명_로마자")]
    public string 읍면동명로마자 { get; set; } = null!;

    /// <summary>Building name in building register.</summary>
    [JsonPropertyName("건축물대장_건물명")]
    public string 건축물대장건물명 { get; set; } = null!;

    /// <summary>Building number.</summary>
    [JsonPropertyName("건물본번")]
    public string 건물본번 { get; set; } = null!;

    /// <summary>Building sub-number.</summary>
    [JsonPropertyName("건물부번")]
    public string 건물부번 { get; set; } = null!;

    /// <summary>Building management number.</summary>
    [JsonPropertyName("건물관리번호")]
    public string 건물관리번호 { get; set; } = null!;

    /// <summary>Basic area number.</summary>
    [JsonPropertyName("기초구역번호")]
    public string 기초구역번호 { get; set; } = null!;

    /// <summary>Is apartment.</summary>
    [JsonPropertyName("공동주택여부")]
    public string 공동주택여부 { get; set; } = null!;

    /// <summary>Creation date.</summary>
    [JsonPropertyName("고시일자")]
    public string 고시일자 { get; set; } = null!;

    /// <summary>Management number.</summary>
    [JsonPropertyName("관리번호")]
    public string 관리번호 { get; set; } = null!;

    /// <summary>Administrative district code.</summary>
    [JsonPropertyName("행정동코드")]
    public string 행정동코드 { get; set; } = null!;

    /// <summary>Administrative district name.</summary>
    [JsonPropertyName("행정동명")]
    public string 행정동명 { get; set; } = null!;

    /// <summary>Unit serial number.</summary>
    [JsonPropertyName("호일련번호")]
    public string 호일련번호 { get; set; } = null!;

    /// <summary>Unit name.</summary>
    [JsonPropertyName("호명칭")]
    public string 호명칭 { get; set; } = null!;

    /// <summary>Unit suffix serial number.</summary>
    [JsonPropertyName("호접미사일련번호")]
    public string 호접미사일련번호 { get; set; } = null!;

    /// <summary>Unit suffix name.</summary>
    [JsonPropertyName("호접미사명칭")]
    public string 호접미사명칭 { get; set; } = null!;

    /// <summary>Movement reason code.</summary>
    [JsonPropertyName("이동사유코드")]
    public string 이동사유코드 { get; set; } = null!;

    /// <summary>Serial number.</summary>
    [JsonPropertyName("일련번호")]
    public string 일련번호 { get; set; } = null!;

    /// <summary>Address serial number.</summary>
    [JsonPropertyName("지번일련번호")]
    public string 지번일련번호 { get; set; } = null!;

    /// <summary>Jibeon (land lot) main number.</summary>
    [JsonPropertyName("지번본번_번지")]
    public string 지번본번번지 { get; set; } = null!;

    /// <summary>Jibeon (land lot) sub-number.</summary>
    [JsonPropertyName("지번부번_호")]
    public string 지번부번호 { get; set; } = null!;

    /// <summary>Is basement.</summary>
    [JsonPropertyName("지하구분")]
    public string 지하구분 { get; set; } = null!;

    /// <summary>Level (ground level, underground, aerial).</summary>
    [JsonPropertyName("지하여부")]
    public string 지하여부 { get; set; } = null!;

    /// <summary>Is mountain.</summary>
    [JsonPropertyName("산여부")]
    public string 산여부 { get; set; } = null!;

    /// <summary>Upper road name.</summary>
    [JsonPropertyName("상위도로명")]
    public string 상위도로명 { get; set; } = null!;

    /// <summary>Upper road name number.</summary>
    [JsonPropertyName("상위도로명번호")]
    public string 상위도로명번호 { get; set; } = null!;

    /// <summary>Detailed building name.</summary>
    [JsonPropertyName("상세건물명")]
    public string 상세건물명 { get; set; } = null!;

    /// <summary>Whether detailed address assigned.</summary>
    [JsonPropertyName("상세주소_부여여부")]
    public string 상세주소부여여부 { get; set; } = null!;

    /// <summary>Whether detailed address exists.</summary>
    [JsonPropertyName("상세주소여부")]
    public string 상세주소여부 { get; set; } = null!;

    /// <summary>In use.</summary>
    [JsonPropertyName("사용여부")]
    public string 사용여부 { get; set; } = null!;

    /// <summary>City name.</summary>
    [JsonPropertyName("시도명")]
    public string 시도명 { get; set; } = null!;

    /// <summary>Romanised city name.</summary>
    [JsonPropertyName("시도명_로마자")]
    public string 시도명로마자 { get; set; } = null!;

    /// <summary>District (sigungu) building name, as recorded in the address DB (주소DB).</summary>
    [JsonPropertyName("시군구_건물명")]
    public string 시군구건물명 { get; set; } = null!;

    /// <summary>District code.</summary>
    [JsonPropertyName("시군구코드")]
    public string 시군구코드 { get; set; } = null!;

    /// <summary>District name.</summary>
    [JsonPropertyName("시군구명")]
    public string 시군구명 { get; set; } = null!;

    /// <summary>Romanised district name.</summary>
    [JsonPropertyName("시군구명_로마자")]
    public string 시군구명로마자 { get; set; } = null!;

    /// <summary>District (sigungu) building name, as recorded in the building and PO box DBs (건물DB, 사서함주소DB).</summary>
    [JsonPropertyName("시군구용_건물명")]
    public string 시군구용건물명 { get; set; } = null!;

    /// <summary>Postal sequence number.</summary>
    [JsonPropertyName("우편일련번호")]
    public string 우편일련번호 { get; set; } = null!;

    /// <summary>Postal code.</summary>
    [JsonPropertyName("우편번호")]
    public string 우편번호 { get; set; } = null!;

    /// <summary>Postal code serial number.</summary>
    [JsonPropertyName("우편번호_일련번호")]
    public string 우편번호일련번호 { get; set; } = null!;

    /// <summary>English legal name.</summary>
    [JsonPropertyName("영문_법정리명")]
    public string 영문법정리명 { get; set; } = null!;

    /// <summary>English town name.</summary>
    [JsonPropertyName("영문읍면동명")]
    public string 영문읍면동명 { get; set; } = null!;

    /// <summary>English legal town name.</summary>
    [JsonPropertyName("영문_법정읍면동명")]
    public string 영문법정읍면동명 { get; set; } = null!;

    /// <summary>English road name.</summary>
    [JsonPropertyName("영문도로명")]
    public string 영문도로명 { get; set; } = null!;

    /// <summary>English city name.</summary>
    [JsonPropertyName("영문시도명")]
    public string 영문시도명 { get; set; } = null!;

    /// <summary>English district name.</summary>
    [JsonPropertyName("영문시군구명")]
    public string 영문시군구명 { get; set; } = null!;

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
