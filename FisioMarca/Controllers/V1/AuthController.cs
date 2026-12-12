
using System.IdentityModel.Tokens.Jwt;
using FisioMarca.Application.Features.Auth.DTOs;
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(
        typeof(RegisterPatientResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterPatientResponseDto>> Register(
        [FromBody] RegisterPatientRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.RegisterPatientAsync(
            request,
            cancellationToken);

        if (response is null)
        {
            return Conflict(new
            {
                message = "El correo o documento ya se encuentra registrado."
            });
        }

        return StatusCode(
            StatusCodes.Status201Created,
            response);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(
        typeof(LoginResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(
            request,
            cancellationToken);

        if (response is null)
        {
            return Unauthorized(new
            {
                message = "Credenciales incorrectas o cuenta inactiva."
            });
        }

        return Ok(response);
    }

    [Authorize]
    [HttpPost("change-password")]
    [ProducesResponseType(
        typeof(LoginResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> ChangePassword(
        [FromBody] ChangePasswordRequestDto request,
        CancellationToken cancellationToken)
    {
        // Obtener el identificador desde el JWT.
        var userIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al usuario autenticado."
            });
        }

        try
        {
            var response = await _authService.ChangePasswordAsync(
                userId,
                request,
                cancellationToken);

            if (response is null)
            {
                return Unauthorized(new
                {
                    message = "La contraseña actual es incorrecta o la cuenta no está activa."
                });
            }

            return Ok(response);
        }
        catch (BusinessRuleException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }
}
