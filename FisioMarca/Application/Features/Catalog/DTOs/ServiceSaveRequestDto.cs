
using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Catalog.DTOs;

public sealed class ServiceSaveRequestDto
{
    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int? SpecialtyId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string ServiceName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [RegularExpression("^(EVALUATION|TREATMENT|WELLNESS)$")]
    public string ServiceType { get; set; } = string.Empty;

    [Range(5, 480)]
    public short DurationMinutes { get; set; }

    [Range(
        typeof(decimal),
        "0",
        "99999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true,
        ErrorMessage = "El precio debe estar entre 0 y 99999999.99.")]
    public decimal Price { get; set; }

    [Required]
    public bool? RequiresEvaluation { get; set; }

    [Required]
    public bool? RequiresActivePlan { get; set; }

    public bool CanCombineInSameAppointment { get; set; }

    [StringLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsPublished { get; set; } = false;
}
