using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using TokenConsoleAppWithSdk;

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var settings = config.GetRequiredSection(AuthServiceSettings.ConfigurationName).Get<AuthServiceSettings>();

if (!Uri.TryCreate(settings?.Authority, UriKind.Absolute, out var authority) || authority.Scheme != Uri.UriSchemeHttps)
{
    Console.Error.WriteLine("Authentication:Authority must be an HTTPS URL.");
    return 1;
}

var services = new ServiceCollection();
services.AddRefitGeneratedClient<IDiscoveryApi>(AuthJsonContext.Default)
    .ConfigureHttpClient(client => client.BaseAddress = authority)
    .AddStandardResilienceHandler();
services.AddHttpClient(TokenService.TokenClientName).AddStandardResilienceHandler();
services.AddTransient<TokenService>();

await using var provider = services.BuildServiceProvider();

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

Console.WriteLine("Getting token from AuthService");
Console.WriteLine($"Accessing: {authority}");

try
{
    var token = await provider.GetRequiredService<TokenService>().GetNewTokenAsync(settings, cancellation.Token);

    Console.WriteLine($"Access token: {token.AccessToken}");
    Console.WriteLine($"Expires In: {token.ExpiresIn} seconds");
    Console.WriteLine($"TokenType: {token.TokenType}");
    Console.WriteLine($"Scope: {token.Scope}");
    return 0;
}
catch (ApiException ex)
{
    Console.Error.WriteLine($"Auth server returned {(int)ex.StatusCode} {ex.ReasonPhrase}");
    if (ex.InnerException is not null)
    {
        Console.Error.WriteLine(ex.InnerException.Message);
    }
    return 1;
}
catch (Exception ex) when (ex is HttpRequestException or InvalidOperationException or OperationCanceledException)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}
