namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class AdminPaymentActionResponseDto
{
    public int PaymentId { get; set; }
    public int? AppointmentId { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}