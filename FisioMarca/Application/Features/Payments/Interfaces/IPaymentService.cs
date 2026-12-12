using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;

namespace FisioMarca.Application.Features.Payments.Services;

public interface IPaymentService
{
    Task<IReadOnlyList<PaymentMethodResponseDto>>
        GetActivePaymentMethodsAsync(CancellationToken cancellationToken);

    Task<UploadPaymentProofResponseDto> UploadProofAsync(
        int userId,
        Stream content,
        string fileName,
        long fileLength,
        CancellationToken cancellationToken);

    Task<PaymentRegisteredResponseDto> RegisterPaymentAsync(
        int userId,
        RegisterPaymentRequestDto request,
        CancellationToken cancellationToken);
}