// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;
using AddressZen.Json;

namespace AddressZen;

/// <summary>One of 2 classes, chosen by the fields the API sent.</summary>
/// <remarks>
/// Pattern-match on the class: <c>UsaCassVerifiedAddress</c>, <c>Address</c>.
/// </remarks>
[JsonConverter(typeof(UsaVerifyMatchMatchConverter))]
public interface IUsaVerifyMatchMatch
{
    /// <summary>City name</summary>
    string City { get; }

    /// <summary>City Abbreviation. Empty string if not present</summary>
    string CityAbbreviation { get; }

    /// <summary>Name of the county</summary>
    string County { get; }

    /// <summary>Standard two-letter state abbreviation</summary>
    string State { get; }

    /// <summary>5-digit ZIP Code and the four additional digits</summary>
    string ZipCode { get; }
}

internal sealed class UsaVerifyMatchMatchConverter : JsonConverter<IUsaVerifyMatchMatch>
{
    public override IUsaVerifyMatchMatch Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var value = document.RootElement;
        if (Union.Has(value, "address1", "address2", "address3", "area_code", "carrier_route", "check_digit", "city", "city_abbreviation", "congressional_district", "country_code", "county", "day_light_savings", "delivery_point", "dpv", "dpv_cmra", "dpv_footnotes", "dpv_no_stat", "dpv_vacant", "elot", "finance_number", "fips_county_code", "firm", "footnotes", "geo_coded", "lacs_indicator", "lacs_link_footnote", "lacs_link_indicator", "latitude", "longitude", "parsed_pmb_designator", "parsed_pmb_number", "parsed_post_directional", "parsed_pre_directional", "parsed_primary_number", "parsed_street_name", "parsed_suffix", "parsed_unit_designator", "parsed_unit_number", "rdi", "record_type", "state", "suite_link_footnote", "time_zone", "urbanization", "zip_code"))
        {
            return Union.Read(value, JsonContext.Default.UsaCassVerifiedAddress);
        }

        return Union.Read(value, JsonContext.Default.Address);
    }

    public override void Write(Utf8JsonWriter writer, IUsaVerifyMatchMatch value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case UsaCassVerifiedAddress variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.UsaCassVerifiedAddress);
                break;
            case Address variant:
                JsonSerializer.Serialize(writer, variant, JsonContext.Default.Address);
                break;
            default:
                throw new JsonException($"{value.GetType()} is not a UsaVerifyMatchMatch variant.");
        }
    }
}
