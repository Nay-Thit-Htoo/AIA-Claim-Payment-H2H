using AIA.ClaimPayment.H2H.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AIA.ClaimPayment.H2H.Api.Controllers;

[ApiController]
[Route("api/failed-alerts")]
[Authorize]
public class FailedAlertsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        var alerts = new List<FailedAlertDto>();
        return Ok(alerts);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return NotFound(new { message = "Failed alert not found." });
    }
}