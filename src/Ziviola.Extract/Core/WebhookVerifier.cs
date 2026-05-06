using System.Security.Cryptography;
using System.Text;

namespace Ziviola.Extract.Core;

/// <summary>Webhook signature verification (HMAC-SHA256).</summary>
public static class WebhookVerifier
{
    /// <summary>
    /// Verify a Ziviola webhook signature.
    /// </summary>
    /// <param name="payload">Raw request body.</param>
    /// <param name="signature">Value of the ziviola-signature header (e.g. "t=&lt;ts&gt;,v1=&lt;hex&gt;").</param>
    /// <param name="secret">The webhook secret.</param>
    /// <param name="toleranceSeconds">Maximum age of the signature in seconds (default 300).</param>
    public static bool VerifyWebhookSignature(
        string payload, string signature, string secret, int toleranceSeconds = 300)
    {
        var parts = signature.Split(',')
            .Select(p => p.Split('=', 2))
            .Where(p => p.Length == 2)
            .ToDictionary(p => p[0], p => p[1]);

        if (!parts.TryGetValue("t", out var tsStr) || !parts.TryGetValue("v1", out var receivedHex))
            return false;

        if (!long.TryParse(tsStr, out var timestamp))
            return false;

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (Math.Abs(now - timestamp) > toleranceSeconds)
            return false;

        var signedPayload = $"{timestamp}.{payload}";
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var messageBytes = Encoding.UTF8.GetBytes(signedPayload);
        var expectedHex = Convert.ToHexString(
            HMACSHA256.HashData(keyBytes, messageBytes)).ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedHex),
            Encoding.UTF8.GetBytes(receivedHex));
    }
}
