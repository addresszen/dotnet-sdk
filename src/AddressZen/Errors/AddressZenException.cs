namespace AddressZen;

/// <summary>
/// The base of every exception the SDK throws. Network failures surface as
/// <see cref="HttpRequestException"/> and cancellation or timeouts as
/// <see cref="OperationCanceledException"/>, both straight from <see cref="HttpClient"/>.
/// </summary>
public abstract class AddressZenException : Exception
{
    private protected AddressZenException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
