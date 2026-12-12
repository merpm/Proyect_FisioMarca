
using System.IdentityModel.Tokens.Jwt;
using FisioMarca.Application.Features.Agenda.DTOs;
using FisioMarca.Application.Features.Agenda.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1")]
public sealed class AgendaController : ControllerBase
{
    private readonly IAgendaService _agendaService;

    public AgendaController(IAgendaService agendaService)
    {
        _agendaService = agendaService;
    }

    // =====================================================
    // ADMIN: CONSULTAR HORARIOS DE UN PROFESIONAL
    // =====================================================

    [Authorize(Roles = "ADMIN", Policy = "PasswordChanged")]
    [HttpGet("admin/physiotherapists/{physiotherapistId:int}/schedules")]
    public async Task<IActionResult> GetSchedulesByAdmin(
        int physiotherapistId,
        CancellationToken cancellationToken)
    {
        var schedules = await _agendaService.GetSchedulesAsync(
            physiotherapistId,
            cancellationToken);

        return Ok(schedules);
    }

    // =====================================================
    // ADMIN: REGISTRAR HORARIO
    // =====================================================

    [Authorize(Roles = "ADMIN", Policy = "PasswordChanged")]
    [HttpPost("admin/physiotherapists/{physiotherapistId:int}/schedules")]
    public async Task<IActionResult> CreateScheduleByAdmin(
        int physiotherapistId,
        [FromBody] ScheduleSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        var scheduleId = await _agendaService.SaveScheduleAsync(
            physiotherapistId,
            null,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new
        {
            scheduleId,
            physiotherapistId,
            message = "Horario registrado correctamente."
        });
    }

    // =====================================================
    // ADMIN: ACTUALIZAR HORARIO
    // =====================================================

    [Authorize(Roles = "ADMIN", Policy = "PasswordChanged")]
    [HttpPut("admin/physiotherapists/{physiotherapistId:int}/schedules/{scheduleId:int}")]
    public async Task<IActionResult> UpdateScheduleByAdmin(
        int physiotherapistId,
        int scheduleId,
        [FromBody] ScheduleSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        var updatedScheduleId = await _agendaService.SaveScheduleAsync(
            physiotherapistId,
            scheduleId,
            request,
            cancellationToken);

        return Ok(new
        {
            scheduleId = updatedScheduleId,
            message = "Horario actualizado correctamente."
        });
    }

    // =====================================================
    // ADMIN: REGISTRAR BLOQUEO
    // =====================================================

    [Authorize(Roles = "ADMIN", Policy = "PasswordChanged")]
    [HttpPost("admin/physiotherapists/{physiotherapistId:int}/schedule-blocks")]
    public async Task<IActionResult> CreateBlockByAdmin(
        int physiotherapistId,
        [FromBody] ScheduleBlockRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        var blockedScheduleId = await _agendaService.BlockScheduleAsync(
            physiotherapistId,
            userId.Value,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new
        {
            blockedScheduleId,
            physiotherapistId,
            message = "Bloqueo de agenda registrado correctamente."
        });
    }

    // =====================================================
    // ADMIN: CONSULTAR AGENDA
    // =====================================================

    [Authorize(Roles = "ADMIN", Policy = "PasswordChanged")]
    [HttpGet("admin/physiotherapists/{physiotherapistId:int}/agenda")]
    public async Task<IActionResult> GetAgendaByAdmin(
        int physiotherapistId,
        [FromQuery] AgendaQueryDto query,
        CancellationToken cancellationToken)
    {
        var agenda = await _agendaService.GetAgendaAsync(
            physiotherapistId,
            query,
            cancellationToken);

        return Ok(agenda);
    }

    // =====================================================
    // FISIOTERAPEUTA: CONSULTAR SUS HORARIOS
    // =====================================================

    [Authorize(Roles = "PHYSIOTHERAPIST", Policy = "PasswordChanged")]
    [HttpGet("physiotherapists/me/schedules")]
    public async Task<IActionResult> GetMySchedules(
        CancellationToken cancellationToken)
    {
        var physiotherapistId =
            await GetCurrentPhysiotherapistIdAsync(cancellationToken);

        if (physiotherapistId is null)
        {
            return NotFound(new
            {
                message = "No existe un perfil de fisioterapeuta asociado."
            });
        }

        var schedules = await _agendaService.GetSchedulesAsync(
            physiotherapistId.Value,
            cancellationToken);

        return Ok(schedules);
    }

