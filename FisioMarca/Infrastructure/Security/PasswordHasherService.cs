
using FisioMarca.Application.Features.Auth.Interfaces;
using FisioMarca.Application.Features.Auth.DTOs;
using Microsoft.AspNetCore.Identity;

namespace FisioMarca.Infrastructure.Security;

public sealed class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<AuthUserCredentialDto> _hasher;

    public PasswordHasherService()
    {
        _hasher = new PasswordHasher<AuthUserCredentialDto>();
    }

    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var user = new AuthUserCredentialDto();

        return _hasher.HashPassword(user, password);
    }

    public bool VerifyPassword(
        string passwordHash,
        string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) ||
            string.IsNullOrEmpty(providedPassword))
        {
            return false;
        }

        var user = new AuthUserCredentialDto();

        var result = _hasher.VerifyHashedPassword(
            user,
            passwordHash,
            providedPassword);

        return result != PasswordVerificationResult.Failed;
    }
}
