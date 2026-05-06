namespace Ziviola.Extract;

/// <summary>Result of a synchronous extraction. Holds the extracted content bytes.</summary>
public sealed class ExtractResult
{
    private readonly byte[] _bytes;

    internal ExtractResult(byte[] bytes, string filename, string contentType)
    {
        _bytes = bytes;
        Filename = filename;
        ContentType = contentType;
        ContentLength = bytes.Length;
    }

    public string Filename { get; }
    public string ContentType { get; }
    public long ContentLength { get; }

    public string ToText() => System.Text.Encoding.UTF8.GetString(_bytes);
    public T? ToJson<T>() => System.Text.Json.JsonSerializer.Deserialize<T>(ToText());
    public byte[] ToByteArray() => _bytes;
    public Stream ToStream() => new MemoryStream(_bytes, writable: false);

    public async Task SaveToFileAsync(string path, CancellationToken ct = default)
    {
        await File.WriteAllBytesAsync(path, _bytes, ct);
    }

    internal static async Task<ExtractResult> FromResponseAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "text/markdown";
        string filename = contentType.Contains("json") ? "output.json" : "output.md";
        if (response.Content.Headers.ContentDisposition?.FileNameStar is { } fn)
            filename = fn;
        else if (response.Content.Headers.ContentDisposition?.FileName is { } fn2)
            filename = fn2.Trim('"');
        return new ExtractResult(bytes, filename, contentType);
    }
}
