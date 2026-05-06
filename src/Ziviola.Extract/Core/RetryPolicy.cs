using Ziviola.Extract.Core.Exceptions;

namespace Ziviola.Extract.Core;

/// <summary>Retry with exponential back-off on transient errors.</summary>
public static class RetryPolicy
{
    public static async Task<T> RunAsync<T>(Func<Task<T>> fn, int maxRetries = 2, CancellationToken ct = default)
    {
        int attempt = 0;
        while (true)
        {
            try
            {
                return await fn();
            }
            catch (Exception ex) when (attempt < maxRetries && IsRetryable(ex))
            {
                await Task.Delay(ComputeDelay(attempt), ct);
                attempt++;
            }
        }
    }

    public static async Task RunAsync(Func<Task> fn, int maxRetries = 2, CancellationToken ct = default)
    {
        await RunAsync<int>(async () => { await fn(); return 0; }, maxRetries, ct);
    }

    private static bool IsRetryable(Exception ex) => ex switch
    {
        ConnectionException => true,
        ApiException api => api.StatusCode == 429 || (api.StatusCode >= 500 && api.StatusCode != 501),
        _ => false,
    };

    private static TimeSpan ComputeDelay(int attempt)
    {
        double baseMs = 500;
        double delay = baseMs * Math.Pow(2, attempt);
        double jitter = delay * 0.2 * Random.Shared.NextDouble();
        return TimeSpan.FromMilliseconds(Math.Min(delay + jitter, 10000));
    }
}
