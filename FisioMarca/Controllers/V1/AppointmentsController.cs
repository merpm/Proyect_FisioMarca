
using System.IdentityModel.Tokens.Jwt;
using FisioMarca.Application.Features.Appointments.DTOs;
using FisioMarca.Application.Features.Appointments.Interfaces;
using FisioMarca.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/appointments")]
[Authorize(Roles = "PATIENT", Policy = "PasswordChanged")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // =====================================================
    // CREAR RESERVA DESDE EL CARRITO
    // POST /api/v1/appointments
    // =====================================================

    [HttpPost]
    [ProducesResponseType(
        typeof(AppointmentCreatedResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateAppointmentRequestDto request,
        CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new
            {
                message = "No se pudo identificar al paciente autenticado."
            });
        }

        try
        {
            var response = await _appointmentService.CreateAsync(
                userId,
                request,
                cancellationToken);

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
        catch (SqlException exception)
            when (exception.Number is 51043 or 51044 or 51045)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
        catch (SqlException exception)
            when (exception.Number is
                510301 or 51030 or 51031 or 51032 or 510321 or
                51033 or 51034 or 51035 or 51036 or 51037 or
                51038 or 510381 or 51039 or 510391 or 510392 or
                51040 or 51041 or 51042)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }
}
