using System.Text.Json;
using System.Text.Json.Nodes;
using Ziviola.Extract.Core.Exceptions;

namespace Ziviola.Extract.Core;

/// <summary>HTTP transport using HttpClient with auth injection.</summary>
public sealed class ZiviolaTransport : IDisposable
{
    private readonly HttpClient _client;
    private readonly string _baseUrl;
    private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ZiviolaTransport(ZiviolaAuth auth, string baseUrl = "https://api.ziviola.com",
        TimeSpan? timeout = null, string userAgent = "ziviola-sdk-dotnet/0.1.0")
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _client = new HttpClient
        {
            Timeout = timeout ?? TimeSpan.FromSeconds(30),
        };
        _client.DefaultRequestHeaders.Add("User-Agent", userAgent);
        _client.DefaultRequestHeaders.Add("Accept", "application/json");

        var (headerName, headerValue) = auth.GetHeader();
        _client.DefaultRequestHeaders.Add(headerName, headerValue);
    }

    public async Task<JsonNode?> RequestAsync(HttpMethod method, string path,
        HttpContent? content = null, CancellationToken ct = default)
    {
        using var response = await SendAsync(method, path, content, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        if (string.IsNullOrWhiteSpace(json)) return null;
        return JsonNode.Parse(json);
    }

    public async Task<HttpResponseMessage> RequestRawAsync(HttpMethod method, string path,
        HttpContent? content = null, CancellationToken ct = default)
    {
        return await SendAsync(method, path, content, ct);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path,
        HttpContent? content, CancellationToken ct)
    {
        var url = $"{_baseUrl}/{path.TrimStart('/')}";
        using var request = new HttpRequestMessage(method, url) { Content = content };
        try
        {
            var response = await _client.SendAsync(request, HttpCompletionOption.ResponseContentRead, ct);
            if (!response.IsSuccessStatusCode)
                await ThrowApiExceptionAsync(response, ct);
            return response;
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new ZiviolaTimeoutException("Request timed out.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ConnectionException($"Connection failed: {ex.Message}", ex);
        }
    }

    private static async Task ThrowApiExceptionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var status = (int)response.StatusCode;
        string body = await response.Content.ReadAsStringAsync(ct);
        JsonNode? data = null;
        try { data = JsonNode.Parse(body); } catch { /* ignore */ }

        var message = data?["error"]?["message"]?.GetValue<string>()
            ?? data?["message"]?.GetValue<string>()
            ?? response.ReasonPhrase
            ?? status.ToString();

        throw status switch
        {
            401 => new AuthenticationException(message),
            403 => new ForbiddenException(message),
            404 => new NotFoundException(message),
            413 => new PayloadTooLargeException(message),
            400 or 422 => new ValidationException(message),
            429 => new RateLimitException(message,
                ParseHeaderInt(response, "X-RateLimit-Limit"),
                ParseHeaderInt(response, "X-RateLimit-Remaining"),
                ParseHeaderDate(response, "X-RateLimit-Reset")),
            >= 500 => new InternalServerException(message),
            _ => new ApiException(message, status),
        };
    }

    private static int? ParseHeaderInt(HttpResponseMessage r, string name) =>
        r.Headers.TryGetValues(name, out var vals) && int.TryParse(vals.First(), out var v) ? v : null;

    private static DateTimeOffset? ParseHeaderDate(HttpResponseMessage r, string name)
    {
        if (!r.Headers.TryGetValues(name, out var vals)) return null;
        var v = vals.First();
        return long.TryParse(v, out var ts) ? DateTimeOffset.FromUnixTimeSeconds(ts) : null;
    }

    public void Dispose() => _client.Dispose();
}
