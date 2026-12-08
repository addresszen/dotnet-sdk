using System.Reflection;

namespace AddressZen.Http;

/// <summary>The SDK's <c>User-Agent</c> identifier, from the package version release-please sets.</summary>
internal static class UserAgent
{
    public static readonly string Identifier = $"addresszen-dotnet-sdk/{Version()} dotnet/{Environment.Version}";

    /// <summary>Any application <c>User-Agent</c> first, then the SDK identifier.</summary>
    public static string Combine(params string?[] application)
    {
        var parts = application.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!.Trim());
        return string.Join(" ", parts.Append(Identifier));
    }

    private static string Version()
    {
        var version = typeof(UserAgent).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";
        var metadata = version.IndexOf('+');
        return metadata < 0 ? version : version.Substring(0, metadata);
    }
}
