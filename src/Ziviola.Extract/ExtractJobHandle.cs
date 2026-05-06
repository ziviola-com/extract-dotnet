using System.Text.Json.Nodes;
using Ziviola.Extract.Core;

namespace Ziviola.Extract;

/// <summary>Handle for monitoring and retrieving results of an async extraction job.</summary>
public sealed class ExtractJobHandle
{
    private readonly ZiviolaTransport _transport;
    public string JobId { get; }

    internal ExtractJobHandle(ZiviolaTransport transport, string jobId)
    {
        _transport = transport;
        JobId = jobId;
    }

    public Task<JsonNode?> StatusAsync(CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Get, $"/api/v1/extract/jobs/{JobId}", null, ct);

    public Task<JsonNode?> ResultsAsync(CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Get, $"/api/v1/extract/jobs/{JobId}/results", null, ct);

    public async Task<JsonNode?> WaitAsync(
        int? timeoutMs = null, int pollIntervalMs = 1000,
        Action<JsonNode?>? onProgress = null, CancellationToken ct = default)
    {
        return await PollingScheduler.PollAsync(
            fetchStatus: () => StatusAsync(ct),
            isTerminal: s => s?["status"]?.GetValue<string>() is "completed" or "failed" or "cancelled",
            getStatus: s => s?["status"]?.GetValue<string>() ?? "",
            jobId: JobId,
            product: "extract",
            pollIntervalMs: pollIntervalMs,
            timeoutMs: timeoutMs,
            onProgress: onProgress,
            ct: ct);
    }

    public Task<JsonNode?> CancelAsync(CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Post, $"/api/v1/extract/jobs/{JobId}/cancel", null, ct);

    public Task<JsonNode?> DeleteAsync(CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Delete, $"/api/v1/extract/jobs/{JobId}", null, ct);
}