    // =====================================================
    // FISIOTERAPEUTA: REGISTRAR HORARIO PROPIO
    // =====================================================

    [Authorize(Roles = "PHYSIOTHERAPIST", Policy = "PasswordChanged")]
    [HttpPost("physiotherapists/me/schedules")]
    public async Task<IActionResult> CreateMySchedule(
        [FromBody] ScheduleSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        var physiotherapistId =
            await GetCurrentPhysiotherapistIdAsync(cancellationToken);

        if (physiotherapistId is null)
        {
            return NotFound(new
            {
                message = "No existe un perfil de fisioterapeuta asociado."
            });
        }

        var scheduleId = await _agendaService.SaveScheduleAsync(
            physiotherapistId.Value,
            null,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new
        {
            scheduleId,
            message = "Horario registrado correctamente."
        });
    }

    // =====================================================
    // FISIOTERAPEUTA: ACTUALIZAR HORARIO PROPIO
    // =====================================================

    [Authorize(Roles = "PHYSIOTHERAPIST", Policy = "PasswordChanged")]
    [HttpPut("physiotherapists/me/schedules/{scheduleId:int}")]
    public async Task<IActionResult> UpdateMySchedule(
        int scheduleId,
        [FromBody] ScheduleSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        var physiotherapistId =
            await GetCurrentPhysiotherapistIdAsync(cancellationToken);

        if (physiotherapistId is null)
        {
            return NotFound(new
            {
                message = "No existe un perfil de fisioterapeuta asociado."
            });
        }

        var updatedScheduleId = await _agendaService.SaveScheduleAsync(
            physiotherapistId.Value,
            scheduleId,
            request,
            cancellationToken);

        return Ok(new
        {
            scheduleId = updatedScheduleId,
            message = "Horario actualizado correctamente."
        });
    }

    // =====================================================
    // FISIOTERAPEUTA: BLOQUEAR SU AGENDA
    // =====================================================

    [Authorize(Roles = "PHYSIOTHERAPIST", Policy = "PasswordChanged")]
    [HttpPost("physiotherapists/me/schedule-blocks")]
    public async Task<IActionResult> CreateMyBlock(
        [FromBody] ScheduleBlockRequestDto request,
        CancellationToken cancellationToken)
    {
        var physiotherapistId =
            await GetCurrentPhysiotherapistIdAsync(cancellationToken);

        var userId = GetCurrentUserId();

        if (physiotherapistId is null || userId is null)
        {
            return NotFound(new
            {
                message = "No se pudo identificar al fisioterapeuta."
            });
        }

        var blockedScheduleId = await _agendaService.BlockScheduleAsync(
            physiotherapistId.Value,
            userId.Value,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new
        {
            blockedScheduleId,
            message = "Bloqueo de agenda registrado correctamente."
        });
    }

    // =====================================================
    // FISIOTERAPEUTA: CONSULTAR SU AGENDA
    // =====================================================

    [Authorize(Roles = "PHYSIOTHERAPIST", Policy = "PasswordChanged")]
    [HttpGet("physiotherapists/me/agenda")]
    public async Task<IActionResult> GetMyAgenda(
        [FromQuery] AgendaQueryDto query,
        CancellationToken cancellationToken)
    {
        var physiotherapistId =
            await GetCurrentPhysiotherapistIdAsync(cancellationToken);

        if (physiotherapistId is null)
        {
            return NotFound(new
            {
                message = "No existe un perfil de fisioterapeuta asociado."
            });
        }

        var agenda = await _agendaService.GetAgendaAsync(
            physiotherapistId.Value,
            query,
            cancellationToken);

        return Ok(agenda);
    }

    // =====================================================
    // DISPONIBILIDAD: CONSULTA DE HORARIOS LIBRES
    // =====================================================

    [AllowAnonymous]
    [HttpGet("availability/slots")]
    public async Task<IActionResult> GetAvailableSlots(
        [FromQuery] AvailabilityQueryDto query,
        CancellationToken cancellationToken)
    {
        var slots = await _agendaService.GetAvailableSlotsAsync(
            query,
            cancellationToken);

        return Ok(slots);
    }

    // =====================================================
    // HELPERS DE IDENTIDAD JWT
    // =====================================================

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        return int.TryParse(userIdClaim, out var userId)
            ? userId
            : null;
    }

    private Task<int?> GetCurrentPhysiotherapistIdAsync(
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Task.FromResult<int?>(null);
        }

        return _agendaService.GetPhysiotherapistIdByUserIdAsync(
            userId.Value,
            cancellationToken);
    }
}
