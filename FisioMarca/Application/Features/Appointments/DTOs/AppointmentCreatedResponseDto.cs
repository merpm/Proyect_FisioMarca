namespace FisioMarca.Application.Features.Appointments.DTOs;

public sealed class AppointmentCreatedResponseDto
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int PhysiotherapistId { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public int TotalDurationMinutes { get; set; }

    public decimal TotalAmount { get; set; }

    public string AppointmentStatus { get; set; }
        = "PENDING_PAYMENT";

    public DateTime PaymentHoldUntil { get; set; }

    public string Message { get; set; } = string.Empty;
}