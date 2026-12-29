using Refit;

namespace TokenConsoleAppWithSdk;

public interface IDiscoveryApi
{
    [Get("/.well-known/openid-configuration")]
    Task<DiscoveryDocument> GetDiscoveryDocumentAsync(CancellationToken cancellationToken);
}

public interface ITokenApi
{
    // The path comes from the discovery document. "**" keeps its slashes as they are.
    [Post("/{**path}")]
    Task<TokenResponse> RequestTokenAsync(
        string path,
        [Body(BodySerializationMethod.UrlEncoded)] Dictionary<string, string> form,
        CancellationToken cancellationToken);
}
