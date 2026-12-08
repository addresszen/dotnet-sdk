// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddressZen;

/// <summary>Multiple Residence Address</summary>
/// <remarks>
/// Raw Royal Mail Multiple Residence record backing an <c>mr</c> address.
///
/// Multiple Residence holds sub-premises (flats, rooms) that share a parent PAF delivery point. <c>umprn</c> keys the residence, <c>udprn</c> the parent delivery point. The record has no <c>po_box</c>.
/// </remarks>
public sealed class MrAddress : INativeRecord
{
    /// <summary>Known values: <c>mr</c>. Others may appear.</summary>
    [JsonPropertyName("dataset")]
    public string Dataset { get; set; } = null!;

    /// <summary>Postcode, space separated</summary>
    [JsonPropertyName("postcode")]
    public string Postcode { get; set; } = null!;

    /// <summary>Royal Mail post town, title cased</summary>
    [JsonPropertyName("post_town")]
    public string PostTown { get; set; } = null!;

    /// <summary>Dependant locality. Empty string when not present</summary>
    [JsonPropertyName("dependant_locality")]
    public string DependantLocality { get; set; } = null!;

    /// <summary>Double dependant locality. Empty string when not present</summary>
    [JsonPropertyName("double_dependant_locality")]
    public string DoubleDependantLocality { get; set; } = null!;

    /// <summary>Street name</summary>
    [JsonPropertyName("thoroughfare")]
    public string Thoroughfare { get; set; } = null!;

    /// <summary>Dependant street name. Empty string when not present</summary>
    [JsonPropertyName("dependant_thoroughfare")]
    public string DependantThoroughfare { get; set; } = null!;

    /// <summary>Building number. Empty string when not present, or when PAF merges it into the building name</summary>
    [JsonPropertyName("building_number")]
    public string BuildingNumber { get; set; } = null!;

    /// <summary>Building name. Empty string when not present</summary>
    [JsonPropertyName("building_name")]
    public string BuildingName { get; set; } = null!;

    /// <summary>Sub building name. Empty string when not present</summary>
    [JsonPropertyName("sub_building_name")]
    public string SubBuildingName { get; set; } = null!;

    /// <summary>Department name within an organisation. Empty string when not present</summary>
    [JsonPropertyName("department_name")]
    public string DepartmentName { get; set; } = null!;

    /// <summary>Organisation name. Empty string when not present</summary>
    [JsonPropertyName("organisation_name")]
    public string OrganisationName { get; set; } = null!;

    /// <summary>Unique Delivery Point Reference Number</summary>
    [JsonPropertyName("udprn")]
    public long Udprn { get; set; }

    /// <summary>Postcode type. Known values: <c>S</c>, <c>L</c>, <c>""</c>. Others may appear.</summary>
    [JsonPropertyName("postcode_type")]
    public string PostcodeType { get; set; } = null!;

    /// <summary>Small user organisation indicator. <c>Y</c> where the small user postcode is held by an organisation</summary>
    [JsonPropertyName("su_organisation_indicator")]
    public string SuOrganisationIndicator { get; set; } = null!;

    /// <summary>Royal Mail delivery point suffix</summary>
    [JsonPropertyName("delivery_point_suffix")]
    public string DeliveryPointSuffix { get; set; } = null!;

    /// <summary>Unique Multiple Residence Reference Number</summary>
    [JsonPropertyName("umprn")]
    public long Umprn { get; set; }

    /// <summary>Fields the API sent that this class does not declare, kept as sent.</summary>
    [JsonExtensionData]
    public IDictionary<string, JsonElement>? AdditionalProperties { get; set; }
}
