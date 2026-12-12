namespace FisioMarca.Application.Features.Physiotherapists.DTOs;

public sealed class RegisterPhysiotherapistResponseDto
{
    public int UserId { get; set; }

    public int PhysiotherapistId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? LicenseNumber { get; set; }

    public string RoleCode { get; set; } = "PHYSIOTHERAPIST";

    public List<int> SpecialtyIds { get; set; } = [];

    public bool MustChangePassword { get; set; } = true;

    public bool IsBookable { get; set; }

    public string TemporaryPassword { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}