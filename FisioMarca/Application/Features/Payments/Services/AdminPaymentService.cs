using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;

namespace FisioMarca.Application.Features.Payments.Services;

public sealed class AdminPaymentService : IAdminPaymentService
{
    private readonly IAdminPaymentRepository _repository;
    private readonly IPaymentProofStorage _proofStorage;

    public AdminPaymentService(
        IAdminPaymentRepository repository,
        IPaymentProofStorage proofStorage)
    {
        _repository = repository;
        _proofStorage = proofStorage;
    }

    public async Task<IReadOnlyList<AdminPaymentResponseDto>>
        GetPendingPaymentsAsync(CancellationToken cancellationToken)
    {
        return await _repository.GetPendingPaymentsAsync(
            cancellationToken);
    }

    public async Task<StoredPaymentProof?> GetProofAsync(
        int paymentId,
        CancellationToken cancellationToken)
    {
        if (paymentId <= 0)
        {
            return null;
        }

        var path = await _repository.GetPendingProofPathAsync(
            paymentId,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        return await _proofStorage.OpenReadAsync(
            path,
            cancellationToken);
    }

    public async Task<AdminPaymentActionResponseDto> ApproveAsync(
        int paymentId,
        int adminUserId,
        CancellationToken cancellationToken)
    {
        ValidateIds(paymentId, adminUserId);

        return await _repository.ApproveAsync(
            paymentId,
            adminUserId,
            cancellationToken);
    }

    public async Task<AdminPaymentActionResponseDto> RejectAsync(
        int paymentId,
        int adminUserId,
        string reason,
        CancellationToken cancellationToken)
    {
        ValidateIds(paymentId, adminUserId);

        if (string.IsNullOrWhiteSpace(reason) ||
            reason.Trim().Length < 5 ||
            reason.Trim().Length > 500)
        {
            throw new ArgumentException(
                "El motivo de rechazo debe tener entre 5 y 500 caracteres.");
        }

        return await _repository.RejectAsync(
            paymentId,
            adminUserId,
            reason.Trim(),
            cancellationToken);
    }

    private static void ValidateIds(int paymentId, int adminUserId)
    {
        if (paymentId <= 0 || adminUserId <= 0)
        {
            throw new ArgumentException(
                "Los identificadores proporcionados no son válidos.");
        }
    }
}