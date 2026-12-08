using System.Net.Http.Headers;
using System.Text.Json.Serialization.Metadata;

namespace AddressZen.Http;

/// <summary>
/// One call to one operation: its HTTP method, path and credential, plus query parameters and an
/// optional JSON body. Generated operations build one and pass it to the client.
/// </summary>
internal sealed class ApiRequest
{
    private string _path;

    public ApiRequest(HttpMethod method, string template, Auth auth)
    {
        Method = method;
        _path = template;
        Auth = auth;
    }

    public HttpMethod Method { get; }

    public Auth Auth { get; }

    public QueryString Query { get; } = new();

    public HttpContent? Content { get; private set; }

    /// <summary>The path with its parameters filled in, such as <c>/keys/ak_test</c>, then the query.</summary>
    public string PathAndQuery => _path + Query;

    /// <summary>Fills <c>{name}</c> in the path template with the escaped value.</summary>
    public ApiRequest Path(string name, string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(name);
        }

        _path = _path.Replace("{" + name + "}", Uri.EscapeDataString(value));
        return this;
    }

    /// <summary>Sends <paramref name="body"/> as JSON. Body classes omit their null properties.</summary>
    public ApiRequest Body<T>(T body, JsonTypeInfo<T> type)
    {
        if (body is null)
        {
            throw new ArgumentNullException(nameof(body));
        }

        var content = new ByteArrayContent(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(body, type));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        Content = content;
        return this;
    }
}
