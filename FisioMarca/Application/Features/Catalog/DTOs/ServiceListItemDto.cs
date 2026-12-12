
namespace FisioMarca.Application.Features.Catalog.DTOs;

public sealed class ServiceListItemDto
{
    public int ServiceId { get; set; }

    public int? CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public int? SpecialtyId { get; set; }

    public string? SpecialtyName { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string ServiceType { get; set; } = string.Empty;

    public short DurationMinutes { get; set; }

    public decimal Price { get; set; }

    public bool RequiresEvaluation { get; set; }

    public bool RequiresActivePlan { get; set; }

    public string? ImageUrl { get; set; }
}
