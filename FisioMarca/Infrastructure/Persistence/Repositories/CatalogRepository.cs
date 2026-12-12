
using FisioMarca.Application.Features.Catalog.DTOs;
using FisioMarca.Application.Features.Catalog.Interfaces;
using FisioMarca.Domain.Exceptions;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class CatalogRepository : ICatalogRepository
{
    private readonly StoredProcedureExecutor _executor;

    public CatalogRepository(StoredProcedureExecutor executor)
    {
        _executor = executor;
    }

    public async Task<IReadOnlyList<ServiceListItemDto>> GetServicesAsync(
        int? categoryId,
        string? search,
        bool includeUnpublished,
        CancellationToken cancellationToken)
    {
        var parameters = new[]
        {
            new SqlParameter("@CategoryId", SqlDbType.Int)
            {
                Value = (object?)categoryId ?? DBNull.Value
            },

            new SqlParameter("@Search", SqlDbType.NVarChar, 150)
            {
                Value = (object?)search ?? DBNull.Value
            },

            new SqlParameter("@IncludeUnpublished", SqlDbType.Bit)
            {
                Value = includeUnpublished
            }
        };

        return await _executor.QueryAsync(
            StoredProcedureNames.ServiceList,
            MapService,
            parameters,
            cancellationToken);
    }


    public async Task<int> SaveServiceAsync(
        int? serviceId,
        ServiceSaveRequestDto request,
        CancellationToken cancellationToken)
    {
        

        var serviceIdParameter = new SqlParameter(
            "@ServiceId",
            SqlDbType.Int)
        {
            Direction = ParameterDirection.InputOutput,
            Value = (object?)serviceId ?? DBNull.Value
        };

        var parameters = new[]
        {
        serviceIdParameter,

        new SqlParameter("@CategoryId", SqlDbType.Int)
        {
            Value = (object?)request.CategoryId ?? DBNull.Value
        },

        new SqlParameter("@SpecialtyId", SqlDbType.Int)
        {
            Value = (object?)request.SpecialtyId ?? DBNull.Value
        },

        new SqlParameter("@ServiceName", SqlDbType.NVarChar, 150)
        {
            Value = request.ServiceName
        },

        new SqlParameter("@Description", SqlDbType.NVarChar, 1000)
        {
            Value = (object?)request.Description ?? DBNull.Value
        },

        new SqlParameter("@ServiceType", SqlDbType.VarChar, 20)
        {
            Value = request.ServiceType
        },

        new SqlParameter("@DurationMinutes", SqlDbType.SmallInt)
        {
            Value = request.DurationMinutes
        },

        new SqlParameter("@Price", SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = request.Price
        },

        new SqlParameter("@RequiresEvaluation", SqlDbType.Bit)
        {
            Value = request.RequiresEvaluation!.Value
        },

        new SqlParameter("@RequiresActivePlan", SqlDbType.Bit)
        {
            Value = request.RequiresActivePlan!.Value
        },

        new SqlParameter("@CanCombineInSameAppointment", SqlDbType.Bit)
        {
            Value = request.CanCombineInSameAppointment
        },

        new SqlParameter("@ImageUrl", SqlDbType.NVarChar, 500)
        {
            Value = (object?)request.ImageUrl ?? DBNull.Value
        },

        new SqlParameter("@IsActive", SqlDbType.Bit)
        {
            Value = request.IsActive
        },

        new SqlParameter("@IsPublished", SqlDbType.Bit)
        {
            Value = request.IsPublished
        }
    };

        var result = await _executor.QueryAsync(
            StoredProcedureNames.ServiceSave,
            reader => reader.GetInt32(
                reader.GetOrdinal("ServiceId")),
            parameters,
            cancellationToken);

        if (result.Count != 1)
        {
            throw new DataException(
                "El procedimiento no devolvio el identificador del servicio.");
        }

        return result[0];
    }


    private static ServiceListItemDto MapService(SqlDataReader reader)
    {
        return new ServiceListItemDto
        {
            ServiceId = reader.GetInt32(
                reader.GetOrdinal("ServiceId")),

            CategoryId = GetNullableInt32(reader, "CategoryId"),

            CategoryName = GetNullableString(reader, "CategoryName"),

            SpecialtyId = GetNullableInt32(reader, "SpecialtyId"),

            SpecialtyName = GetNullableString(reader, "SpecialtyName"),

            ServiceName = reader.GetString(
                reader.GetOrdinal("ServiceName")),

            Description = GetNullableString(reader, "Description"),

            ServiceType = reader.GetString(
                reader.GetOrdinal("ServiceType")),

            DurationMinutes = reader.GetInt16(
                reader.GetOrdinal("DurationMinutes")),

            Price = reader.GetDecimal(
                reader.GetOrdinal("Price")),

            RequiresEvaluation = reader.GetBoolean(
                reader.GetOrdinal("RequiresEvaluation")),

            RequiresActivePlan = reader.GetBoolean(
                reader.GetOrdinal("RequiresActivePlan")),

            ImageUrl = GetNullableString(reader, "ImageUrl")
        };
    }

    private static int? GetNullableInt32(
        SqlDataReader reader,
        string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);

        return reader.IsDBNull(ordinal)
            ? null
            : reader.GetInt32(ordinal);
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
