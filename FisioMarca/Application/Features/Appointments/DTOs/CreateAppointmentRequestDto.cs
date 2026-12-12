using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Appointments.DTOs;

public sealed class CreateAppointmentRequestDto
{
    [Range(1, int.MaxValue)]
    public int PhysiotherapistId { get; set; }

    public DateTime StartsAt { get; set; }

    [StringLength(1000)]
    public string? PatientNotes { get; set; }
}