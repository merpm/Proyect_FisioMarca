namespace FisioMarca.Application.Features.Payments.DTOs;

public sealed class UploadPaymentProofResponseDto
{
    public string ProofFilePath { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}