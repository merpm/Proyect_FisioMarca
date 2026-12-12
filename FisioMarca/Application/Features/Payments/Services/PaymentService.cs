using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;

namespace FisioMarca.Application.Features.Payments.Services;

public sealed class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;
    private readonly IPaymentProofStorage _proofStorage;

    public PaymentService(
        IPaymentRepository repository,
        IPaymentProofStorage proofStorage)
    {
        _repository = repository;
        _proofStorage = proofStorage;
    }

    public async Task<IReadOnlyList<PaymentMethodResponseDto>>
        GetActivePaymentMethodsAsync(CancellationToken cancellationToken)
    {
        return await _repository.GetActivePaymentMethodsAsync(
            cancellationToken);
    }

    public async Task<UploadPaymentProofResponseDto> UploadProofAsync(
        int userId,
        Stream content,
        string fileName,
        long fileLength,
        CancellationToken cancellationToken)
    {
        var patientId = await GetPatientIdAsync(
            userId,
            cancellationToken);

        var path = await _proofStorage.SaveAsync(
            patientId,
            content,
            fileName,
            fileLength,
            cancellationToken);

        return new UploadPaymentProofResponseDto
        {
            ProofFilePath = path,
            Message = "Comprobante almacenado correctamente."
        };
    }

    public async Task<PaymentRegisteredResponseDto> RegisterPaymentAsync(
        int userId,
        RegisterPaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var patientId = await GetPatientIdAsync(
            userId,
            cancellationToken);

        var appointmentAmount =
            await _repository.GetPendingAppointmentAmountAsync(
                request.AppointmentId,
                patientId,
                cancellationToken);

        if (appointmentAmount is null)
        {
            throw new InvalidOperationException(
                "La cita no existe, no pertenece al paciente "
                + "o ya no está pendiente de pago.");
        }

        var method = await _repository.GetActivePaymentMethodAsync(
            request.PaymentMethodId,
            cancellationToken);

        if (method is null)
        {
            throw new InvalidOperationException(
                "El método de pago no existe o está inactivo.");
        }

        if (method.MethodCode == "GATEWAY")
        {
            throw new InvalidOperationException(
                "La pasarela de pago todavía no está integrada.");
        }

        var proofPath = request.ProofFilePath?.Trim();

        if (method.RequiresProof)
        {
            if (string.IsNullOrWhiteSpace(proofPath))
            {
                throw new InvalidOperationException(
                    "Debes adjuntar el comprobante de pago.");
            }

            var exists = await _proofStorage.ExistsForPatientAsync(
                patientId,
                proofPath,
                cancellationToken);

            if (!exists)
            {
                throw new InvalidOperationException(
                    "El comprobante no existe o no pertenece al paciente.");
            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(proofPath))
            {
                throw new InvalidOperationException(
                    "Este método de pago no requiere comprobante.");
            }

            proofPath = null;
        }

        return await _repository.RegisterPaymentAsync(
            request.AppointmentId,
            patientId,
            request.PaymentMethodId,
            appointmentAmount.Value,
            request.PaymentReference?.Trim(),
            proofPath,
            cancellationToken);
    }

    private async Task<int> GetPatientIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var patientId = await _repository.GetPatientIdByUserIdAsync(
            userId,
            cancellationToken);

        if (patientId is null)
        {
            throw new InvalidOperationException(
                "El usuario autenticado no tiene un perfil de paciente.");
        }

        return patientId.Value;
    }
}