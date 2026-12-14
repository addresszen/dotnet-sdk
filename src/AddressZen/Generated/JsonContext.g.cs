// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using System.Text.Json.Serialization;

namespace AddressZen;

[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Metadata,
    Converters = new[]
    {
        typeof(Json.TolerantStringConverter),
        typeof(Json.TolerantInt64Converter),
        typeof(Json.TolerantInt32Converter),
        typeof(Json.TolerantDoubleConverter),
        typeof(Json.TolerantBooleanConverter),
        typeof(Json.TolerantNullableInt64Converter),
        typeof(Json.TolerantNullableInt32Converter),
        typeof(Json.TolerantNullableDoubleConverter),
        typeof(Json.TolerantNullableBooleanConverter),
    })]
[JsonSerializable(typeof(AbAddress))]
[JsonSerializable(typeof(AbpAddress))]
[JsonSerializable(typeof(Address))]
[JsonSerializable(typeof(AddressSuggestion))]
[JsonSerializable(typeof(AddressVerifyBody))]
[JsonSerializable(typeof(ApiKey))]
[JsonSerializable(typeof(ApiKeyAutomatedTopup))]
[JsonSerializable(typeof(ApiKeyCurrentPurchase))]
[JsonSerializable(typeof(ApiKeyDailyLimit))]
[JsonSerializable(typeof(ApiKeyDatasets))]
[JsonSerializable(typeof(ApiKeyDetails))]
[JsonSerializable(typeof(ApiKeyDetailsResponse))]
[JsonSerializable(typeof(ApiKeyIndividualLimit))]
[JsonSerializable(typeof(ApiKeyMonthlyLimit))]
[JsonSerializable(typeof(ApiKeyNotifications))]
[JsonSerializable(typeof(ApiKeyResponse))]
[JsonSerializable(typeof(ApiKeyUsageResponse))]
[JsonSerializable(typeof(AutocompleteResponse))]
[JsonSerializable(typeof(AutocompleteResult))]
[JsonSerializable(typeof(AvailableContext))]
[JsonSerializable(typeof(BanAddress))]
[JsonSerializable(typeof(BevAddress))]
[JsonSerializable(typeof(CannarAddress))]
[JsonSerializable(typeof(Carrier))]
[JsonSerializable(typeof(Config))]
[JsonSerializable(typeof(ConfigResponse))]
[JsonSerializable(typeof(ConfigsResponse))]
[JsonSerializable(typeof(ConfigsResult))]
[JsonSerializable(typeof(CreateConfigBody))]
[JsonSerializable(typeof(CreateLicenseeBody))]
[JsonSerializable(typeof(CreateLicenseeDaily))]
[JsonSerializable(typeof(DeleteConfigResponse))]
[JsonSerializable(typeof(DeleteLicenseeResponse))]
[JsonSerializable(typeof(DeletedConfig))]
[JsonSerializable(typeof(DeletedLicensee))]
[JsonSerializable(typeof(EcadAddress))]
[JsonSerializable(typeof(EcafAddress))]
[JsonSerializable(typeof(Email))]
[JsonSerializable(typeof(EmailResponse))]
[JsonSerializable(typeof(FodbosaAddress))]
[JsonSerializable(typeof(GeonamesPlace))]
[JsonSerializable(typeof(GnafAddress))]
[JsonSerializable(typeof(HereAddress))]
[JsonSerializable(typeof(InvalidPhoneNumber))]
[JsonSerializable(typeof(KadasterAddress))]
[JsonSerializable(typeof(KartverketAddress))]
[JsonSerializable(typeof(KeyUsageDay))]
[JsonSerializable(typeof(KeyUsageResult))]
[JsonSerializable(typeof(Licensee))]
[JsonSerializable(typeof(LicenseeDailyUsage))]
[JsonSerializable(typeof(LicenseeResponse))]
[JsonSerializable(typeof(LicenseesResponse))]
[JsonSerializable(typeof(LicenseesResult))]
[JsonSerializable(typeof(MoisAddress))]
[JsonSerializable(typeof(MrAddress))]
[JsonSerializable(typeof(NybAddress))]
[JsonSerializable(typeof(PafAddress))]
[JsonSerializable(typeof(PafaAddress))]
[JsonSerializable(typeof(PafwAddress))]
[JsonSerializable(typeof(PhoneNumber))]
[JsonSerializable(typeof(PhoneNumberResponse))]
[JsonSerializable(typeof(Place))]
[JsonSerializable(typeof(PlaceResponse))]
[JsonSerializable(typeof(PlaceResult))]
[JsonSerializable(typeof(PlaceSuggestion))]
[JsonSerializable(typeof(ResolvePlaceResponse))]
[JsonSerializable(typeof(SdfiAddress))]
[JsonSerializable(typeof(SerpAddress))]
[JsonSerializable(typeof(SwtAddress))]
[JsonSerializable(typeof(UnknownEmail))]
[JsonSerializable(typeof(UpdateConfigBody))]
[JsonSerializable(typeof(UpdateKeyDetailsBody))]
[JsonSerializable(typeof(UpdateKeyDetailsDailyLimit))]
[JsonSerializable(typeof(UpdateKeyDetailsDatasets))]
[JsonSerializable(typeof(UpdateKeyDetailsIndividualLimit))]
[JsonSerializable(typeof(UpdateKeyDetailsMonthlyLimit))]
[JsonSerializable(typeof(UpdateKeyDetailsNotifications))]
[JsonSerializable(typeof(UpdateLicenseeBody))]
[JsonSerializable(typeof(UpdateLicenseeDaily))]
[JsonSerializable(typeof(UpujpAddress))]
[JsonSerializable(typeof(UsaCassVerifiedAddress))]
[JsonSerializable(typeof(UsaResolveAddressResponse))]
[JsonSerializable(typeof(UsaVerifyMatch))]
[JsonSerializable(typeof(UsaVerifyNoMatch))]
[JsonSerializable(typeof(UspsAddress))]
[JsonSerializable(typeof(VerifyResponse))]
internal sealed partial class JsonContext : JsonSerializerContext
{
}
