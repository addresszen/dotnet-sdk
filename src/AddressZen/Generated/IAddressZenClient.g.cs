// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

namespace AddressZen;

/// <summary>Every API operation of <see cref="AddressZenClient"/>, for mocking.</summary>
public partial interface IAddressZenClient
{
    /// <summary>Availability.</summary>
    /// <remarks>Returns whether an API key can be used now, the search contexts it is licensed for and the context that best matches the caller's IP address. The response reports these as <c>available</c>, <c>contexts</c> and <c>context</c>.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-availability">Endpoint reference</seealso>
    Task<ApiKeyResponse> KeyAvailabilityAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Details.</summary>
    /// <remarks>Returns private data on a key: remaining lookups, licensed datasets, usage limits, notification settings and the search contexts the key can serve. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-details">Endpoint reference</seealso>
    Task<ApiKeyDetailsResponse> KeyDetailsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Update Details.</summary>
    /// <remarks>Updates a key's settings and returns its private details. Only the fields you send change. A key on an unlimited plan ignores changes to <c>datasets</c>, <c>daily_limit</c> and <c>monthly_limit</c>. Datasets set by your plan cannot be changed here: sending one with a different value returns a 400. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/update-key-details">Endpoint reference</seealso>
    Task<ApiKeyDetailsResponse> UpdateKeyDetailsAsync(string key, UpdateKeyDetailsBody body, CancellationToken cancellationToken = default);

