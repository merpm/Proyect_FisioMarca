
using FisioMarca.Application.Features.Physiotherapists.DTOs;
using FisioMarca.Application.Features.Physiotherapists.Interfaces;
using FisioMarca.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/admin/physiotherapists")]
[Authorize(
    Roles = "ADMIN",
    Policy = "PasswordChanged")]
public sealed class PhysiotherapistsController : ControllerBase
{
    private readonly IPhysiotherapistService _service;

    public PhysiotherapistsController(
        IPhysiotherapistService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene las especialidades activas disponibles.
    /// </summary>
    [HttpGet("specialties")]
    [ProducesResponseType(
        typeof(IReadOnlyList<SpecialtyOptionDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSpecialties(
        CancellationToken cancellationToken)
    {
        var specialties = await _service.GetActiveSpecialtiesAsync(
            cancellationToken);

        return Ok(specialties);
    }

    /// <summary>
    /// Registra un fisioterapeuta y asigna sus especialidades.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(RegisterPhysiotherapistResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterPhysiotherapistRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _service.RegisterAsync(
                request,
                cancellationToken);

            if (response is null)
            {
                return Conflict(new
                {
                    message = "El correo o numero de colegiatura ya se encuentra registrado."
                });
            }

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (BusinessRuleException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    /// <summary>
    /// Habilita o deshabilita a un fisioterapeuta para recibir reservas.
    /// </summary>
    [HttpPatch("{physiotherapistId:int}/bookable")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetBookable(
        int physiotherapistId,
        [FromBody] SetPhysiotherapistBookableRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _service.SetBookableAsync(
                physiotherapistId,
                request.IsBookable,
                cancellationToken);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "No existe el fisioterapeuta solicitado."
                });
            }

            return Ok(new
            {
                physiotherapistId,
                isBookable = request.IsBookable,
                message = request.IsBookable
                    ? "Fisioterapeuta habilitado para recibir reservas."
                    : "Fisioterapeuta deshabilitado para recibir reservas."
            });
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
