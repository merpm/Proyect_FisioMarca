using FisioMarca.Application.Features.Agenda.DTOs;

namespace FisioMarca.Application.Features.Agenda.Interfaces;

public interface IAgendaRepository
{
    Task<int?> GetPhysiotherapistIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ScheduleListItemDto>> GetSchedulesAsync(
        int physiotherapistId,
        CancellationToken cancellationToken);

    Task<int> SaveScheduleAsync(
        int physiotherapistId,
        int? scheduleId,
        ScheduleSaveRequestDto request,
        CancellationToken cancellationToken);

    Task<int> BlockScheduleAsync(
        int physiotherapistId,
        int createdByUserId,
        ScheduleBlockRequestDto request,
        CancellationToken cancellationToken);

    Task<AgendaResponseDto> GetAgendaAsync(
        int physiotherapistId,
        AgendaQueryDto query,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AvailableSlotDto>> GetAvailableSlotsAsync(
        AvailabilityQueryDto query,
        CancellationToken cancellationToken);
}