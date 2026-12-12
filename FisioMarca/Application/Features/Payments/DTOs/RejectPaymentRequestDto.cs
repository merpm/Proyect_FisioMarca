using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class RejectPaymentRequestDto
{
    [Required]
    [StringLength(500, MinimumLength = 5)]
    public string RejectionReason { get; set; } = string.Empty;
}