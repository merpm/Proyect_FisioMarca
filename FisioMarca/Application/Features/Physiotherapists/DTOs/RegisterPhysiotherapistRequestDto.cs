
using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Physiotherapists.DTOs;

public sealed class RegisterPhysiotherapistRequestDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [StringLength(25)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? LicenseNumber { get; set; }

    [StringLength(1000)]
    public string? ProfessionalBio { get; set; }

    [Required]
    [MinLength(1)]
    public List<int> SpecialtyIds { get; set; } = [];

    [Range(1, int.MaxValue)]
    public int PrimarySpecialtyId { get; set; }
}
