using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Enums;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AIA.ClaimPayment.H2H.Api.Controllers;

[ApiController]
[Route("api/claimfiles")]
[Authorize]
public class ClaimFilesController : ControllerBase
{
    private readonly IClaimFileService _claimFileService;

    public ClaimFilesController(IClaimFileService claimFileService)
    {
        _claimFileService = claimFileService;
    }

    [HttpPost("upload-il")]
    public async Task<IActionResult> UploadIL(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded." });
        }

        using var stream = file.OpenReadStream();
        var result = await _claimFileService.ImportClaimAsync(stream, file.FileName, ClaimType.IL);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("upload-crm")]
    public async Task<IActionResult> UploadCRM(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded." });
        }

        using var stream = file.OpenReadStream();
        var result = await _claimFileService.ImportClaimAsync(stream, file.FileName, ClaimType.CRM);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpPost("upload-coast")]
    public async Task<IActionResult> UploadCOAST(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded." });
        }

        using var stream = file.OpenReadStream();
        var result = await _claimFileService.ImportClaimAsync(stream, file.FileName, ClaimType.COAST);

        if (!result.IsSuccess)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var claimFiles = await _claimFileService.GetAllClaimFilesAsync();
        return Ok(claimFiles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var claimFile = await _claimFileService.GetClaimFileAsync(id);
        if (claimFile == null)
        {
            return NotFound(new { message = "Claim file not found." });
        }

        return Ok(claimFile);
    }
}