// Example 01 — Sync Extract
using Ziviola.Extract;
using Ziviola.Extract.Core.Exceptions;

using var ziviola = new ZiviolaExtract(); // reads ZIVIOLA_EXTRACT_API_KEY

try
{
    var result = await ziviola.ExtractAsync("document.pdf", outputFormat: "markdown");
    Console.WriteLine(result.ToText());
    await result.SaveToFileAsync("output.md");
}
catch (AuthenticationException ex)
{
    Console.Error.WriteLine($"Auth error: {ex.Message}");
}
catch (ZiviolaException ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
}
