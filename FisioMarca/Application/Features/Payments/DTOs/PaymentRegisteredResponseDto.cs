namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class PaymentRegisteredResponseDto
{
    public int PaymentId { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}