using System.Globalization;
using System.Text;

namespace AddressZen.Http;

/// <summary>
/// Query parameters as the API reads them: nulls dropped, booleans as <c>true</c>/<c>false</c>,
/// numbers in the invariant culture, lists comma-joined (the spec's <c>filter</c> and <c>tags</c> form).
/// </summary>
internal sealed class QueryString
{
    private readonly StringBuilder _query = new();

    public void Add(string name, string? value)
    {
        if (value is null)
        {
            return;
        }

        _query.Append(_query.Length == 0 ? '?' : '&')
            .Append(Uri.EscapeDataString(name))
            .Append('=')
            .Append(Uri.EscapeDataString(value));
    }

    public void Add(string name, long? value) =>
        Add(name, value?.ToString(CultureInfo.InvariantCulture));

    public void Add(string name, double? value) =>
        Add(name, value?.ToString("R", CultureInfo.InvariantCulture));

    public void Add(string name, bool? value) =>
        Add(name, value is null ? null : value.Value ? "true" : "false");

    public void Add(string name, IEnumerable<string>? values) =>
        Add(name, values is null ? null : string.Join(",", values));

    public override string ToString() => _query.ToString();
}
