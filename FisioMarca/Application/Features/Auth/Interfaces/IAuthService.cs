using FisioMarca.Application.Features.Auth.DTOs;

namespace FisioMarca.Application.Features.Auth.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken);

    Task<RegisterPatientResponseDto?> RegisterPatientAsync(
        RegisterPatientRequestDto request,
        CancellationToken cancellationToken);

    Task<LoginResponseDto?> ChangePasswordAsync(
        int userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken);
}