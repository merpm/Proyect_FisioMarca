using FisioMarca.Application.Features.Appointments.DTOs;

namespace FisioMarca.Application.Features.Appointments.Interfaces;

public interface IAppointmentRepository
{
    Task<int?> GetPatientIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<int?> GetActiveCartIdAsync(
        int patientId,
        CancellationToken cancellationToken);

    Task<AppointmentCreatedResponseDto> CreateFromCartAsync(
        int cartId,
        int patientId,
        int physiotherapistId,
        DateTime startsAt,
        int createdByUserId,
        string? patientNotes,
        CancellationToken cancellationToken);
}