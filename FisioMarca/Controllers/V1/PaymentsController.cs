using System.Security.Claims;
using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/payments")]
[Authorize(Roles = "PATIENT", Policy = "PasswordChanged")]
public sealed class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("methods")]
    [ProducesResponseType(
        typeof(IReadOnlyList<PaymentMethodResponseDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMethods(
        CancellationToken cancellationToken)
    {
        var methods =
            await _paymentService.GetActivePaymentMethodsAsync(
                cancellationToken);

        return Ok(methods);
    }

    [HttpPost("proof")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadProof(
    IFormFile file,
    CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        if (file is null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Debes seleccionar un comprobante."
            });
        }

        try
        {
            await using var stream = file.OpenReadStream();

            var response = await _paymentService.UploadProofAsync(
                userId.Value,
                stream,
                file.FileName,
                file.Length,
                cancellationToken);

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(PaymentRegisteredResponseDto),
        StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterPaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        try
        {
            var response = await _paymentService.RegisterPaymentAsync(
                userId.Value,
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex)
        {
            return BadRequest(new
            {
                message = ex.Message,
                errorCode = ex.Number
            });
        }
    }

    private int? GetUserId()
    {
        var claimValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(claimValue, out var userId)
            ? userId
            : null;
    }
}