
using FisioMarca.Application.Features.Catalog.DTOs;
using FisioMarca.Application.Features.Catalog.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/admin/catalog/services")]
[Authorize(
    Roles = "ADMIN",
    Policy = "PasswordChanged")] 
public sealed class AdminCatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public AdminCatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    /// <summary>
    /// Registra un servicio de fisioterapia.
    /// Solo administradores pueden ejecutar esta operación.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(
        [FromBody] ServiceSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        var serviceId = await _catalogService.SaveServiceAsync(
            null,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new
        {
            serviceId,
            message = "Servicio registrado correctamente."
        });
    }

    /// <summary>
    /// Actualiza un servicio existente.
    /// Solo administradores pueden ejecutar esta operación.
    /// </summary>
    [HttpPut("{serviceId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Update(
        int serviceId,
        [FromBody] ServiceSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        if (serviceId <= 0)
        {
            return BadRequest(new
            {
                message = "El identificador del servicio no es valido."
            });
        }

        var updatedServiceId = await _catalogService.SaveServiceAsync(
            serviceId,
            request,
            cancellationToken);

        return Ok(new
        {
            serviceId = updatedServiceId,
            message = "Servicio actualizado correctamente."
        });
    }
}
