namespace AddressZen;

/// <summary>
/// A key, licensee or config operation was called on a client with no Management Key. Thrown
/// before any request is sent.
/// </summary>
public sealed class MissingManagementKeyException : AddressZenException
{
    internal MissingManagementKeyException()
        : base("This operation needs a Management Key. Pass it as the second argument to the "
            + "AddressZenClient constructor or set AddressZenOptions.ManagementKey.")
    {
    }
}
