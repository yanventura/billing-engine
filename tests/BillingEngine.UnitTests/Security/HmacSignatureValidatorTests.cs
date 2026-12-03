using System.Security.Cryptography;
using System.Text;
using BillingEngine.Api.Security;
using Microsoft.Extensions.Configuration;

namespace BillingEngine.UnitTests.Security;

/// <summary>
/// Validates HMAC-SHA256 signature verification and replay attack timestamp protection.
/// </summary>
public sealed class HmacSignatureValidatorTests
{
    private const string TestSecret = "unit-test-hmac-secret-key";
    private readonly HmacSignatureValidator _validator;

    public HmacSignatureValidatorTests()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
                                                {
                                                    ["Webhook:Secret"] = TestSecret
                                                })
                                                .Build();

        _validator = new HmacSignatureValidator(config);
    }

    [Fact]
    public void IsValid_WhenSignatureAndTimestampAreValid_ShouldReturnTrue()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var body = "{\"eventId\":\"evt_1\"}";
        var signature = ComputeHmac(timestamp, body, TestSecret);

        var isValid = _validator.IsValid(timestamp, signature, body);

        Assert.True(isValid);
    }

    [Fact]
    public void IsValid_WhenBodyIsTampered_ShouldReturnFalse()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var originalBody = "{\"amountCents\":15000}";
        var tamperedBody = "{\"amountCents\":100}";
        var signature = ComputeHmac(timestamp, originalBody, TestSecret);

        var isValid = _validator.IsValid(timestamp, signature, tamperedBody);

        Assert.False(isValid);
    }

    [Fact]
    public void IsValid_WhenTimestampIsOlderThanFiveMinutes_ShouldReturnFalse()
    {
        var expiredTimestamp = DateTimeOffset.UtcNow.AddMinutes(-10).ToUnixTimeSeconds().ToString();
        var body = "{\"eventId\":\"evt_replay\"}";
        var signature = ComputeHmac(expiredTimestamp, body, TestSecret);

        var isValid = _validator.IsValid(expiredTimestamp, signature, body);

        Assert.False(isValid);
    }

    private static string ComputeHmac(string timestamp, string body, string secret)
    {
        var payload = $"{timestamp}.{body}";
        var hash = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}