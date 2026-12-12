namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class PaymentMethodResponseDto
{
    public byte PaymentMethodId { get; set; }
    public string MethodCode { get; set; } = string.Empty;
    public string MethodName { get; set; } = string.Empty;
    public bool RequiresProof { get; set; }
}