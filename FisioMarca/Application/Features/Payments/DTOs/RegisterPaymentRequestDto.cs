using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class RegisterPaymentRequestDto
{
    [Range(1, int.MaxValue)]
    public int AppointmentId { get; set; }

    [Range(1, byte.MaxValue)]
    public byte PaymentMethodId { get; set; }

    [MaxLength(120)]
    public string? PaymentReference { get; set; }

    [MaxLength(500)]
    public string? ProofFilePath { get; set; }
}