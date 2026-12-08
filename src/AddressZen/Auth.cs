namespace AddressZen;

/// <summary>The credential an operation declares in the OpenAPI spec.</summary>
internal enum Auth
{
    /// <summary>Public operations such as key availability.</summary>
    None,

    /// <summary>Address, place, email and phone operations: the API key.</summary>
    ApiKey,

    /// <summary>Key, licensee and config management: the Management Key.</summary>
    ManagementKey,
}
