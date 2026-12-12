
using System.Data;
using FisioMarca.Application.Features.Appointments.DTOs;
using FisioMarca.Application.Features.Appointments.Interfaces;
using FisioMarca.Domain.Exceptions;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class AppointmentRepository : IAppointmentRepository
{
    private readonly FisioMarcaDbContext _context;
    private readonly StoredProcedureExecutor _executor;

    public AppointmentRepository(
        FisioMarcaDbContext context,
        StoredProcedureExecutor executor)
    {
        _context = context;
        _executor = executor;
    }

    // =====================================================
    // OBTENER PACIENTE POR USUARIO
    // =====================================================

    public async Task<int?> GetPatientIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(patient => patient.UserId == userId)
            .Select(patient => (int?)patient.PatientId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // =====================================================
    // OBTENER CARRITO ACTIVO
    // =====================================================

    public async Task<int?> GetActiveCartIdAsync(
        int patientId,
        CancellationToken cancellationToken)
    {
        return await _context.Carts
            .AsNoTracking()
            .Where(cart =>
                cart.PatientId == patientId &&
                cart.CartStatus == "ACTIVE")
            .Select(cart => (int?)cart.CartId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // =====================================================
    // CREAR CITA DESDE CARRITO
    // SP: usp_Appointment_CreateFromCart
    // =====================================================

    public async Task<AppointmentCreatedResponseDto> CreateFromCartAsync(
        int cartId,
        int patientId,
        int physiotherapistId,
        DateTime startsAt,
        int createdByUserId,
        string? patientNotes,
        CancellationToken cancellationToken)
    {
        var appointmentIdParameter = new SqlParameter(
            "@AppointmentId",
            SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        var parameters = new[]
        {
            new SqlParameter("@CartId", SqlDbType.Int)
            {
                Value = cartId
            },

            new SqlParameter("@PatientId", SqlDbType.Int)
            {
                Value = patientId
            },

            new SqlParameter("@PhysiotherapistId", SqlDbType.Int)
            {
                Value = physiotherapistId
            },

            new SqlParameter("@StartsAt", SqlDbType.DateTime2)
            {
                Scale = 0,
                Value = startsAt
            },

            new SqlParameter("@CreatedByUserId", SqlDbType.Int)
            {
                Value = createdByUserId
            },

            new SqlParameter("@PatientNotes", SqlDbType.NVarChar, 1000)
            {
                Value = (object?)patientNotes ?? DBNull.Value
            },

            appointmentIdParameter
        };

        var result = await _executor.QueryAsync(
            StoredProcedureNames.AppointmentCreateFromCart,
            reader =>
            {
                var duration = reader.GetInt32(
                    reader.GetOrdinal("TotalDurationMinutes"));

                return new AppointmentCreatedResponseDto
                {
                    AppointmentId = reader.GetInt32(
                        reader.GetOrdinal("AppointmentId")),

                    PatientId = patientId,

                    PhysiotherapistId = physiotherapistId,

                    StartsAt = startsAt,

                    EndsAt = startsAt.AddMinutes(duration),

                    TotalDurationMinutes = duration,

                    TotalAmount = reader.GetDecimal(
                        reader.GetOrdinal("TotalAmount")),

                    AppointmentStatus = "PENDING_PAYMENT",

                    PaymentHoldUntil = reader.GetDateTime(
                        reader.GetOrdinal("PaymentHoldUntil")),

                    Message = "Reserva creada correctamente. Pendiente de pago."
                };
            },
            parameters,
            cancellationToken);

        if (result.Count != 1)
        {
            throw new InvalidOperationException(
                "No se pudo recuperar la informacion de la reserva creada.");
        }

        return result[0];
    }
}
