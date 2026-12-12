using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class AvailabilityQueryDto
{
    [Range(1, int.MaxValue)]
    public int PhysiotherapistId { get; set; }

    public DateOnly AppointmentDate { get; set; }

    [Range(5, 480)]
    public short DurationMinutes { get; set; }
}