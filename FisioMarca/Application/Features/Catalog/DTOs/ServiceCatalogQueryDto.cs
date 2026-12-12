
using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Catalog.DTOs;

public sealed class ServiceCatalogQueryDto
{
    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    [StringLength(150)]
    public string? Search { get; set; }
}
