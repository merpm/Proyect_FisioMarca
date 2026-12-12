namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class AvailableSlotDto
{
    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }
}