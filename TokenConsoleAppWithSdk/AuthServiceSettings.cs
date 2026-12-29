namespace TokenConsoleAppWithSdk;

public record AuthServiceSettings
{
    public const string ConfigurationName = "Authentication";

    public string? Authority { get; init; }
    public string? ApiName { get; init; }
    public string? ClientId { get; init; }
    public string? ClientSecret { get; init; }
    public string? AccessScope { get; init; }
}
