// Example 02 — Async Extract
using Ziviola.Extract;
using Ziviola.Extract.Core.Exceptions;

using var ziviola = new ZiviolaExtract();

var job = await ziviola.CreateJobAsync(new { outputFormat = "markdown" });
job.AttachFile("document.pdf");
var handle = await job.StartAsync();
Console.WriteLine($"Job started: {handle.JobId}");

try
{
    var status = await handle.WaitAsync(
        timeoutMs: 120_000,
        onProgress: s => Console.WriteLine($"Status: {s?["status"]}"));

    var results = await handle.ResultsAsync();
    Console.WriteLine($"Content: {results?["text"]}");
}
catch (JobFailedException ex)
{
    Console.Error.WriteLine($"Job failed: {ex.ErrorMessage}");
}
catch (ZiviolaTimeoutException)
{
    Console.Error.WriteLine("Timed out");
}
