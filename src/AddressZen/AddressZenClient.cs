using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using AddressZen.Http;

namespace AddressZen;

/// <summary>
/// The API client: one <c>…Async</c> method per API operation. Create one and reuse it; it is
/// safe to share across threads.
/// </summary>
public sealed partial class AddressZenClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly bool _ownsHttp;
    private readonly string _apiKey;
    private readonly string? _managementKey;
    private readonly string _baseUrl;
    private readonly string _userAgent;

    /// <summary>A client with its own <see cref="HttpClient"/>.</summary>
    /// <param name="apiKey">The API key (<c>ak_…</c>) or licensee key (<c>sl_…</c>).</param>
    /// <param name="managementKey">The Management Key (<c>uk_…</c>), for key, licensee and config operations.</param>
    public AddressZenClient(string apiKey, string? managementKey = null)
        : this(new AddressZenOptions { ApiKey = apiKey, ManagementKey = managementKey })
    {
    }

    /// <summary>A client with its own <see cref="HttpClient"/>.</summary>
    public AddressZenClient(AddressZenOptions options)
        : this(CreateHttpClient(), options, ownsHttp: true)
    {
    }

    /// <summary>
    /// A client that sends requests with <paramref name="httpClient"/> and never disposes it. This is
    /// the constructor <c>services.AddHttpClient&lt;AddressZenClient&gt;()</c> calls, with the
    /// options registered as a service.
    /// </summary>
    public AddressZenClient(HttpClient httpClient, AddressZenOptions options)
        : this(httpClient, options, ownsHttp: false)
    {
    }

    private AddressZenClient(HttpClient httpClient, AddressZenOptions options, bool ownsHttp)
    {
        if (httpClient is null)
        {
            throw new ArgumentNullException(nameof(httpClient));
        }

        if (options is null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var apiKey = options.ApiKey?.Trim();
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new ArgumentException("An API key is required.", nameof(options));
        }

        _http = httpClient;
        _ownsHttp = ownsHttp;
        _apiKey = apiKey!;
        _managementKey = string.IsNullOrWhiteSpace(options.ManagementKey) ? null : options.ManagementKey!.Trim();
        _baseUrl = (options.BaseUrl ?? AddressZenOptions.DefaultBaseUrl).AbsoluteUri.TrimEnd('/');
        _userAgent = UserAgent.Combine(httpClient.DefaultRequestHeaders.UserAgent.ToString(), options.UserAgent);
    }

    /// <summary>Disposes the <see cref="HttpClient"/> if this client created it.</summary>
    public void Dispose()
    {
        if (_ownsHttp)
        {
            _http.Dispose();
        }
    }

    internal async Task<T> SendAsync<T>(ApiRequest request, JsonTypeInfo<T> type, CancellationToken cancellationToken)
    {
        var (status, body) = await SendAsync(request, "application/json", cancellationToken).ConfigureAwait(false);
        try
        {
            return JsonSerializer.Deserialize(body, type) ?? throw new UnserializableResponseException(status, body, null);
        }
        catch (JsonException exception)
        {
            throw new UnserializableResponseException(status, body, exception);
        }
    }

    internal async Task<string> SendTextAsync(ApiRequest request, CancellationToken cancellationToken)
    {
        var (_, body) = await SendAsync(request, "text/csv", cancellationToken).ConfigureAwait(false);
        return body;
    }

    private async Task<(System.Net.HttpStatusCode Status, string Body)> SendAsync(ApiRequest request, string accept, CancellationToken cancellationToken)
    {
        // Resolved first, so a missing Management Key throws before anything is sent
        var authorization = Authorization(request.Auth);

        using var message = new HttpRequestMessage(request.Method, _baseUrl + request.PathAndQuery) { Content = request.Content };
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));
        message.Headers.TryAddWithoutValidation("User-Agent", _userAgent);
        if (authorization is not null)
        {
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authorization);
        }

        using var response = await _http.SendAsync(message, HttpCompletionOption.ResponseContentRead, cancellationToken).ConfigureAwait(false);
#if NET
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
        if (!response.IsSuccessStatusCode)
        {
            throw ApiException.From(response.StatusCode, response.ReasonPhrase, body);
        }

        return (response.StatusCode, body);
    }

    // Each key goes only to the operations that declare it, keeping the Management Key off address traffic
    private string? Authorization(Auth auth) => auth switch
    {
        Auth.ApiKey => _apiKey,
        Auth.ManagementKey => _managementKey ?? throw new MissingManagementKeyException(),
        _ => null,
    };

    private static HttpClient CreateHttpClient()
    {
#if NET
        // Recycles pooled connections so a long-lived client follows DNS changes
        return new HttpClient(new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) });
#else
        return new HttpClient();
#endif
    }
}
