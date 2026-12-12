using FisioMarca.Application.Features.Appointments.DTOs;

namespace FisioMarca.Application.Features.Appointments.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentCreatedResponseDto> CreateAsync(
        int userId,
        CreateAppointmentRequestDto request,
        CancellationToken cancellationToken);
}