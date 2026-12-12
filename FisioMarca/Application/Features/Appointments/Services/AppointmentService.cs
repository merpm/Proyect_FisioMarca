
using FisioMarca.Application.Features.Appointments.DTOs;
using FisioMarca.Application.Features.Appointments.Interfaces;
using FisioMarca.Domain.Exceptions;

namespace FisioMarca.Application.Features.Appointments.Services;

public sealed class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repository;

    public AppointmentService(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<AppointmentCreatedResponseDto> CreateAsync(
        int userId,
        CreateAppointmentRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (userId <= 0)
        {
            throw new BusinessRuleException(
                "No se pudo identificar al paciente.");
        }

        if (request.PhysiotherapistId <= 0)
        {
            throw new BusinessRuleException(
                "Debe seleccionar un fisioterapeuta valido.");
        }

        if (request.StartsAt == default)
        {
            throw new BusinessRuleException(
                "Debe seleccionar una fecha y hora.");
        }

        var patientId = await _repository.GetPatientIdByUserIdAsync(
            userId,
            cancellationToken);

        if (patientId is null)
        {
            throw new BusinessRuleException(
                "No existe un perfil de paciente asociado.");
        }

        var cartId = await _repository.GetActiveCartIdAsync(
            patientId.Value,
            cancellationToken);

        if (cartId is null)
        {
            throw new BusinessRuleException(
                "No tienes un carrito activo. Agrega primero un servicio.");
        }

        var normalizedNotes = string.IsNullOrWhiteSpace(request.PatientNotes)
            ? null
            : request.PatientNotes.Trim();

        return await _repository.CreateFromCartAsync(
            cartId.Value,
            patientId.Value,
            request.PhysiotherapistId,
            request.StartsAt,
            userId,
            normalizedNotes,
            cancellationToken);
    }
}
