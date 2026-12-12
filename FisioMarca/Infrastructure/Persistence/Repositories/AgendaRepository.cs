
using System.Data;
using FisioMarca.Application.Features.Agenda.DTOs;
using FisioMarca.Application.Features.Agenda.Interfaces;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class AgendaRepository : IAgendaRepository
{
    private readonly FisioMarcaDbContext _context;
    private readonly StoredProcedureExecutor _executor;

    public AgendaRepository(
        FisioMarcaDbContext context,
        StoredProcedureExecutor executor)
    {
        _context = context;
        _executor = executor;
    }

    // =====================================================
    // OBTENER ID DEL FISIOTERAPEUTA
    // =====================================================

    public async Task<int?> GetPhysiotherapistIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Physiotherapists
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .Select(item => (int?)item.PhysiotherapistId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // =====================================================
    // CONSULTAR HORARIOS CONFIGURADOS
    // =====================================================

    public async Task<IReadOnlyList<ScheduleListItemDto>> GetSchedulesAsync(
        int physiotherapistId,
        CancellationToken cancellationToken)
    {
        return await _context.TherapistSchedules
            .AsNoTracking()
            .Where(item => item.PhysiotherapistId == physiotherapistId)
            .OrderBy(item => item.DayOfWeek)
            .ThenBy(item => item.StartTime)
            .Select(item => new ScheduleListItemDto
            {
                ScheduleId = item.ScheduleId,
                PhysiotherapistId = item.PhysiotherapistId,
                DayOfWeek = item.DayOfWeek,
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                EffectiveFrom = item.EffectiveFrom,
                EffectiveTo = item.EffectiveTo,
                IsActive = item.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    // =====================================================
    // REGISTRAR / ACTUALIZAR HORARIOS
    // SP: usp_TherapistSchedule_Save
    // =====================================================

    public async Task<int> SaveScheduleAsync(
        int physiotherapistId,
        int? scheduleId,
        ScheduleSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        var scheduleIdParameter = new SqlParameter(
            "@ScheduleId",
            SqlDbType.Int)
        {
            Direction = ParameterDirection.InputOutput,
            Value = (object?)scheduleId ?? DBNull.Value
        };

        var parameters = new[]
        {
            scheduleIdParameter,

            new SqlParameter("@PhysiotherapistId", SqlDbType.Int)
            {
                Value = physiotherapistId
            },

            new SqlParameter("@DayOfWeek", SqlDbType.TinyInt)
            {
                Value = request.DayOfWeek
            },

            new SqlParameter("@StartTime", SqlDbType.Time)
            {
                Scale = 0,
                Value = request.StartTime.ToTimeSpan()
            },

            new SqlParameter("@EndTime", SqlDbType.Time)
            {
                Scale = 0,
                Value = request.EndTime.ToTimeSpan()
            },

            new SqlParameter("@EffectiveFrom", SqlDbType.Date)
            {
                Value = request.EffectiveFrom.ToDateTime(
                    TimeOnly.MinValue)
            },

            new SqlParameter("@EffectiveTo", SqlDbType.Date)
            {
                Value = request.EffectiveTo.HasValue
                    ? request.EffectiveTo.Value.ToDateTime(
                        TimeOnly.MinValue)
                    : DBNull.Value
            },

            new SqlParameter("@IsActive", SqlDbType.Bit)
            {
                Value = request.IsActive
            }
        };

        var result = await _executor.QueryAsync(
            StoredProcedureNames.TherapistScheduleSave,
            reader => reader.GetInt32(
                reader.GetOrdinal("ScheduleId")),
            parameters,
            cancellationToken);

        if (result.Count != 1)
        {
            throw new DataException(
                "No se pudo recuperar el identificador del horario.");
        }

        return result[0];
    }

    // =====================================================
    // REGISTRAR BLOQUEOS
    // SP: usp_TherapistSchedule_Block
    // =====================================================

    public async Task<int> BlockScheduleAsync(
        int physiotherapistId,
        int createdByUserId,
        ScheduleBlockRequestDto request,
        CancellationToken cancellationToken)
    {
        var blockedScheduleIdParameter = new SqlParameter(
            "@BlockedScheduleId",
            SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        var parameters = new[]
        {
            new SqlParameter("@PhysiotherapistId", SqlDbType.Int)
            {
                Value = physiotherapistId
            },

            new SqlParameter("@StartsAt", SqlDbType.DateTime2)
            {
                Value = request.StartsAt
            },

            new SqlParameter("@EndsAt", SqlDbType.DateTime2)
            {
                Value = request.EndsAt
            },

            new SqlParameter("@BlockReason", SqlDbType.NVarChar, 250)
            {
                Value = (object?)request.BlockReason ?? DBNull.Value
            },

            new SqlParameter("@CreatedByUserId", SqlDbType.Int)
            {
                Value = createdByUserId
            },

            blockedScheduleIdParameter
        };

        var result = await _executor.QueryAsync(
            StoredProcedureNames.TherapistScheduleBlock,
            reader => reader.GetInt32(
                reader.GetOrdinal("BlockedScheduleId")),
            parameters,
            cancellationToken);

        if (result.Count != 1)
        {
            throw new DataException(
                "No se pudo recuperar el identificador del bloqueo.");
        }

        return result[0];
    }

    // =====================================================
    // CONSULTAR AGENDA
    // SP: usp_Therapist_GetAgenda
    // =====================================================


    public async Task<AgendaResponseDto> GetAgendaAsync(
        int physiotherapistId,
        AgendaQueryDto query,
        CancellationToken cancellationToken)
    {
        var dateTimeFrom = query.DateFrom.ToDateTime(TimeOnly.MinValue);

        var dateTimeToExclusive = query.DateTo
            .AddDays(1)
            .ToDateTime(TimeOnly.MinValue);

        // 1. Identificar los dias de la semana del rango consultado.
        // Convencion: lunes = 1 y domingo = 7.
        var daysOfWeek = new HashSet<byte>();

        for (var date = query.DateFrom;
             date <= query.DateTo;
             date = date.AddDays(1))
        {
            var dayNumber = (byte)(
                ((int)date.DayOfWeek + 6) % 7 + 1);

            daysOfWeek.Add(dayNumber);
        }

        var dayNumbers = daysOfWeek.ToArray();

        // 2. Consultar horarios recurrentes.
        var schedules = await _context.TherapistSchedules
            .AsNoTracking()
            .Where(item =>
                item.PhysiotherapistId == physiotherapistId &&
                item.IsActive &&
                item.EffectiveFrom <= query.DateTo &&
                (item.EffectiveTo == null ||
                 item.EffectiveTo >= query.DateFrom) &&
                dayNumbers.Contains(item.DayOfWeek))
            .OrderBy(item => item.DayOfWeek)
            .ThenBy(item => item.StartTime)
            .Select(item => new ScheduleListItemDto
            {
                ScheduleId = item.ScheduleId,
                PhysiotherapistId = item.PhysiotherapistId,
                DayOfWeek = item.DayOfWeek,
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                EffectiveFrom = item.EffectiveFrom,
                EffectiveTo = item.EffectiveTo,
                IsActive = item.IsActive
            })
            .ToListAsync(cancellationToken);

        // 3. Consultar bloqueos que se cruzan con el rango.
        var blocks = await _context.BlockedSchedules
            .AsNoTracking()
            .Where(item =>
                item.PhysiotherapistId == physiotherapistId &&
                item.StartsAt < dateTimeToExclusive &&
                item.EndsAt > dateTimeFrom)
            .OrderBy(item => item.StartsAt)
            .Select(item => new AgendaBlockDto
            {
                BlockedScheduleId = item.BlockedScheduleId,
                PhysiotherapistId = item.PhysiotherapistId,
                StartsAt = item.StartsAt,
                EndsAt = item.EndsAt,
                BlockReason = item.BlockReason
            })
            .ToListAsync(cancellationToken);

        // 4. Consultar citas mediante el procedimiento almacenado.
        var parameters = new[]
        {
        new SqlParameter("@PhysiotherapistId", SqlDbType.Int)
        {
            Value = physiotherapistId
        },

        new SqlParameter("@DateFrom", SqlDbType.Date)
        {
            Value = dateTimeFrom
        },

        new SqlParameter("@DateTo", SqlDbType.Date)
        {
            Value = query.DateTo.ToDateTime(TimeOnly.MinValue)
        },

        new SqlParameter("@AppointmentStatus", SqlDbType.VarChar, 20)
        {
            Value = (object?)query.AppointmentStatus ?? DBNull.Value
        }
    };

        var appointments = await _executor.QueryAsync(
            StoredProcedureNames.TherapistGetAgenda,
            MapAgendaAppointment,
            parameters,
            cancellationToken);

        // 5. Construir la agenda consolidada.
        return new AgendaResponseDto
        {
            PhysiotherapistId = physiotherapistId,
            DateFrom = query.DateFrom,
            DateTo = query.DateTo,
            Schedules = schedules,
            Blocks = blocks,
            Appointments = appointments
        };
    }


    // =====================================================
    // CONSULTAR DISPONIBILIDAD
    // SP: usp_Availability_GetSlots
    // =====================================================

    public async Task<IReadOnlyList<AvailableSlotDto>> GetAvailableSlotsAsync(
        AvailabilityQueryDto query,
        CancellationToken cancellationToken)
    {
        var parameters = new[]
        {
            new SqlParameter("@PhysiotherapistId", SqlDbType.Int)
            {
                Value = query.PhysiotherapistId
            },

            new SqlParameter("@AppointmentDate", SqlDbType.Date)
            {
                Value = query.AppointmentDate.ToDateTime(
                    TimeOnly.MinValue)
            },

            new SqlParameter("@DurationMinutes", SqlDbType.SmallInt)
            {
                Value = query.DurationMinutes
            },

            new SqlParameter("@PatientId", SqlDbType.Int)
            {
                Value = DBNull.Value
            },

            new SqlParameter("@SlotIntervalMinutes", SqlDbType.SmallInt)
            {
                Value = DBNull.Value
            }
        };

        return await _executor.QueryAsync(
            StoredProcedureNames.AvailabilityGetSlots,
            reader => new AvailableSlotDto
            {
                StartsAt = reader.GetDateTime(
                    reader.GetOrdinal("StartsAt")),

                EndsAt = reader.GetDateTime(
                    reader.GetOrdinal("EndsAt"))
            },
            parameters,
            cancellationToken);
    }

    // =====================================================
    // MAPEADOR DE RESULTADOS DE LA AGENDA
    // =====================================================

    private static AgendaAppointmentDto MapAgendaAppointment(
        SqlDataReader reader)
    {
        return new AgendaAppointmentDto
        {
            AppointmentId = reader.GetInt32(
                reader.GetOrdinal("AppointmentId")),

            PatientId = reader.GetInt32(
                reader.GetOrdinal("PatientId")),

            PatientName = reader.GetString(
                reader.GetOrdinal("PatientName")),

            PhysiotherapistId = reader.GetInt32(
                reader.GetOrdinal("PhysiotherapistId")),

            AppointmentType = reader.GetString(
                reader.GetOrdinal("AppointmentType")),

            StartsAt = reader.GetDateTime(
                reader.GetOrdinal("StartsAt")),

            EndsAt = reader.GetDateTime(
                reader.GetOrdinal("EndsAt")),

            AppointmentStatus = reader.GetString(
                reader.GetOrdinal("AppointmentStatus")),

            TotalAmount = reader.GetDecimal(
                reader.GetOrdinal("TotalAmount")),

            HoldExpiresAt = GetNullableDateTime(
                reader,
                "HoldExpiresAt"),

            RescheduleCount = reader.GetByte(
                reader.GetOrdinal("RescheduleCount")),

            RescheduleLimit = reader.GetByte(
                reader.GetOrdinal("RescheduleLimit")),

            Services = GetNullableString(
                reader,
                "Services")
        };
    }

    private static DateTime? GetNullableDateTime(
        SqlDataReader reader,
        string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetDateTime(ordinal);
    }

    private static string? GetNullableString(
        SqlDataReader reader,
        string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetString(ordinal);
    }
}
