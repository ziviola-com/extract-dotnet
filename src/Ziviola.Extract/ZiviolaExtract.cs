using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Ziviola.Extract.Core;

namespace Ziviola.Extract;

/// <summary>
/// Main entry point for the Ziviola Extract API.
/// </summary>
public sealed class ZiviolaExtract : IDisposable
{
    private readonly ZiviolaTransport _transport;
    public WebhooksClient Webhooks { get; }

    public ZiviolaExtract(
        string? apiKey = null,
        string? accessToken = null,
        string baseUrl = "https://api.ziviola.com",
        TimeSpan? timeout = null)
    {
        var auth = ZiviolaAuth.FromEnvironment("ZIVIOLA_EXTRACT_API_KEY", apiKey, accessToken);
        _transport = new ZiviolaTransport(auth, baseUrl, timeout, "ziviola-extract-dotnet/0.1.0");
        Webhooks = new WebhooksClient(_transport, "extract");
    }

    /// <summary>Synchronously extract content from a document.</summary>
    public async Task<ExtractResult> ExtractAsync(
        string filePath,
        string outputFormat = "markdown",
        object? extractOptions = null,
        CancellationToken ct = default)
    {
        var bytes = await File.ReadAllBytesAsync(filePath, ct);
        return await ExtractAsync(bytes, Path.GetFileName(filePath), outputFormat, extractOptions, ct);
    }

    /// <summary>Synchronously extract content from bytes.</summary>
    public async Task<ExtractResult> ExtractAsync(
        byte[] fileBytes,
        string filename,
        string outputFormat = "markdown",
        object? extractOptions = null,
        CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", filename);
        content.Add(new StringContent(outputFormat), "outputFormat");

        if (extractOptions != null)
        {
            var optionsJson = System.Text.Json.JsonSerializer.Serialize(extractOptions);
            content.Add(new StringContent(optionsJson, System.Text.Encoding.UTF8, "application/json"), "extractOptions");
        }

        var response = await _transport.RequestRawAsync(HttpMethod.Post, "/api/v1/extract/convert", content, ct);
        return await ExtractResult.FromResponseAsync(response, ct);
    }

    /// <summary>Create a new async extraction job.</summary>
    public async Task<ExtractJob> CreateJobAsync(object? options = null, CancellationToken ct = default)
    {
        var resp = await _transport.RequestAsync(HttpMethod.Post, "/api/v1/extract/jobs",
            options != null ? JsonContent.Create(options) : null, ct);
        var jobId = resp?["id"]?.GetValue<string>() ?? resp?["jobId"]?.GetValue<string>() ?? "";
        return new ExtractJob(_transport, jobId);
    }

    /// <summary>Get a handle to an existing job.</summary>
    public ExtractJobHandle Job(string jobId) => new(_transport, jobId);

    /// <summary>Get current API usage.</summary>
    public Task<UsageSummary> UsageAsync(CancellationToken ct = default) =>
        UsageNormalizer.FetchUsageAsync(_transport, ct);

    public void Dispose() => _transport.Dispose();
}
