
using FisioMarca.Application.Features.Auth.DTOs;
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Domain.Exceptions;

namespace FisioMarca.Application.Features.Auth.Services;

public sealed class AuthService : IAuthService
{
    private readonly IAuthRepository _repository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IAuthRepository repository,
        IPasswordHasherService passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await _repository.GetByEmailAsync(
            request.Email,
            cancellationToken);

        if (user is null || !user.IsActive || !user.RoleIsActive)
        {
            return null;
        }

        var validPassword = _passwordHasher.VerifyPassword(
            user.PasswordHash,
            request.Password);

        if (!validPassword)
        {
            return null;
        }

        return _jwtTokenService.GenerateToken(user);
    }

    public async Task<RegisterPatientResponseDto?> RegisterPatientAsync(
        RegisterPatientRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var normalizedRequest = new RegisterPatientRequestDto
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Password = request.Password,
            Phone = NormalizeOptionalValue(request.Phone),
            DocumentType = NormalizeOptionalValue(request.DocumentType)?
                .ToUpperInvariant(),
            DocumentNumber = NormalizeOptionalValue(request.DocumentNumber),
            DateOfBirth = request.DateOfBirth
        };

        var passwordHash = _passwordHasher.HashPassword(
            normalizedRequest.Password);

        return await _repository.RegisterPatientAsync(
            normalizedRequest,
            passwordHash,
            cancellationToken);
    }

    public async Task<LoginResponseDto?> ChangePasswordAsync(
        int userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await _repository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user is null || !user.IsActive || !user.RoleIsActive)
        {
            return null;
        }

        // Comprobar la contraseña actual.
        var currentPasswordValid = _passwordHasher.VerifyPassword(
            user.PasswordHash,
            request.CurrentPassword);

        if (!currentPasswordValid)
        {
            return null;
        }

        // Evitar reutilizar la misma contraseña.
        var samePassword = _passwordHasher.VerifyPassword(
            user.PasswordHash,
            request.NewPassword);

        if (samePassword)
        {
            throw new BusinessRuleException(
                "La nueva contraseña debe ser diferente de la actual.");
        }

        // Generar el nuevo hash.
        var newPasswordHash = _passwordHasher.HashPassword(
            request.NewPassword);

        // Actualizar SQL Server.
        var updated = await _repository.UpdatePasswordAsync(
            userId,
            newPasswordHash,
            cancellationToken);

        if (!updated)
        {
            return null;
        }

        // Actualizar los datos para generar un nuevo JWT.
        user.PasswordHash = newPasswordHash;
        user.MustChangePassword = false;

        return _jwtTokenService.GenerateToken(user);
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
