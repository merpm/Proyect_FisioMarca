namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class AgendaAppointmentDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public string PatientName { get; set; } = string.Empty;

    public int PhysiotherapistId { get; set; }

    public string AppointmentType { get; set; } = string.Empty;

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string AppointmentStatus { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime? HoldExpiresAt { get; set; }

    public byte RescheduleCount { get; set; }

    public byte RescheduleLimit { get; set; }

    public string? Services { get; set; }
}