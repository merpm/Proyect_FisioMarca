using FisioMarca.Application.Features.Payments.DTOs;

namespace FisioMarca.Application.Features.Payments.Interfaces;

public interface IPaymentRepository
{
    Task<int?> GetPatientIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentMethodResponseDto>>
        GetActivePaymentMethodsAsync(CancellationToken cancellationToken);

    Task<PaymentMethodResponseDto?> GetActivePaymentMethodAsync(
        byte paymentMethodId,
        CancellationToken cancellationToken);

    Task<decimal?> GetPendingAppointmentAmountAsync(
        int appointmentId,
        int patientId,
        CancellationToken cancellationToken);

    Task<PaymentRegisteredResponseDto> RegisterPaymentAsync(
        int appointmentId,
        int patientId,
        byte paymentMethodId,
        decimal amount,
        string? paymentReference,
        string? proofFilePath,
        CancellationToken cancellationToken);
}