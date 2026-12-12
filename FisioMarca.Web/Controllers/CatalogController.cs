using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class CatalogController : BaseController
{
    public CatalogController(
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
    public async Task<IActionResult> GetServices(
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        try
        {
            var client = CreateApiClient();

            using var response = await client.GetAsync(
                "api/v1/catalog/services",
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return ApiResponse(response, content);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "No se pudo consultar el catálogo."
            });
        }
    }
}