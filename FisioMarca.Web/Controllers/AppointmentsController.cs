using System.Net.Http.Json;
using FisioMarca.Web.Models.ViewModels.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace FisioMarca.Web.Controllers;

public sealed class AppointmentsController : BaseController
{
    public AppointmentsController(
        IHttpClientFactory httpClientFactory)
        : base(httpClientFactory)
    {
    }

    [HttpGet]
    public IActionResult Create()
    {
        var authorization = RequireRole("PATIENT");

        if (authorization != null)
            return authorization;

        return View(new CreateAppointmentViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAjax(
        CreateAppointmentViewModel model,
        CancellationToken cancellationToken)
    {
        if (!IsAuthenticated || !HasRole("PATIENT"))
            return UnauthorizedJson();

        if (!ModelState.IsValid || model.StartsAt == null)
        {
            return BadRequest(new
            {
                success = false,
                message = "Completa correctamente los datos de la reserva."
            });
        }

        if (model.StartsAt.Value <= DateTime.Now)
        {
            return BadRequest(new
            {
                success = false,
                message = "La fecha debe ser futura."
            });
        }

        try
        {
            var client = CreateApiClient();

            var request = new
            {
                physiotherapistId = model.PhysiotherapistId,
                startsAt = model.StartsAt.Value,
                patientNotes = model.PatientNotes
            };

            using var response = await client.PostAsJsonAsync(
                "api/v1/appointments",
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
                message = "No se pudo conectar con el módulo de reservas."
            });
        }
    }
}