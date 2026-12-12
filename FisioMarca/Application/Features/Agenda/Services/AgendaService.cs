
using FisioMarca.Application.Features.Agenda.DTOs;
using FisioMarca.Application.Features.Agenda.Interfaces;
using FisioMarca.Domain.Exceptions;

namespace FisioMarca.Application.Features.Agenda.Services;

public sealed class AgendaService : IAgendaService
{
    private readonly IAgendaRepository _repository;

    public AgendaService(IAgendaRepository repository)
    {
        _repository = repository;
    }

    public Task<int?> GetPhysiotherapistIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return _repository.GetPhysiotherapistIdByUserIdAsync(
            userId,
            cancellationToken);
    }

    public async Task<IReadOnlyList<ScheduleListItemDto>> GetSchedulesAsync(
        int physiotherapistId,
        CancellationToken cancellationToken)
    {
        ValidatePhysiotherapistId(physiotherapistId);

        return await _repository.GetSchedulesAsync(
            physiotherapistId,
            cancellationToken);
    }

    public async Task<int> SaveScheduleAsync(
        int physiotherapistId,
        int? scheduleId,
        ScheduleSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidatePhysiotherapistId(physiotherapistId);

        if (request.DayOfWeek is < 1 or > 7)
        {
            throw new BusinessRuleException(
                "El dia de la semana debe estar entre 1 y 7.");
        }

        if (request.StartTime >= request.EndTime)
        {
            throw new BusinessRuleException(
                "La hora inicial debe ser anterior a la hora final.");
        }

        if (request.EffectiveFrom == default)
        {
            throw new BusinessRuleException(
                "La fecha inicial de vigencia es obligatoria.");
        }

        if (request.EffectiveTo.HasValue &&
            request.EffectiveTo.Value < request.EffectiveFrom)
        {
            throw new BusinessRuleException(
                "El rango de vigencia no es valido.");
        }

        if (scheduleId.HasValue && scheduleId.Value <= 0)
        {
            throw new BusinessRuleException(
                "El identificador del horario no es valido.");
        }

        return await _repository.SaveScheduleAsync(
            physiotherapistId,
            scheduleId,
            request,
            cancellationToken);
    }

    public async Task<int> BlockScheduleAsync(
        int physiotherapistId,
        int createdByUserId,
        ScheduleBlockRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidatePhysiotherapistId(physiotherapistId);

        if (createdByUserId <= 0)
        {
            throw new BusinessRuleException(
                "No se pudo identificar al usuario que registra el bloqueo.");
        }

        if (request.StartsAt == default ||
            request.EndsAt <= request.StartsAt)
        {
            throw new BusinessRuleException(
                "El rango del bloqueo no es valido.");
        }

        var normalizedRequest = new ScheduleBlockRequestDto
        {
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            BlockReason = string.IsNullOrWhiteSpace(request.BlockReason)
                ? null
                : request.BlockReason.Trim()
        };

        return await _repository.BlockScheduleAsync(
            physiotherapistId,
            createdByUserId,
            normalizedRequest,
            cancellationToken);
    }

    public async Task<AgendaResponseDto> GetAgendaAsync(
        int physiotherapistId,
        AgendaQueryDto query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        ValidatePhysiotherapistId(physiotherapistId);

        if (query.DateTo < query.DateFrom)
        {
            throw new BusinessRuleException(
                "El rango de fechas de la agenda no es valido.");
        }

        if (query.DateTo.DayNumber - query.DateFrom.DayNumber > 366)
        {
            throw new BusinessRuleException(
                "El rango de consulta no puede superar 367 dias.");
        }

        query.AppointmentStatus =
            string.IsNullOrWhiteSpace(query.AppointmentStatus)
                ? null
                : query.AppointmentStatus.Trim().ToUpperInvariant();

        return await _repository.GetAgendaAsync(
            physiotherapistId,
            query,
            cancellationToken);
    }

    public async Task<IReadOnlyList<AvailableSlotDto>> GetAvailableSlotsAsync(
        AvailabilityQueryDto query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        ValidatePhysiotherapistId(query.PhysiotherapistId);

        if (query.AppointmentDate == default)
        {
            throw new BusinessRuleException(
                "La fecha de consulta es obligatoria.");
        }

        if (query.DurationMinutes is < 5 or > 480)
        {
            throw new BusinessRuleException(
                "La duracion debe estar entre 5 y 480 minutos.");
        }

        return await _repository.GetAvailableSlotsAsync(
            query,
            cancellationToken);
    }

    private static void ValidatePhysiotherapistId(int physiotherapistId)
    {
        if (physiotherapistId <= 0)
        {
            throw new BusinessRuleException(
                "El identificador del fisioterapeuta no es valido.");
        }
    }
}
