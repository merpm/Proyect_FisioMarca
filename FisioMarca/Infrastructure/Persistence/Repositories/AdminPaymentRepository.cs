using System.Data;
using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class AdminPaymentRepository : IAdminPaymentRepository
{
    private readonly FisioMarcaDbContext _context;
    private readonly StoredProcedureExecutor _executor;

    public AdminPaymentRepository(
        FisioMarcaDbContext context,
        StoredProcedureExecutor executor)
    {
        _context = context;
        _executor = executor;
    }

    public async Task<IReadOnlyList<AdminPaymentResponseDto>>
        GetPendingPaymentsAsync(CancellationToken cancellationToken)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(p => p.PaymentStatus == "SUBMITTED")
            .OrderBy(p => p.SubmittedAt)
            .Select(p => new AdminPaymentResponseDto
            {
                PaymentId = p.PaymentId,
                AppointmentId = p.AppointmentId,
                PatientId = p.Appointment.PatientId,
                PatientName = p.Appointment.Patient.User.FullName,
                MethodCode = p.PaymentMethod.MethodCode,
                MethodName = p.PaymentMethod.MethodName,
                Amount = p.Amount,
                PaymentReference = p.PaymentReference,
                SubmittedAt = p.SubmittedAt,
                StartsAt = p.Appointment.StartsAt,
                EndsAt = p.Appointment.EndsAt,
                HasProof = p.ProofFilePath != null &&
                           p.ProofFilePath != "",
                PaymentStatus = p.PaymentStatus
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<string?> GetPendingProofPathAsync(
        int paymentId,
        CancellationToken cancellationToken)
    {
        return await _context.Payments
            .AsNoTracking()
            .Where(p =>
                p.PaymentId == paymentId &&
                p.PaymentStatus == "SUBMITTED")
            .Select(p => p.ProofFilePath)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<AdminPaymentActionResponseDto> ApproveAsync(
        int paymentId,
        int validatedByUserId,
        CancellationToken cancellationToken)
    {
        var parameters = new[]
        {
            new SqlParameter("@PaymentId", SqlDbType.Int)
            {
                Value = paymentId
            },
            new SqlParameter("@ValidatedByUserId", SqlDbType.Int)
            {
                Value = validatedByUserId
            }
        };

        var results = await _executor.QueryAsync(
            StoredProcedureNames.PaymentApprove,
            reader => new AdminPaymentActionResponseDto
            {
                AppointmentId = reader.GetInt32(
                    reader.GetOrdinal("AppointmentId")),

                PaymentStatus = reader.GetString(
                    reader.GetOrdinal("AppointmentStatus")),

                Message = "Pago aprobado y cita confirmada correctamente."
            },
            parameters,
            cancellationToken);

        if (results.Count == 0)
        {
            throw new InvalidOperationException(
                "No se obtuvo respuesta al aprobar el pago.");
        }

        results[0].PaymentId = paymentId;

        return results[0];
    }

    public async Task<AdminPaymentActionResponseDto> RejectAsync(
        int paymentId,
        int validatedByUserId,
        string reason,
        CancellationToken cancellationToken)
    {
        var parameters = new[]
        {
            new SqlParameter("@PaymentId", SqlDbType.Int)
            {
                Value = paymentId
            },
            new SqlParameter("@ValidatedByUserId", SqlDbType.Int)
            {
                Value = validatedByUserId
            },
            new SqlParameter("@RejectionReason", SqlDbType.NVarChar, 500)
            {
                Value = reason
            }
        };

        var results = await _executor.QueryAsync(
            StoredProcedureNames.PaymentReject,
            reader => new AdminPaymentActionResponseDto
            {
                PaymentId = reader.GetInt32(
                    reader.GetOrdinal("PaymentId")),

                PaymentStatus = reader.GetString(
                    reader.GetOrdinal("PaymentStatus")),

                Message = "El pago fue rechazado correctamente."
            },
            parameters,
            cancellationToken);

        if (results.Count == 0)
        {
            throw new InvalidOperationException(
                "No se obtuvo respuesta al rechazar el pago.");
        }

        return results[0];
    }
}