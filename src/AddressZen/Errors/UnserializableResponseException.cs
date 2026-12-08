using System.Net;

namespace AddressZen;

/// <summary>
/// A success response whose body could not be read as the operation's response type: not JSON,
/// or JSON of a different shape. <see cref="Body"/> holds the body as sent.
/// </summary>
public sealed class UnserializableResponseException : AddressZenException
{
    internal UnserializableResponseException(HttpStatusCode statusCode, string body, Exception? innerException)
        : base(innerException?.Message ?? "The response body is empty or null.", innerException)
    {
        StatusCode = statusCode;
        Body = body;
    }

    /// <summary>The HTTP status, such as <see cref="HttpStatusCode.OK"/>.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>The response body as sent.</summary>
    public string Body { get; }
}
