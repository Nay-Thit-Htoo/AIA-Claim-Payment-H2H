using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AIA.ClaimPayment.H2H.Api.Controllers;

[ApiController]
[Route("api/matching")]
[Authorize]
public class MatchingController : ControllerBase
{
    private readonly IClaimMatchingService _matchingService;

    public MatchingController(IClaimMatchingService matchingService)
    {
        _matchingService = matchingService;
    }

    [HttpPost("run")]
    public async Task<IActionResult> RunMatching()
    {
        var result = await _matchingService.RunMatchingAsync();
        return Ok(new
        {
            traceId = HttpContext.TraceIdentifier,
            totalMatched = result.TotalMatched,
            totalFailed = result.TotalFailed,
            matches = result.Matches,
            failures = result.Failures
        });
    }

    [HttpPost("run-il-crm")]
    public async Task<IActionResult> RunILToCRM()
    {
        var result = await _matchingService.MatchILToCRMAsync();
        return Ok(new
        {
            traceId = HttpContext.TraceIdentifier,
            totalMatched = result.TotalMatched,
            totalFailed = result.TotalFailed,
            matches = result.Matches,
            failures = result.Failures
        });
    }

    [HttpPost("run-coast-crm")]
    public async Task<IActionResult> RunCOASTToCRM()
    {
        var result = await _matchingService.MatchCOASTToCRMAsync();
        return Ok(new
        {
            traceId = HttpContext.TraceIdentifier,
            totalMatched = result.TotalMatched,
            totalFailed = result.TotalFailed,
            matches = result.Matches,
            failures = result.Failures
        });
    }
}