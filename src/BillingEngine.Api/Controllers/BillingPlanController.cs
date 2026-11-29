using BillingEngine.Application.DTOs;
using BillingEngine.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace BillingEngine.Api.Controllers;

[ApiController]
[Route("api/v1/billing-plans")]
public sealed class BillingPlansController : ControllerBase
{
    private readonly IBillingPlanService _planService;

    public BillingPlansController(IBillingPlanService planService) => _planService = planService;

    [HttpPost]
    [ProducesResponseType(typeof(BillingPlanResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] CreateBillingPlanRequest request, CancellationToken cancellationToken)
    {
        var response = await _planService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BillingPlanResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await _planService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }
}