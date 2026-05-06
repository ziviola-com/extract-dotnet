# Ziviola.Extract (.NET)

Official .NET SDK for the [Ziviola](https://ziviola.com) Extract API — extract text and structured data from documents.

## Requirements

- .NET 8+

## Installation

```bash
dotnet add package Ziviola.Extract
```

## Quick Start

```csharp
using Ziviola.Extract;

using var ziviola = new ZiviolaExtract(); // reads ZIVIOLA_EXTRACT_API_KEY

var result = await ziviola.ExtractAsync("document.pdf", outputFormat: "markdown");
Console.WriteLine(result.ToText());
await result.SaveToFileAsync("output.md");
```

## Async Jobs

```csharp
var job = await ziviola.CreateJobAsync();
job.AttachFile("document.pdf");
var handle = await job.StartAsync();
var status = await handle.WaitAsync();
```

## Environment Variables

| Variable | Description |
|---|---|
| `ZIVIOLA_EXTRACT_API_KEY` | Your Ziviola API key |

## License

MIT
