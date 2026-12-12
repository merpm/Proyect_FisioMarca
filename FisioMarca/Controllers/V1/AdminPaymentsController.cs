using System.Security.Claims;
using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/admin/payments")]
[Authorize(Roles = "ADMIN", Policy = "PasswordChanged")]
public sealed class AdminPaymentsController : ControllerBase
{
    private readonly IAdminPaymentService _service;

    public AdminPaymentsController(IAdminPaymentService service)
    {
        _service = service;
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPending(
        CancellationToken cancellationToken)
    {
        var payments = await _service.GetPendingPaymentsAsync(
            cancellationToken);

        return Ok(payments);
    }

    [HttpGet("{paymentId:int}/proof")]
    public async Task<IActionResult> GetProof(
        int paymentId,
        CancellationToken cancellationToken)
    {
        var proof = await _service.GetProofAsync(
            paymentId,
            cancellationToken);

        if (proof is null)
        {
            return NotFound(new
            {
                message = "No se encontró un comprobante pendiente para este pago."
            });
        }

        return File(
            proof.Content,
            proof.ContentType,
            proof.DownloadFileName);
    }

    [HttpPost("{paymentId:int}/approve")]
    public async Task<IActionResult> Approve(
        int paymentId,
        CancellationToken cancellationToken)
    {
        var adminUserId = GetUserId();

        if (adminUserId is null)
        {
            return Unauthorized();
        }

        try
        {
            var response = await _service.ApproveAsync(
                paymentId,
                adminUserId.Value,
                cancellationToken);

            return Ok(response);
        }
        catch (SqlException ex)
        {
            return BadRequest(new
            {
                message = ex.Message,
                errorCode = ex.Number
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{paymentId:int}/reject")]
    public async Task<IActionResult> Reject(
        int paymentId,
        [FromBody] RejectPaymentRequestDto request,
        CancellationToken cancellationToken)
    {
        var adminUserId = GetUserId();

        if (adminUserId is null)
        {
            return Unauthorized();
        }

        try
        {
            var response = await _service.RejectAsync(
                paymentId,
                adminUserId.Value,
                request.RejectionReason,
                cancellationToken);

            return Ok(response);
        }
        catch (SqlException ex)
        {
            return BadRequest(new
            {
                message = ex.Message,
                errorCode = ex.Number
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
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