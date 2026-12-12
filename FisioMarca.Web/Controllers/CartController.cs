using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class CartController : BaseController
{
    public CartController(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    [HttpGet]
    public IActionResult Index()
    {
        var authorization = RequireRole("PATIENT");

        return authorization ?? View();
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        try
        {
            var client = CreateApiClient();

            using var response = await client.GetAsync(
                "api/v1/cart/me",
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return ApiResponse(response, content);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "No se pudo consultar el carrito."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(
        int serviceId,
        int? treatmentPlanSessionId,
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        if (serviceId <= 0)
            return BadRequest(new { message = "Servicio inválido." });

        try
        {
            var client = CreateApiClient();

            var request = new
            {
                serviceId,
                treatmentPlanSessionId
            };

            using var response = await client.PostAsJsonAsync(
                "api/v1/cart/items",
                request,
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return ApiResponse(response, content);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "No se pudo agregar el servicio."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(
        int cartItemId,
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        if (cartItemId <= 0)
            return BadRequest(new { message = "Artículo inválido." });

        try
        {
            var client = CreateApiClient();

            using var response = await client.DeleteAsync(
                $"api/v1/cart/items/{cartItemId}",
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return ApiResponse(response, content);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "No se pudo eliminar el servicio."
            });
        }
    }
}