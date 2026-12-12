namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class AdminPaymentResponseDto
{
    public int PaymentId { get; set; }
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string MethodCode { get; set; } = string.Empty;
    public string MethodName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? PaymentReference { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool HasProof { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
}