namespace Ziviola.Extract.Core;

/// <summary>Authentication credentials. Provide exactly one of ApiKey or AccessToken.</summary>
public sealed class ZiviolaAuth
{
    private readonly string _headerName;
    private readonly string _headerValue;

    private ZiviolaAuth(string headerName, string headerValue)
    {
        _headerName = headerName;
        _headerValue = headerValue;
    }

    public static ZiviolaAuth FromApiKey(string apiKey) =>
        new("x-api-key", apiKey);

    public static ZiviolaAuth FromAccessToken(string accessToken) =>
        new("Authorization", $"Bearer {accessToken}");

    public static ZiviolaAuth FromEnvironment(string envVar, string? apiKey = null, string? accessToken = null)
    {
        if (apiKey != null && accessToken != null)
            throw new ArgumentException("Provide either apiKey or accessToken, not both.");

        var resolvedKey = apiKey ?? Environment.GetEnvironmentVariable(envVar);
        if (resolvedKey != null)
            return FromApiKey(resolvedKey);
        if (accessToken != null)
            return FromAccessToken(accessToken);

        throw new ArgumentException($"No credentials provided and environment variable {envVar} is not set.");
    }

    public (string Name, string Value) GetHeader() => (_headerName, _headerValue);
}
