namespace FisioMarca.Application.Features.Auth.DTOs;

public sealed class AuthUserCredentialDto
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string RoleCode { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool RoleIsActive { get; set; }

    public bool MustChangePassword { get; set; }
}