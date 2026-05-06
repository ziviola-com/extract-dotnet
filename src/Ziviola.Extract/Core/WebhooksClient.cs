using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace Ziviola.Extract.Core;

/// <summary>CRUD + management client for Ziviola webhooks.</summary>
public sealed class WebhooksClient
{
    private readonly ZiviolaTransport _transport;
    private readonly string _product;

    public WebhooksClient(ZiviolaTransport transport, string product)
    {
        _transport = transport;
        _product = product;
    }

    public Task<JsonNode?> CreateAsync(object options, CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Post, "/api/v1/auth/webhooks", JsonContent.Create(options), ct);

    public Task<JsonNode?> ListAsync(CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Get, $"/api/v1/auth/webhooks?product={_product}", null, ct);

    public Task<JsonNode?> GetAsync(string key, CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Get, $"/api/v1/auth/webhooks/{key}", null, ct);

    public Task<JsonNode?> UpdateAsync(string key, object options, CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Patch, $"/api/v1/auth/webhooks/{key}", JsonContent.Create(options), ct);

    public Task<JsonNode?> DeleteAsync(string key, CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Delete, $"/api/v1/auth/webhooks/{key}", null, ct);

    public Task<JsonNode?> RotateSecretAsync(string key, CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Post, $"/api/v1/auth/webhooks/{key}/rotate-secret", null, ct);

    public Task<JsonNode?> TestAsync(string key, string jobId, CancellationToken ct = default) =>
        _transport.RequestAsync(HttpMethod.Post, $"/api/v1/auth/webhooks/{key}/test",
            JsonContent.Create(new { jobId }), ct);
}
