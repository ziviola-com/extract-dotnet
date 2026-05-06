using System.Text.Json.Nodes;

namespace Ziviola.Extract.Core;

/// <summary>Usage normalization from the Ziviola API.</summary>
public static class UsageNormalizer
{
    public static async Task<UsageSummary> FetchUsageAsync(ZiviolaTransport transport, CancellationToken ct = default)
    {
        var data = await transport.RequestAsync(HttpMethod.Get, "/api/v1/auth/usage", null, ct);
        var used = data?["count"]?.GetValue<int>() ?? data?["used"]?.GetValue<int>() ?? 0;
        var limit = data?["limit"]?.GetValue<int?>();
        var remaining = limit.HasValue ? limit.Value - used : (int?)null;
        return new UsageSummary(used, limit, remaining);
    }
}

public record UsageSummary(int Used, int? Limit, int? Remaining);
