
using System.Data;
using FisioMarca.Application.Features.Cart.DTOs;
using FisioMarca.Application.Features.Cart.Interfaces;
using FisioMarca.Domain.Exceptions;
using FisioMarca.Infrastructure.Persistence.Generated.Context;
using FisioMarca.Infrastructure.Persistence.SqlServer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FisioMarca.Infrastructure.Persistence.Repositories;

public sealed class CartRepository : ICartRepository
{
    private readonly FisioMarcaDbContext _context;
    private readonly StoredProcedureExecutor _executor;

    public CartRepository(
        FisioMarcaDbContext context,
        StoredProcedureExecutor executor)
    {
        _context = context;
        _executor = executor;
    }

    // =====================================================
    // OBTENER PACIENTE A PARTIR DEL USUARIO AUTENTICADO
    // =====================================================

    public async Task<int?> GetPatientIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .Select(item => (int?)item.PatientId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // =====================================================
    // OBTENER CARRITO ACTIVO EXISTENTE
    // =====================================================

    public async Task<int?> GetActiveCartIdAsync(
        int patientId,
        CancellationToken cancellationToken)
    {
        return await _context.Carts
            .AsNoTracking()
            .Where(item =>
                item.PatientId == patientId &&
                item.CartStatus == "ACTIVE")
            .Select(item => (int?)item.CartId)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // =====================================================
    // OBTENER O CREAR CARRITO ACTIVO
    // SP: usp_Cart_GetOrCreateActive
    // =====================================================

    public async Task<int> GetOrCreateActiveCartIdAsync(
        int patientId,
        CancellationToken cancellationToken)
    {
        var parameters = new[]
        {
            new SqlParameter("@PatientId", SqlDbType.Int)
            {
                Value = patientId
            },

            new SqlParameter("@CartId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            }
        };

        var result = await _executor.QueryAsync(
            StoredProcedureNames.CartGetOrCreateActive,
            reader => reader.GetInt32(
                reader.GetOrdinal("CartId")),
            parameters,
            cancellationToken);

        if (result.Count != 1)
        {
            throw new DataException(
                "No se pudo obtener o crear el carrito activo.");
        }

        return result[0];
    }

    // =====================================================
    // CONSULTAR CARRITO COMPLETO
    // =====================================================

    public async Task<CartResponseDto> GetCartAsync(
        int patientId,
        int cartId,
        CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .Where(item =>
                item.CartId == cartId &&
                item.PatientId == patientId &&
                item.CartStatus == "ACTIVE")
            .Select(item => new
            {
                item.CartId,
                item.PatientId,
                item.CartStatus,
                item.CreatedAt,
                item.UpdatedAt
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (cart is null)
        {
            throw new BusinessRuleException(
                "No se encontro un carrito activo para el paciente.");
        }

        // Consultar items y obtener el nombre del servicio.
        var items = await (
            from item in _context.CartItems.AsNoTracking()
            join service in _context.Services.AsNoTracking()
                on item.ServiceId equals service.ServiceId
            where item.CartId == cartId
            orderby item.AddedAt
            select new CartItemResponseDto
            {
                CartItemId = item.CartItemId,
                ServiceId = item.ServiceId,
                ServiceName = service.ServiceName,
                TreatmentPlanSessionId = item.TreatmentPlanSessionId,
                DurationMinutes = item.DurationMinutes,
                UnitPrice = item.UnitPrice,
                AddedAt = item.AddedAt
            })
            .ToListAsync(cancellationToken);

        return new CartResponseDto
        {
            CartId = cart.CartId,
            PatientId = cart.PatientId,
            CartStatus = cart.CartStatus,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt,
            Items = items,
            TotalItems = items.Count,
            TotalDurationMinutes = items.Sum(
                item => (int)item.DurationMinutes),
            TotalAmount = items.Sum(
                item => item.UnitPrice)
        };
    }

    // =====================================================
    // AGREGAR SERVICIO
    // SP: usp_Cart_AddItem
    // =====================================================

    public async Task AddItemAsync(
        int cartId,
        int patientId,
        AddCartItemRequestDto request,
        CancellationToken cancellationToken)
    {
        // Evitar agregar el mismo servicio dos veces.
        var serviceAlreadyExists = await _context.CartItems
            .AnyAsync(
                item =>
                    item.CartId == cartId &&
                    item.ServiceId == request.ServiceId,
                cancellationToken);

        if (serviceAlreadyExists)
        {
            throw new BusinessRuleException(
                "Este servicio ya se encuentra en el carrito.");
        }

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

            new SqlParameter("@ServiceId", SqlDbType.Int)
            {
                Value = request.ServiceId
            },

            new SqlParameter("@TreatmentPlanSessionId", SqlDbType.Int)
            {
                Value = (object?)request.TreatmentPlanSessionId
                    ?? DBNull.Value
            }
        };

        try
        {
            await _executor.QueryAsync(
                StoredProcedureNames.CartAddItem,
                reader => reader.GetInt32(
                    reader.GetOrdinal("CartItemId")),
                parameters,
                cancellationToken);
        }
        catch (SqlException exception)
            when (exception.Number is 2601 or 2627)
        {
            throw new BusinessRuleException(
                "Este servicio ya se encuentra en el carrito.");
        }
    }

    // =====================================================
    // ELIMINAR SERVICIO
    // SP: usp_Cart_RemoveItem
    // =====================================================

    public async Task RemoveItemAsync(
        int cartId,
        int patientId,
        int cartItemId,
        CancellationToken cancellationToken)
    {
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

            new SqlParameter("@CartItemId", SqlDbType.Int)
            {
                Value = cartItemId
            }
        };

        await _executor.ExecuteAsync(
            StoredProcedureNames.CartRemoveItem,
            parameters,
            cancellationToken);
    }
}
