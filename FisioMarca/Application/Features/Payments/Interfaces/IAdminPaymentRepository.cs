using FisioMarca.Application.Features.Payments.DTOs;

namespace FisioMarca.Application.Features.Payments.Interfaces;

public interface IAdminPaymentRepository
{
    Task<IReadOnlyList<AdminPaymentResponseDto>>
        GetPendingPaymentsAsync(CancellationToken cancellationToken);

    Task<string?> GetPendingProofPathAsync(
        int paymentId,
        CancellationToken cancellationToken);

    Task<AdminPaymentActionResponseDto> ApproveAsync(
        int paymentId,
        int validatedByUserId,
        CancellationToken cancellationToken);

    Task<AdminPaymentActionResponseDto> RejectAsync(
        int paymentId,
        int validatedByUserId,
        string reason,
        CancellationToken cancellationToken);
}