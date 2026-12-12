namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class AgendaBlockDto
{
    public int BlockedScheduleId { get; set; }

    public int PhysiotherapistId { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string? BlockReason { get; set; }
}