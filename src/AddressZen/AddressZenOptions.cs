namespace AddressZen;

/// <summary>
/// Settings for <see cref="AddressZenClient"/>. The client copies them when it is created.
/// </summary>
public sealed class AddressZenOptions
{
    /// <summary>The API base URL the client sends requests to by default.</summary>
    public static readonly Uri DefaultBaseUrl = new("https://api.addresszen.com/v1");

    /// <summary>The API key (<c>ak_…</c>) or licensee key (<c>sl_…</c>) sent with address, place, email and phone operations.</summary>
    public string ApiKey { get; set; } = "";

    /// <summary>The Management Key (<c>uk_…</c>) sent with key, licensee and config operations. Keep it on your server.</summary>
    public string? ManagementKey { get; set; }

    /// <summary>The API base URL. Defaults to <see cref="DefaultBaseUrl"/>.</summary>
    public Uri BaseUrl { get; set; } = DefaultBaseUrl;

    /// <summary>
    /// A <c>User-Agent</c> naming your application, such as <c>my-app/1.2</c>. The SDK adds its own
    /// identifier after it, so the API can always tell which SDK sent a request.
    /// </summary>
    public string? UserAgent { get; set; }
}
