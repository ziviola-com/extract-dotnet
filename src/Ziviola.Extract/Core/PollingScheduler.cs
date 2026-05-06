using Ziviola.Extract.Core.Exceptions;

namespace Ziviola.Extract.Core;

/// <summary>Adaptive polling scheduler for async jobs.</summary>
public static class PollingScheduler
{
    public static async Task<T> PollAsync<T>(
        Func<Task<T>> fetchStatus,
        Func<T, bool> isTerminal,
        Func<T, string> getStatus,
        string jobId,
        string product,
        int pollIntervalMs = 1000,
        int? timeoutMs = null,
        Action<T>? onProgress = null,
        CancellationToken ct = default)
    {
        var startedAt = Environment.TickCount64;
        int pollCount = 0;

        while (true)
        {
            ct.ThrowIfCancellationRequested();
            var status = await fetchStatus();
            pollCount++;

            onProgress?.Invoke(status);

            if (isTerminal(status))
            {
                if (getStatus(status) == "failed")
                    throw new JobFailedException(jobId, product, $"Job {jobId} reached failed status.");
                return status;
            }

            if (timeoutMs.HasValue && (Environment.TickCount64 - startedAt) >= timeoutMs.Value)
                throw new ZiviolaTimeoutException($"Job {jobId} timed out after {timeoutMs} ms.");

            int delay = ComputeDelay(pollCount, pollIntervalMs);
            await Task.Delay(delay, ct);
        }
    }

    private static int ComputeDelay(int pollCount, int baseMs) => pollCount switch
    {
        <= 5 => baseMs,
        <= 15 => (int)(baseMs * 1.5),
        _ => Math.Min(baseMs * 2, 5000),
    };
}
