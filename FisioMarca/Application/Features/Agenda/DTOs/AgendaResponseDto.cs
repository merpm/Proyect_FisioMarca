namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class AgendaResponseDto
{
    public int PhysiotherapistId { get; set; }

    public DateOnly DateFrom { get; set; }

    public DateOnly DateTo { get; set; }

    public IReadOnlyList<ScheduleListItemDto> Schedules { get; set; }
        = [];

    public IReadOnlyList<AgendaBlockDto> Blocks { get; set; }
        = [];

    public IReadOnlyList<AgendaAppointmentDto> Appointments { get; set; }
        = [];
}