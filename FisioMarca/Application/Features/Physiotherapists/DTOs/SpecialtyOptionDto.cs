namespace FisioMarca.Application.Features.Physiotherapists.DTOs;

public sealed class SpecialtyOptionDto
{
    public int SpecialtyId { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public string? Description { get; set; }
}