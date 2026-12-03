using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Application.Validators;
using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AIA.ClaimPayment.H2H.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequestDto> _validator;

    public AuthController(IAuthService authService, IValidator<LoginRequestDto> validator)
    {
        _authService = authService;
        _validator = validator;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                traceId = HttpContext.TraceIdentifier,
                statusCode = 400,
                message = "Validation failed",
                errors = validationResult.Errors.Select(e => e.ErrorMessage)
            });
        }

        try
        {
            var token = await _authService.AuthenticateAsync(request.Username, request.Password);
            return Ok(token);
        }
        catch (UnauthorizedException ex)
        {
            return Unauthorized(new
            {
                traceId = HttpContext.TraceIdentifier,
                statusCode = 401,
                message = ex.Message,
                errorCode = ex.ErrorCode
            });
        }
    }
}