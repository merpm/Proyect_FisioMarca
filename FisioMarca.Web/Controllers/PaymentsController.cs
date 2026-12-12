using System.Net.Http.Headers;
using System.Net.Http.Json;
using FisioMarca.Web.Models.ViewModels.Payments;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class PaymentsController : BaseController
{
    public PaymentsController(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    [HttpGet]
    public IActionResult Index(int appointmentId)
    {
        var authorization = RequireRole("PATIENT");

        if (authorization != null)
            return authorization;

        if (appointmentId <= 0)
            return RedirectToAction("Index", "Cart");

        return View(new RegisterPaymentViewModel
        {
            AppointmentId = appointmentId,
            PaymentMethodId = 1
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetMethods(
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        try
        {
            var client = CreateApiClient();

            using var response = await client.GetAsync(
                "api/v1/payments/methods",
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return ApiResponse(response, content);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "No se pudieron consultar los métodos de pago."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadProof(
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Selecciona un comprobante."
            });
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest(new
            {
                message = "El comprobante supera los 5 MB."
            });
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!new[] { ".jpg", ".jpeg", ".png", ".pdf" }
            .Contains(extension))
        {
            return BadRequest(new
            {
                message = "Solo se permiten archivos JPG, PNG o PDF."
            });
        }

        try
        {
            var client = CreateApiClient();

            using var multipart = new MultipartFormDataContent();

            await using var stream = file.OpenReadStream();

            using var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(
                    string.IsNullOrWhiteSpace(file.ContentType)
                        ? "application/octet-stream"
                        : file.ContentType);

            multipart.Add(
                fileContent,
                "file",
                Path.GetFileName(file.FileName));

            using var response = await client.PostAsync(
                "api/v1/payments/proof",
                multipart,
                cancellationToken);

            var content = await response.Content.ReadAsStringAsync(
                cancellationToken);

            return ApiResponse(response, content);
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "No se pudo almacenar el comprobante."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        RegisterPaymentViewModel model,
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        if (!ModelState.IsValid)
        {
            return BadRequest(new
            {
                message = "Verifica los datos del pago."
            });
        }

        try
        {
            var client = CreateApiClient();

            var request = new
            {
                appointmentId = model.AppointmentId,
                paymentMethodId = model.PaymentMethodId,
                paymentReference = model.PaymentReference,
                proofFilePath = model.ProofFilePath
            };

            using var response = await client.PostAsJsonAsync(
                "api/v1/payments",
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
                message = "No se pudo registrar el pago."
            });
        }
    }
}