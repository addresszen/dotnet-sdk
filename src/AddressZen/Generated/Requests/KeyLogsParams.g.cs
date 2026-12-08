// Generated from the OpenAPI spec. Do not edit.

#nullable enable
#pragma warning disable CS1591 // a property the spec leaves undescribed has no XML doc

using AddressZen.Http;

namespace AddressZen;

/// <summary>Query parameters for <c>KeyLogsAsync</c>.</summary>
public sealed class KeyLogsParams
{
    /// <summary>Start Timestamp</summary>
    public long? Start { get; set; }

    /// <summary>End Timestamp</summary>
    public long? End { get; set; }

    /// <summary>Licensee Key</summary>
    public string? Licensee { get; set; }

    internal void AddTo(QueryString query)
    {
        query.Add("start", Start);
        query.Add("end", End);
        query.Add("licensee", Licensee);
    }
}
