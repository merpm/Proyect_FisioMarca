
using FisioMarca.Application.Features.Auth.DTOs;

namespace FisioMarca.Application.Features.Auth.Interfaces;

public interface IAuthRepository
{
    Task<AuthUserCredentialDto?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken);

    Task<AuthUserCredentialDto?> GetByIdAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<bool> UpdatePasswordAsync(
        int userId,
        string passwordHash,
        CancellationToken cancellationToken);

    Task<RegisterPatientResponseDto?> RegisterPatientAsync(
        RegisterPatientRequestDto request,
        string passwordHash,
        CancellationToken cancellationToken);
}
