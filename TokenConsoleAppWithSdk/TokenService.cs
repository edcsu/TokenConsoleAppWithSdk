using Refit;

namespace TokenConsoleAppWithSdk;

public class TokenService(IDiscoveryApi discoveryApi, IHttpClientFactory httpClientFactory)
{
    public const string TokenClientName = "token";

    public async Task<TokenResponse> GetNewTokenAsync(AuthServiceSettings settings, CancellationToken cancellationToken)
    {
        var discovery = await discoveryApi.GetDiscoveryDocumentAsync(cancellationToken);

        // Don't send the secret anywhere if the discovery document looks wrong.
        if (discovery.Issuer?.TrimEnd('/') != settings.Authority?.TrimEnd('/'))
        {
            throw new InvalidOperationException("Discovery issuer does not match the configured authority.");
        }

        if (!Uri.TryCreate(discovery.TokenEndpoint, UriKind.Absolute, out var endpoint) || endpoint.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidOperationException("Token endpoint is missing or is not HTTPS.");
        }

        var httpClient = httpClientFactory.CreateClient(TokenClientName);
        httpClient.BaseAddress = new Uri(endpoint.GetLeftPart(UriPartial.Authority));

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = settings.ClientId ?? "",
            ["client_secret"] = settings.ClientSecret ?? "",
            ["scope"] = settings.AccessScope ?? ""
        };

        return await RestService.ForGenerated<ITokenApi>(httpClient, AuthJsonContext.Default)
            .RequestTokenAsync(endpoint.AbsolutePath.TrimStart('/'), form, cancellationToken);
    }
}
