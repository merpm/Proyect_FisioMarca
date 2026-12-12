using System.Net.Http.Json;
using System.Text.Json;
using FisioMarca.Web.Models.ViewModels.Account;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class AccountController : BaseController
{
    public AccountController(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (IsAuthenticated)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginAjax(
        LoginViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                success = false,
                message = "Verifica tu correo y contraseña."
            });
        }

        try
        {
            var client = CreateApiClient(false);

            var request = new
            {
                email = model.Email.Trim(),
                password = model.Password
            };

            using var response = await client.PostAsJsonAsync(
                "api/v1/auth/login",
                request,
                cancellationToken);

            var responseText = await response.Content.ReadAsStringAsync(
                cancellationToken);

            using var document = JsonDocument.Parse(
                string.IsNullOrWhiteSpace(responseText)
                    ? "{}"
                    : responseText);

            var root = document.RootElement;

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, new
                {
                    success = false,
                    message = FindString(
                        root,
                        "message",
                        "detail",
                        "title",
                        "error")
                        ?? "No se pudo iniciar sesión."
                });
            }

            var token = FindString(
                root,
                "accessToken",
                "access_token",
                "token",
                "jwt",
                "jwtToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return StatusCode(502, new
                {
                    success = false,
                    message = "No se encontró el JWT en la respuesta."
                });
            }

            var role = FindString(
                root,
                "role",
                "roleCode",
                "roleName",
                "userRole")
                ?? FindJwtClaim(token, "role", "roles");

            if (string.IsNullOrWhiteSpace(role))
            {
                return StatusCode(502, new
                {
                    success = false,
                    message = "No se encontró el rol del usuario."
                });
            }

            var userName = FindString(
                root,
                "fullName",
                "userName",
                "username",
                "name") ?? model.Email;

            var mustChangePassword =
                FindBoolean(root,
                    "mustChangePassword",
                    "must_change_password")
                ?? false;

            HttpContext.Session.Clear();

            HttpContext.Session.SetString("AccessToken", token);
            HttpContext.Session.SetString("UserName", userName);
            HttpContext.Session.SetString("UserEmail", model.Email);
            HttpContext.Session.SetString(
                "UserRole",
                role.ToUpperInvariant());

            HttpContext.Session.SetString(
                "MustChangePassword",
                mustChangePassword.ToString());

            return Ok(new
            {
                success = true,
                message = "Bienvenido a FisioMarca.",
                redirectUrl = Url.Action("Index", "Home")
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                success = false,
                message = "No se pudo conectar con FisioMarca API."
            });
        }
        catch (JsonException)
        {
            return StatusCode(502, new
            {
                success = false,
                message = "La respuesta del backend no es un JSON válido."
            });
        }
        catch (TaskCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(504, new
            {
                success = false,
                message = "El backend tardó demasiado en responder."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    private static string? FindString(
        JsonElement element,
        params string[] names)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (names.Contains(
                    property.Name,
                    StringComparer.OrdinalIgnoreCase) &&
                    property.Value.ValueKind == JsonValueKind.String)
                {
                    return property.Value.GetString();
                }
            }

            foreach (var property in element.EnumerateObject())
            {
                var result = FindString(property.Value, names);

                if (result != null)
                    return result;
            }
        }

        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                var result = FindString(item, names);

                if (result != null)
                    return result;
            }
        }

        return null;
    }

    private static bool? FindBoolean(
        JsonElement element,
        params string[] names)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (names.Contains(
                    property.Name,
                    StringComparer.OrdinalIgnoreCase))
                {
                    if (property.Value.ValueKind == JsonValueKind.True)
                        return true;

                    if (property.Value.ValueKind == JsonValueKind.False)
                        return false;

                    if (property.Value.ValueKind == JsonValueKind.String &&
                        bool.TryParse(property.Value.GetString(), out var parsed))
                    {
                        return parsed;
                    }
                }

                var result = FindBoolean(property.Value, names);

                if (result.HasValue)
                    return result;
            }
        }

        return null;
    }

    private static string? FindJwtClaim(
        string token,
        params string[] names)
    {
        try
        {
            var parts = token.Split('.');

            if (parts.Length != 3)
                return null;

            var payload = parts[1]
                .Replace('-', '+')
                .Replace('_', '/');

            payload = payload.PadRight(
                payload.Length + (4 - payload.Length % 4) % 4,
                '=');

            using var document = JsonDocument.Parse(
                Convert.FromBase64String(payload));

            return FindString(document.RootElement, names);
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}