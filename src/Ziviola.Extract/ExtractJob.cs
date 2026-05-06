using System.Net.Http.Json;
using Ziviola.Extract.Core;

namespace Ziviola.Extract;

/// <summary>Builder for an async extraction job.</summary>
public sealed class ExtractJob
{
    private readonly ZiviolaTransport _transport;
    private readonly List<Func<Task>> _pending = new();

    public string JobId { get; }

    internal ExtractJob(ZiviolaTransport transport, string jobId)
    {
        _transport = transport;
        JobId = jobId;
    }

    public ExtractJob AttachFile(string filePath, string? filename = null, string? contentType = null)
    {
        _pending.Add(async () =>
        {
            var bytes = await File.ReadAllBytesAsync(filePath);
            var fn = filename ?? Path.GetFileName(filePath);
            var ct = contentType ?? "application/octet-stream";
            await PresignedUpload.UploadAsync(
                _transport,
                $"/api/v1/extract/jobs/{JobId}/inputs",
                new { input = new { source = "upload", contentType = ct, filename = fn } },
                bytes, ct, responseField: "id");
        });
        return this;
    }

    public ExtractJob AttachUrl(string url, object? options = null)
    {
        _pending.Add(async () =>
        {
            await _transport.RequestAsync(HttpMethod.Post, $"/api/v1/extract/jobs/{JobId}/inputs",
                JsonContent.Create(new { input = new { source = "url", url, options } }));
        });
        return this;
    }

    public async Task<ExtractJobHandle> StartAsync(CancellationToken ct = default)
    {
        foreach (var fn in _pending)
            await fn();

        await _transport.RequestAsync(HttpMethod.Post, $"/api/v1/extract/jobs/{JobId}/start", null, ct);
        return new ExtractJobHandle(_transport, JobId);
    }
}
