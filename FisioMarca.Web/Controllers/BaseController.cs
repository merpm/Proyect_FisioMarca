using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public abstract class BaseController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    protected BaseController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    protected string? AccessToken =>
        HttpContext.Session.GetString("AccessToken");

    protected bool IsAuthenticated =>
        !string.IsNullOrWhiteSpace(AccessToken);

    protected string? CurrentRole =>
        HttpContext.Session.GetString("UserRole");

    protected bool HasRole(string role)
    {
        return string.Equals(
            CurrentRole,
            role,
            StringComparison.OrdinalIgnoreCase);
    }

    protected HttpClient CreateApiClient(bool authenticated = true)
    {
        var client = _httpClientFactory.CreateClient("FisioMarcaApi");

        if (authenticated && IsAuthenticated)
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    AccessToken);
        }

        return client;
    }

    protected IActionResult ApiResponse(
        HttpResponseMessage response,
        string content)
    {
        return new ContentResult
        {
            StatusCode = (int)response.StatusCode,
            ContentType = "application/json",
            Content = string.IsNullOrWhiteSpace(content)
                ? "{}"
                : content
        };
    }

    protected IActionResult UnauthorizedJson()
    {
        return Unauthorized(new
        {
            success = false,
            message = "Tu sesión ha expirado. Inicia sesión nuevamente."
        });
    }

    protected IActionResult? RequireRole(string role)
    {
        if (!IsAuthenticated)
            return RedirectToAction("Login", "Account");

        if (!HasRole(role))
            return StatusCode(403);

        return null;
    }
}