using AIA.ClaimPayment.H2H.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AIA.ClaimPayment.H2H.Api.Controllers;

[ApiController]
[Route("api/matched-reports")]
[Authorize]
public class MatchedReportsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        // Placeholder - in production this would query the repository
        var reports = new List<MatchedReportDto>();
        return Ok(reports);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return NotFound(new { message = "Matched report not found." });
    }
}