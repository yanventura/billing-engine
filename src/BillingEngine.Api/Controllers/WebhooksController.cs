using System.Text;
using System.Text.Json;
using BillingEngine.Api.Security;
using BillingEngine.Application.DTOs;
using BillingEngine.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BillingEngine.Api.Controllers;

[ApiController]
[Route("api/v1/webhooks")]
public sealed class WebhooksController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HmacSignatureValidator _signatureValidator;
    private readonly IWebhookService _webhookService;
    private readonly ILogger<WebhooksController> _logger;

    public WebhooksController(HmacSignatureValidator signatureValidator, IWebhookService webhookService, ILogger<WebhooksController> logger)
    {
        _signatureValidator = signatureValidator;
        _webhookService = webhookService;
        _logger = logger;
    }

    [HttpPost("payments")]
    [ProducesResponseType(typeof(WebhookProcessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReceivePayment(CancellationToken cancellationToken)
    {
        if (!Request.Headers.TryGetValue("X-Timestamp", out var timestamp) ||
            !Request.Headers.TryGetValue("X-Signature", out var signature))
        {
            _logger.LogWarning("Webhook rejected: missing X-Timestamp or X-Signature headers.");
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid Webhook Signature",
                Detail = "Missing required security headers."
            });
        }

        string rawBody;
        using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
        {
            rawBody = await reader.ReadToEndAsync(cancellationToken);
        }

        if (!_signatureValidator.IsValid(timestamp.ToString(), signature.ToString(), rawBody))
        {
            _logger.LogWarning("Webhook rejected: HMAC signature validation or timestamp drift check failed.");
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid Webhook Signature",
                Detail = "Signature verification failed or request timestamp is outside the allowed window."
            });
        }

        var payload = JsonSerializer.Deserialize<PaymentWebhookPayload>(rawBody, JsonOptions);
        if (payload is null || string.IsNullOrWhiteSpace(payload.EventId) || string.IsNullOrWhiteSpace(payload.ExternalReference))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid Payload",
                Detail = "Webhook payload is malformed or missing required fields."
            });
        }

        var result = await _webhookService.ProcessPaymentAsync(payload, rawBody, cancellationToken);
        return Ok(result);
    }
}