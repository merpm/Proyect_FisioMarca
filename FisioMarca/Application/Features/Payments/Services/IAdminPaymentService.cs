using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;

namespace FisioMarca.Application.Features.Payments.Interfaces;

public interface IAdminPaymentService
{
    Task<IReadOnlyList<AdminPaymentResponseDto>>
        GetPendingPaymentsAsync(CancellationToken cancellationToken);

    Task<StoredPaymentProof?> GetProofAsync(
        int paymentId,
        CancellationToken cancellationToken);

    Task<AdminPaymentActionResponseDto> ApproveAsync(
        int paymentId,
        int adminUserId,
        CancellationToken cancellationToken);

    Task<AdminPaymentActionResponseDto> RejectAsync(
        int paymentId,
        int adminUserId,
        string reason,
        CancellationToken cancellationToken);
}