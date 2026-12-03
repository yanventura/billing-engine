using System.Security.Cryptography;
using System.Text;

namespace BillingEngine.Api.Security;

/// <summary>
/// Validates HMAC-SHA256 webhook signatures and timestamp tolerance windows to prevent tampering and replay attacks.
/// </summary>
public sealed class HmacSignatureValidator
{
    private static readonly TimeSpan MaxTimestampDrift = TimeSpan.FromMinutes(5);
    private readonly byte[] _secretBytes;

    public HmacSignatureValidator(IConfiguration configuration)
    {
        var secret = configuration["Webhook:Secret"]
            ?? throw new InvalidOperationException("Configuration 'Webhook:Secret' was not found.");

        _secretBytes = Encoding.UTF8.GetBytes(secret);
    }

    public bool IsValid(string timestampHeader, string signatureHeader, string rawBody)
    {
        if (!long.TryParse(timestampHeader, out var unixTimestamp))
            return false;

        var requestTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
        var drift = (DateTimeOffset.UtcNow - requestTime).Duration();
        if (drift > MaxTimestampDrift)
            return false;

        var signedPayload = $"{timestampHeader}.{rawBody}";
        var computedHash = HMACSHA256.HashData(_secretBytes, Encoding.UTF8.GetBytes(signedPayload));

        byte[] providedHash;
        try
        {
            providedHash = Convert.FromHexString(signatureHeader.Trim());
        }
        catch (FormatException)
        {
            return false;
        }

        // Constant-time comparison mitigates cryptographic timing attacks.
        return CryptographicOperations.FixedTimeEquals(computedHash, providedHash);
    }
}