    /// <summary>Usage Stats.</summary>
    /// <remarks>Reports the number of lookups a key consumed over a date range, as a total and a daily breakdown. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-usage">Endpoint reference</seealso>
    Task<ApiKeyUsageResponse> KeyUsageAsync(string key, KeyUsageParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Logs (CSV).</summary>
    /// <remarks>Returns a CSV of the charged lookups made on a key, one row per request. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-logs">Endpoint reference</seealso>
    Task<string> KeyLogsAsync(string key, KeyLogsParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Verify Address.</summary>
    /// <remarks>Verifies an address against the USPS Coding Accuracy Support System (CASS) and returns it standardized and corrected.</remarks>
    /// <param name="body">The JSON body.</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/address-verify">Endpoint reference</seealso>
    Task<VerifyResponse> AddressVerifyAsync(AddressVerifyBody body, AddressVerifyParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Find Address.</summary>
    /// <remarks>Returns address suggestions for a partial address, ranked by relevance. Use it to autofill an address form as the user types.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/find-address">Endpoint reference</seealso>
    Task<AutocompleteResponse> FindAddressAsync(FindAddressParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Retrieve Address.</summary>
    /// <remarks>Returns the full address for an autocomplete suggestion id.</remarks>
    /// <param name="address">ID of address suggestion</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/retrieve-address">Endpoint reference</seealso>
    Task<UsaResolveAddressResponse> RetrieveAddressAsync(string address, RetrieveAddressParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Find Place.</summary>
    /// <remarks>Returns place suggestions for a query, ranked by relevance. Places cover countries, administrative areas at every level (such as states, counties and districts), capitals and towns that are the seat of an administrative area. Other towns and villages are not covered, nor are districts within a town or city: a county seat matches, a district inside it does not. Historical places are excluded.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/find-place">Endpoint reference</seealso>
    Task<PlaceResponse> FindPlaceAsync(FindPlaceParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Resolve Place.</summary>
    /// <remarks>Returns the full place for a place ID taken from a <c>/places</c> suggestion.</remarks>
    /// <param name="place">ID of place suggestion</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/resolve-place">Endpoint reference</seealso>
    Task<ResolvePlaceResponse> ResolvePlaceAsync(string place, ResolvePlaceParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>List.</summary>
    /// <remarks>Returns a key's licensees, oldest first, up to 100 per request. The list omits canceled licensees. The key must be enabled for sublicensing. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/list-licensees">Endpoint reference</seealso>
    Task<LicenseesResponse> ListLicenseesAsync(string key, ListLicenseesParams? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create.</summary>
    /// <remarks>Creates a licensee on a key and returns it with its generated <c>sl_</c> key. The key must be enabled for sublicensing. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/create-licensee">Endpoint reference</seealso>
    Task<LicenseeResponse> CreateLicenseeAsync(string key, CreateLicenseeBody body, CancellationToken cancellationToken = default);

    /// <summary>Retrieve.</summary>
    /// <remarks>Returns a licensee by its <c>sl_</c> key. A canceled or unknown licensee returns <c>404</c>. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/retrieve-licensee">Endpoint reference</seealso>
    Task<LicenseeResponse> RetrieveLicenseeAsync(string key, string licensee, CancellationToken cancellationToken = default);

    /// <summary>Cancel.</summary>
    /// <remarks>Cancels a licensee. Its key stops working and it drops out of the licensee list. Contact us to reverse it. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/delete-licensee">Endpoint reference</seealso>
    Task<DeleteLicenseeResponse> DeleteLicenseeAsync(string key, string licensee, CancellationToken cancellationToken = default);

    /// <summary>Update.</summary>
    /// <remarks>Updates a licensee's address, ZIP or postal code, allowed URLs and daily limit. Returns the updated licensee. The name is fixed at creation. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/update-licensee">Endpoint reference</seealso>
    Task<LicenseeResponse> UpdateLicenseeAsync(string key, string licensee, UpdateLicenseeBody body, CancellationToken cancellationToken = default);

    /// <summary>Regenerate Key.</summary>
    /// <remarks>Regenerates a licensee's key and returns the licensee with the new key. The previous key stops working immediately, so update any integration that uses it. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/regenerate-licensee-key">Endpoint reference</seealso>
    Task<LicenseeResponse> RegenerateLicenseeKeyAsync(string key, string licensee, CancellationToken cancellationToken = default);

    /// <summary>List.</summary>
    /// <remarks>Returns every configuration stored against a key, oldest first. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/list-configs">Endpoint reference</seealso>
    Task<ConfigsResponse> ListConfigsAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Create.</summary>
    /// <remarks>Creates a named configuration on a key and returns it. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/create-config">Endpoint reference</seealso>
    Task<ConfigResponse> CreateConfigAsync(string key, CreateConfigBody body, CancellationToken cancellationToken = default);

    /// <summary>Retrieve.</summary>
    /// <remarks>Returns a configuration by name. This request needs no Management Key, so a browser integration can read its own configuration at runtime.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="config">Configuration Name</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/retrieve-config">Endpoint reference</seealso>
    Task<ConfigResponse> RetrieveConfigAsync(string key, string config, CancellationToken cancellationToken = default);

    /// <summary>Delete.</summary>
    /// <remarks>Permanently deletes a configuration object. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="config">Configuration Name</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/delete-config">Endpoint reference</seealso>
    Task<DeleteConfigResponse> DeleteConfigAsync(string key, string config, CancellationToken cancellationToken = default);

    /// <summary>Update.</summary>
    /// <remarks>Replaces a configuration's payload and returns the updated configuration. The name is fixed at creation. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="config">Configuration Name</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/update-config">Endpoint reference</seealso>
    Task<ConfigResponse> UpdateConfigAsync(string key, string config, UpdateConfigBody body, CancellationToken cancellationToken = default);

    /// <summary>Email Validation.</summary>
    /// <remarks>Validates an email address and reports whether it is deliverable.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/email-validation">Endpoint reference</seealso>
    Task<EmailResponse> EmailValidationAsync(EmailValidationParams query, CancellationToken cancellationToken = default);

    /// <summary>Phone Number Validation.</summary>
    /// <remarks>Validates a phone number and returns its country, its national and international formats and the network it was originally assigned to.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/phone-number-validation">Endpoint reference</seealso>
    Task<PhoneNumberResponse> PhoneNumberValidationAsync(PhoneNumberValidationParams query, CancellationToken cancellationToken = default);
}
