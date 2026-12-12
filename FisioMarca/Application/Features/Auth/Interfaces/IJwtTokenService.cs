using FisioMarca.Application.Features.Auth.DTOs;

namespace FisioMarca.Application.Features.Auth.Interfaces;

public interface IJwtTokenService
{
    LoginResponseDto GenerateToken(AuthUserCredentialDto user);
}