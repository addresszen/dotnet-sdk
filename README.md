<img src="https://docs.addresszen.com/img/sdks/csharp.svg" alt="" width="72">

# AddressZen .NET SDK

Typed calls to the AddressZen API. Runs on .NET 8 or later and on .NET Framework 4.6.2 or later through `netstandard2.0`.

```sh
dotnet add package AddressZen
```

```csharp
using AddressZen;

using var client = new AddressZenClient("ak_test");

var verified = await client.AddressVerifyAsync(new AddressVerifyBody("1010 Cauthen Ln, Alamogordo, NM 88310"));
if (verified.Result is UsaVerifyMatch match)
{
    Console.WriteLine($"{match.AddressLineOne}, {match.City}, {match.State} {match.ZipCode}");
}

var response = await client.FindAddressAsync(new FindAddressParams { Query = "1010 Cauthen Ln" });
foreach (var hit in response.Result.Hits)
{
    Console.WriteLine(hit.Suggestion);
}
```

Each API operation is one `…Async` method on the client, named from its operation ID, such as `AddressVerifyAsync`, `FindAddressAsync` or `KeyUsageAsync`. Query parameters and request bodies are typed classes. Responses are classes with PascalCase properties; fields this version does not know are kept in `AdditionalProperties`. An HTTP error throws `ApiException`, with the HTTP status in `StatusCode` and the API error code in `Code`.

Key, licensee and configuration operations take your Management Key as the second constructor argument. Keep it on your server.

## Use your own HttpClient

Create one client and reuse it. To manage the `HttpClient` yourself, pass it in; the client never disposes an `HttpClient` it did not create. With `IHttpClientFactory`:

```csharp
services.AddSingleton(new AddressZenOptions { ApiKey = "ak_test" });
services.AddHttpClient<IAddressZenClient, AddressZenClient>();
```

Then inject `IAddressZenClient`, which is also what to mock in tests.

[Documentation](https://docs.addresszen.com/docs/sdks/dotnet) covers setup, address verification, autocomplete, email and phone validation, keys, licensees, responses, errors and a reference page for every operation. Coding agents can install the `azn-dotnet-sdk` skill with `npx skills add addresszen/skills`.

## License

SEE LICENSE IN LICENSE
