// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

public sealed partial class AddressZenClient : IAddressZenClient
{
    /// <summary>Availability.</summary>
    /// <remarks>Returns whether an API key can be used now, the search contexts it is licensed for and the context that best matches the caller's IP address. The response reports these as <c>available</c>, <c>contexts</c> and <c>context</c>.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-availability">Endpoint reference</seealso>
    public Task<ApiKeyResponse> KeyAvailabilityAsync(string key, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}", Auth.None)
            .Path("key", key);
        return SendAsync(request, JsonContext.Default.ApiKeyResponse, cancellationToken);
    }

    /// <summary>Details.</summary>
    /// <remarks>Returns private data on a key: remaining lookups, licensed datasets, usage limits, notification settings and the search contexts the key can serve. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-details">Endpoint reference</seealso>
    public Task<ApiKeyDetailsResponse> KeyDetailsAsync(string key, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/details", Auth.ManagementKey)
            .Path("key", key);
        return SendAsync(request, JsonContext.Default.ApiKeyDetailsResponse, cancellationToken);
    }

    /// <summary>Update Details.</summary>
    /// <remarks>Updates a key's settings and returns its private details. Only the fields you send change. A key on an unlimited plan ignores changes to <c>datasets</c>, <c>daily_limit</c> and <c>monthly_limit</c>. Datasets set by your plan cannot be changed here: sending one with a different value returns a 400. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/update-key-details">Endpoint reference</seealso>
    public Task<ApiKeyDetailsResponse> UpdateKeyDetailsAsync(string key, UpdateKeyDetailsBody body, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Put, "/keys/{key}/details", Auth.ManagementKey)
            .Path("key", key)
            .Body(body, JsonContext.Default.UpdateKeyDetailsBody);
        return SendAsync(request, JsonContext.Default.ApiKeyDetailsResponse, cancellationToken);
    }

    /// <summary>Usage Stats.</summary>
    /// <remarks>Reports the number of lookups a key consumed over a date range, as a total and a daily breakdown. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-usage">Endpoint reference</seealso>
    public Task<ApiKeyUsageResponse> KeyUsageAsync(string key, KeyUsageParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/usage", Auth.ManagementKey)
            .Path("key", key);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.ApiKeyUsageResponse, cancellationToken);
    }

    /// <summary>Logs (CSV).</summary>
    /// <remarks>Returns a CSV of the charged lookups made on a key, one row per request. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/key-logs">Endpoint reference</seealso>
    public Task<string> KeyLogsAsync(string key, KeyLogsParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/lookups", Auth.ManagementKey)
            .Path("key", key);
        query?.AddTo(request.Query);
        return SendTextAsync(request, cancellationToken);
    }

    /// <summary>Verify Address.</summary>
    /// <remarks>Verifies an address against the USPS Coding Accuracy Support System (CASS) and returns it standardized and corrected.</remarks>
    /// <param name="body">The JSON body.</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/address-verify">Endpoint reference</seealso>
    public Task<VerifyResponse> AddressVerifyAsync(AddressVerifyBody body, AddressVerifyParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Post, "/verify/addresses", Auth.ApiKey)
            .Body(body, JsonContext.Default.AddressVerifyBody);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.VerifyResponse, cancellationToken);
    }

    /// <summary>Find Address.</summary>
    /// <remarks>Returns address suggestions for a partial address, ranked by relevance. Use it to autofill an address form as the user types.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/find-address">Endpoint reference</seealso>
    public Task<AutocompleteResponse> FindAddressAsync(FindAddressParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/autocomplete/addresses", Auth.ApiKey);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.AutocompleteResponse, cancellationToken);
    }

    /// <summary>Retrieve Address.</summary>
    /// <remarks>Returns the full address for an autocomplete suggestion id.</remarks>
    /// <param name="address">ID of address suggestion</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/retrieve-address">Endpoint reference</seealso>
    public Task<UsaResolveAddressResponse> RetrieveAddressAsync(string address, RetrieveAddressParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/autocomplete/addresses/{address}/usa", Auth.ApiKey)
            .Path("address", address);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.UsaResolveAddressResponse, cancellationToken);
    }

    /// <summary>Find Place.</summary>
    /// <remarks>Returns place suggestions for a query, ranked by relevance. Places cover countries, administrative areas at every level (such as states, counties and districts), capitals and towns that are the seat of an administrative area. Other towns and villages are not covered, nor are districts within a town or city: a county seat matches, a district inside it does not. Historical places are excluded.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/find-place">Endpoint reference</seealso>
    public Task<PlaceResponse> FindPlaceAsync(FindPlaceParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/places", Auth.ApiKey);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.PlaceResponse, cancellationToken);
    }

    /// <summary>Resolve Place.</summary>
    /// <remarks>Returns the full place for a place ID taken from a <c>/places</c> suggestion.</remarks>
    /// <param name="place">ID of place suggestion</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/resolve-place">Endpoint reference</seealso>
    public Task<ResolvePlaceResponse> ResolvePlaceAsync(string place, ResolvePlaceParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/places/{place}", Auth.ApiKey)
            .Path("place", place);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.ResolvePlaceResponse, cancellationToken);
    }

    /// <summary>List.</summary>
    /// <remarks>Returns a key's licensees, oldest first, up to 100 per request. The list omits canceled licensees. The key must be enabled for sublicensing. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/list-licensees">Endpoint reference</seealso>
    public Task<LicenseesResponse> ListLicenseesAsync(string key, ListLicenseesParams? query = null, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/licensees", Auth.ManagementKey)
            .Path("key", key);
        query?.AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.LicenseesResponse, cancellationToken);
    }

    /// <summary>Create.</summary>
    /// <remarks>Creates a licensee on a key and returns it with its generated <c>sl_</c> key. The key must be enabled for sublicensing. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/create-licensee">Endpoint reference</seealso>
    public Task<LicenseeResponse> CreateLicenseeAsync(string key, CreateLicenseeBody body, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Post, "/keys/{key}/licensees", Auth.ManagementKey)
            .Path("key", key)
            .Body(body, JsonContext.Default.CreateLicenseeBody);
        return SendAsync(request, JsonContext.Default.LicenseeResponse, cancellationToken);
    }

    /// <summary>Retrieve.</summary>
    /// <remarks>Returns a licensee by its <c>sl_</c> key. A canceled or unknown licensee returns <c>404</c>. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/retrieve-licensee">Endpoint reference</seealso>
    public Task<LicenseeResponse> RetrieveLicenseeAsync(string key, string licensee, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/licensees/{licensee}", Auth.ManagementKey)
            .Path("key", key)
            .Path("licensee", licensee);
        return SendAsync(request, JsonContext.Default.LicenseeResponse, cancellationToken);
    }

    /// <summary>Cancel.</summary>
    /// <remarks>Cancels a licensee. Its key stops working and it drops out of the licensee list. Contact us to reverse it. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/delete-licensee">Endpoint reference</seealso>
    public Task<DeleteLicenseeResponse> DeleteLicenseeAsync(string key, string licensee, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Delete, "/keys/{key}/licensees/{licensee}", Auth.ManagementKey)
            .Path("key", key)
            .Path("licensee", licensee);
        return SendAsync(request, JsonContext.Default.DeleteLicenseeResponse, cancellationToken);
    }

    /// <summary>Update.</summary>
    /// <remarks>Updates a licensee's address, ZIP or postal code, allowed URLs and daily limit. Returns the updated licensee. The name is fixed at creation. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/update-licensee">Endpoint reference</seealso>
    public Task<LicenseeResponse> UpdateLicenseeAsync(string key, string licensee, UpdateLicenseeBody body, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Post, "/keys/{key}/licensees/{licensee}", Auth.ManagementKey)
            .Path("key", key)
            .Path("licensee", licensee)
            .Body(body, JsonContext.Default.UpdateLicenseeBody);
        return SendAsync(request, JsonContext.Default.LicenseeResponse, cancellationToken);
    }

    /// <summary>Regenerate Key.</summary>
    /// <remarks>Regenerates a licensee's key and returns the licensee with the new key. The previous key stops working immediately, so update any integration that uses it. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="licensee">Licensee Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/regenerate-licensee-key">Endpoint reference</seealso>
    public Task<LicenseeResponse> RegenerateLicenseeKeyAsync(string key, string licensee, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Post, "/keys/{key}/licensees/{licensee}/regenerate-key", Auth.ManagementKey)
            .Path("key", key)
            .Path("licensee", licensee);
        return SendAsync(request, JsonContext.Default.LicenseeResponse, cancellationToken);
    }

    /// <summary>List.</summary>
    /// <remarks>Returns every configuration stored against a key, oldest first. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/list-configs">Endpoint reference</seealso>
    public Task<ConfigsResponse> ListConfigsAsync(string key, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/configs", Auth.ManagementKey)
            .Path("key", key);
        return SendAsync(request, JsonContext.Default.ConfigsResponse, cancellationToken);
    }

    /// <summary>Create.</summary>
    /// <remarks>Creates a named configuration on a key and returns it. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/create-config">Endpoint reference</seealso>
    public Task<ConfigResponse> CreateConfigAsync(string key, CreateConfigBody body, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Post, "/keys/{key}/configs", Auth.ManagementKey)
            .Path("key", key)
            .Body(body, JsonContext.Default.CreateConfigBody);
        return SendAsync(request, JsonContext.Default.ConfigResponse, cancellationToken);
    }

    /// <summary>Retrieve.</summary>
    /// <remarks>Returns a configuration by name. This request needs no Management Key, so a browser integration can read its own configuration at runtime.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="config">Configuration Name</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/retrieve-config">Endpoint reference</seealso>
    public Task<ConfigResponse> RetrieveConfigAsync(string key, string config, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/keys/{key}/configs/{config}", Auth.None)
            .Path("key", key)
            .Path("config", config);
        return SendAsync(request, JsonContext.Default.ConfigResponse, cancellationToken);
    }

    /// <summary>Delete.</summary>
    /// <remarks>Permanently deletes a configuration object. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="config">Configuration Name</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/delete-config">Endpoint reference</seealso>
    public Task<DeleteConfigResponse> DeleteConfigAsync(string key, string config, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Delete, "/keys/{key}/configs/{config}", Auth.ManagementKey)
            .Path("key", key)
            .Path("config", config);
        return SendAsync(request, JsonContext.Default.DeleteConfigResponse, cancellationToken);
    }

    /// <summary>Update.</summary>
    /// <remarks>Replaces a configuration's payload and returns the updated configuration. The name is fixed at creation. Needs the Management Key.</remarks>
    /// <param name="key">API Key</param>
    /// <param name="config">Configuration Name</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/update-config">Endpoint reference</seealso>
    public Task<ConfigResponse> UpdateConfigAsync(string key, string config, UpdateConfigBody body, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Post, "/keys/{key}/configs/{config}", Auth.ManagementKey)
            .Path("key", key)
            .Path("config", config)
            .Body(body, JsonContext.Default.UpdateConfigBody);
        return SendAsync(request, JsonContext.Default.ConfigResponse, cancellationToken);
    }

    /// <summary>Email Validation.</summary>
    /// <remarks>Validates an email address and reports whether it is deliverable.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/email-validation">Endpoint reference</seealso>
    public Task<EmailResponse> EmailValidationAsync(EmailValidationParams query, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/emails", Auth.ApiKey);
        (query ?? throw new ArgumentNullException(nameof(query))).AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.EmailResponse, cancellationToken);
    }

    /// <summary>Phone Number Validation.</summary>
    /// <remarks>Validates a phone number and returns its country, its national and international formats and the network it was originally assigned to.</remarks>
    /// <param name="query">Query parameters.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <seealso href="https://docs.addresszen.com/docs/sdks/dotnet/endpoints/phone-number-validation">Endpoint reference</seealso>
    public Task<PhoneNumberResponse> PhoneNumberValidationAsync(PhoneNumberValidationParams query, CancellationToken cancellationToken = default)
    {
        var request = new ApiRequest(HttpMethod.Get, "/phone_numbers", Auth.ApiKey);
        (query ?? throw new ArgumentNullException(nameof(query))).AddTo(request.Query);
        return SendAsync(request, JsonContext.Default.PhoneNumberResponse, cancellationToken);
    }
}
