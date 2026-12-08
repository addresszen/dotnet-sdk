using System.Net;
using System.Text.Json;

namespace AddressZen;

/// <summary>
/// An HTTP error response from the API. <see cref="Code"/> is the API error code, such as
/// <c>4040</c>, or <c>0</c> when the body carries none. The error codes guide lists every code:
/// https://docs.addresszen.com/docs/guides/error-codes
/// </summary>
public sealed class ApiException : AddressZenException
{
    private ApiException(HttpStatusCode statusCode, int code, string body, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
        Body = body;
    }

    /// <summary>The HTTP status, such as <see cref="HttpStatusCode.NotFound"/>.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>The API error code, such as <c>4040</c>, or <c>0</c> when the body carries none.</summary>
    public int Code { get; }

    /// <summary>The response body as sent.</summary>
    public string Body { get; }

    internal static ApiException From(HttpStatusCode statusCode, string? reasonPhrase, string body)
    {
        var (code, message) = Parse(body);
        if (string.IsNullOrEmpty(message))
        {
            message = string.IsNullOrEmpty(reasonPhrase) ? $"HTTP {(int)statusCode}" : reasonPhrase;
        }

        return new ApiException(statusCode, code, body, message!);
    }

    private static (int Code, string? Message) Parse(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return (0, null);
            }

            var code = root.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.Number && c.TryGetInt32(out var n) ? n : 0;
            var message = root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String ? m.GetString() : null;
            return (code, message);
        }
        catch (JsonException)
        {
            return (0, null);
        }
    }
}
