
namespace FisioMarca.Application.Features.Auth.DTOs;

public sealed class RegisterPatientResponseDto
{
    public int UserId { get; set; }

    public int PatientId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string RoleCode { get; set; } = "PATIENT";

    public string Message { get; set; } = string.Empty;
}
