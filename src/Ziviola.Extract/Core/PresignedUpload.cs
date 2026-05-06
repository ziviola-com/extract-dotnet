using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Ziviola.Extract.Core.Exceptions;

namespace Ziviola.Extract.Core;

/// <summary>Presigned upload choreography for file inputs.</summary>
public static class PresignedUpload
{
    public static async Task<string> UploadAsync(
        ZiviolaTransport transport,
        string jobEndpoint,
        object inputPayload,
        byte[] fileBytes,
        string contentType,
        string responseField = "inputId",
        CancellationToken ct = default)
    {
        var inputResponse = await transport.RequestAsync(
            HttpMethod.Post, jobEndpoint,
            JsonContent.Create(inputPayload), ct);

        var inputId = inputResponse?[responseField]?.GetValue<string>()
            ?? inputResponse?["id"]?.GetValue<string>()
            ?? inputResponse?["inputId"]?.GetValue<string>()
            ?? throw new ZiviolaException("No inputId in presigned upload response.");

        var uploadUrl = inputResponse?["uploadUrl"]?.GetValue<string>()
            ?? throw new ZiviolaException("No uploadUrl in presigned upload response.");

        var requiredHeaders = inputResponse?["requiredHeaders"]?.AsObject();

        await PutFileAsync(uploadUrl, fileBytes, contentType, requiredHeaders, ct);
        return inputId;
    }

    private static async Task PutFileAsync(
        string url, byte[] data, string contentType,
        JsonObject? extraHeaders, CancellationToken ct, bool retry = true)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
        using var content = new ByteArrayContent(data);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        if (extraHeaders != null)
        {
            foreach (var kv in extraHeaders)
                client.DefaultRequestHeaders.TryAddWithoutValidation(kv.Key, kv.Value?.GetValue<string>());
        }
        try
        {
            var resp = await client.PutAsync(url, content, ct);
            resp.EnsureSuccessStatusCode();
        }
        catch when (retry)
        {
            using var content2 = new ByteArrayContent(data);
            content2.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
            var resp2 = await client.PutAsync(url, content2, ct);
            resp2.EnsureSuccessStatusCode();
        }
    }
}
