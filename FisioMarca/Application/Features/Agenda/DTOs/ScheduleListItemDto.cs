namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class ScheduleListItemDto
{
    public int ScheduleId { get; set; }

    public int PhysiotherapistId { get; set; }

    public byte DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public bool IsActive { get; set; }
}