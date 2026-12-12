
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FisioMarca.Application.Features.Auth.DTOs;
using FisioMarca.Application.Features.Auth.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FisioMarca.Infrastructure.Security;

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;
    private readonly byte[] _signingKey;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;

        if (string.IsNullOrWhiteSpace(_settings.SecretKey))
        {
            throw new InvalidOperationException(
                "La clave JWT no esta configurada.");
        }

        try
        {
            _signingKey = Convert.FromBase64String(
                _settings.SecretKey);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException(
                "La clave JWT debe tener formato Base64.",
                exception);
        }

        if (_signingKey.Length < 32)
        {
            throw new InvalidOperationException(
                "La clave JWT debe contener al menos 32 bytes.");
        }

        if (_settings.ExpirationMinutes <= 0)
        {
            throw new InvalidOperationException(
                "La expiracion JWT debe ser mayor que cero.");
        }
    }

    public LoginResponseDto GenerateToken(
        AuthUserCredentialDto user)
    {
        ArgumentNullException.ThrowIfNull(user);

        var now = DateTime.UtcNow;

        var expiresAt = now.AddMinutes(
            _settings.ExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,
                user.UserId.ToString()),

            new(JwtRegisteredClaimNames.Email,
                user.Email),

            new("name",
                user.FullName),

            new("role",
                user.RoleCode),

            new("role_name",
                user.RoleName),

            new("must_change_password",
                user.MustChangePassword ? "true" : "false"),

            new(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var securityKey = new SymmetricSecurityKey(
            _signingKey);

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials);

        var tokenHandler = new JwtSecurityTokenHandler();

        return new LoginResponseDto
        {
            AccessToken = tokenHandler.WriteToken(token),
            TokenType = "Bearer",
            ExpiresAt = expiresAt,

            User = new AuthUserResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                RoleCode = user.RoleCode,
                MustChangePassword = user.MustChangePassword
            }
        };
    }
}
