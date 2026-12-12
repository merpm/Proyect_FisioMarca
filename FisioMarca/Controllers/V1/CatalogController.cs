using FisioMarca.Application.Features.Catalog.DTOs;
using FisioMarca.Application.Features.Catalog.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/catalog")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("services")]
    [ProducesResponseType(
        typeof(IReadOnlyList<ServiceListItemDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ServiceListItemDto>>> GetServices(
        [FromQuery] ServiceCatalogQueryDto query,
        CancellationToken cancellationToken)
    {
        var services = await _catalogService.GetPublishedServicesAsync(
            query,
            cancellationToken);

        return Ok(services);
    }
}