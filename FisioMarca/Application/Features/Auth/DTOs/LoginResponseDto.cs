namespace FisioMarca.Application.Features.Auth.DTOs;

public sealed class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTime ExpiresAt { get; set; }

    public AuthUserResponseDto User { get; set; } = new();
}

public sealed class AuthUserResponseDto
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string RoleCode { get; set; } = string.Empty;

    public bool MustChangePassword { get; set; }
}