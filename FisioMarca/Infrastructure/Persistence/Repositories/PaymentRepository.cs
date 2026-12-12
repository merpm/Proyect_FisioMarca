using System.Data;
using FisioMarca.Application.Features.Payments.DTOs;
using FisioMarca.Application.Features.Payments.Interfaces;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly FisioMarcaDbContext _context;
    private readonly StoredProcedureExecutor _executor;

    public PaymentRepository(
        FisioMarcaDbContext context,
        StoredProcedureExecutor executor)
    {
        _context = context;
        _executor = executor;
    }

    public async Task<int?> GetPatientIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => (int?)p.PatientId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PaymentMethodResponseDto>>
        GetActivePaymentMethodsAsync(CancellationToken cancellationToken)
    {
        return await _context.PaymentMethods
            .AsNoTracking()
            .Where(m => m.IsActive && m.MethodCode != "GATEWAY")
            .OrderBy(m => m.PaymentMethodId)
            .Select(m => new PaymentMethodResponseDto
            {
                PaymentMethodId = m.PaymentMethodId,
                MethodCode = m.MethodCode,
                MethodName = m.MethodName,
                RequiresProof = m.RequiresProof
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<PaymentMethodResponseDto?> GetActivePaymentMethodAsync(
        byte paymentMethodId,
        CancellationToken cancellationToken)
    {
        return await _context.PaymentMethods
            .AsNoTracking()
            .Where(m =>
                m.PaymentMethodId == paymentMethodId &&
                m.IsActive)
            .Select(m => new PaymentMethodResponseDto
            {
                PaymentMethodId = m.PaymentMethodId,
                MethodCode = m.MethodCode,
                MethodName = m.MethodName,
                RequiresProof = m.RequiresProof
            })
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<decimal?> GetPendingAppointmentAmountAsync(
        int appointmentId,
        int patientId,
        CancellationToken cancellationToken)
    {
        return await _context.Appointments
            .AsNoTracking()
            .Where(a =>
                a.AppointmentId == appointmentId &&
                a.PatientId == patientId &&
                a.AppointmentStatus == "PENDING_PAYMENT")
            .Select(a => (decimal?)a.TotalAmount)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<PaymentRegisteredResponseDto> RegisterPaymentAsync(
        int appointmentId,
        int patientId,
        byte paymentMethodId,
        decimal amount,
        string? paymentReference,
        string? proofFilePath,
        CancellationToken cancellationToken)
    {
        var outputPaymentId = new SqlParameter(
            "@PaymentId",
            SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        var parameters = new[]
        {
            new SqlParameter("@AppointmentId", SqlDbType.Int)
            {
                Value = appointmentId
            },
            new SqlParameter("@PatientId", SqlDbType.Int)
            {
                Value = patientId
            },
            new SqlParameter("@PaymentMethodId", SqlDbType.TinyInt)
            {
                Value = paymentMethodId
            },
            new SqlParameter("@Amount", SqlDbType.Decimal)
            {
                Precision = 10,
                Scale = 2,
                Value = amount
            },
            new SqlParameter("@PaymentReference", SqlDbType.NVarChar, 120)
            {
                Value = (object?)paymentReference ?? DBNull.Value
            },
            new SqlParameter("@ProofFilePath", SqlDbType.NVarChar, 500)
            {
                Value = (object?)proofFilePath ?? DBNull.Value
            },
            outputPaymentId
        };

        var results = await _executor.QueryAsync(
            StoredProcedureNames.PaymentRegister,
            reader => new PaymentRegisteredResponseDto
            {
                PaymentId = reader.GetInt32(
                    reader.GetOrdinal("PaymentId")),

                PaymentStatus = reader.GetString(
                    reader.GetOrdinal("PaymentStatus")),

                Message = "Pago registrado correctamente. "
                    + "Pendiente de validación administrativa."
            },
            parameters,
            cancellationToken);

        if (results.Count == 0)
        {
            throw new InvalidOperationException(
                "No se obtuvo respuesta al registrar el pago.");
        }

        return results[0];
    }
}