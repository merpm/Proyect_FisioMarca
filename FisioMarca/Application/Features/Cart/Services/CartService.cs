
using FisioMarca.Application.Features.Cart.DTOs;
using FisioMarca.Application.Features.Cart.Interfaces;
using FisioMarca.Domain.Exceptions;

namespace FisioMarca.Application.Features.Cart.Services;

public sealed class CartService : ICartService
{
    private readonly ICartRepository _repository;

    public CartService(ICartRepository repository)
    {
        _repository = repository;
    }

    // =====================================================
    // CONSULTAR CARRITO
    // =====================================================

    public async Task<CartResponseDto> GetMyCartAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var patientId = await GetPatientIdAsync(
            userId,
            cancellationToken);

        var cartId = await _repository.GetOrCreateActiveCartIdAsync(
            patientId,
            cancellationToken);

        return await _repository.GetCartAsync(
            patientId,
            cartId,
            cancellationToken);
    }

    // =====================================================
    // AGREGAR SERVICIO
    // =====================================================

    public async Task<CartResponseDto> AddItemAsync(
        int userId,
        AddCartItemRequestDto request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.ServiceId <= 0)
        {
            throw new BusinessRuleException(
                "Debe seleccionar un servicio valido.");
        }

        if (request.TreatmentPlanSessionId is <= 0)
        {
            throw new BusinessRuleException(
                "El identificador de la sesion no es valido.");
        }

        var patientId = await GetPatientIdAsync(
            userId,
            cancellationToken);

        var cartId = await _repository.GetOrCreateActiveCartIdAsync(
            patientId,
            cancellationToken);

        await _repository.AddItemAsync(
            cartId,
            patientId,
            request,
            cancellationToken);

        return await _repository.GetCartAsync(
            patientId,
            cartId,
            cancellationToken);
    }

    // =====================================================
    // ELIMINAR SERVICIO
    // =====================================================

    public async Task<CartResponseDto> RemoveItemAsync(
        int userId,
        int cartItemId,
        CancellationToken cancellationToken)
    {
        if (cartItemId <= 0)
        {
            throw new BusinessRuleException(
                "El identificador del item no es valido.");
        }

        var patientId = await GetPatientIdAsync(
            userId,
            cancellationToken);

        var cartId = await _repository.GetActiveCartIdAsync(
            patientId,
            cancellationToken);

        if (cartId is null)
        {
            throw new BusinessRuleException(
                "El paciente no tiene un carrito activo.");
        }

        await _repository.RemoveItemAsync(
            cartId.Value,
            patientId,
            cartItemId,
            cancellationToken);

        return await _repository.GetCartAsync(
            patientId,
            cartId.Value,
            cancellationToken);
    }

    // =====================================================
    // OBTENER PACIENTE
    // =====================================================

    private async Task<int> GetPatientIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var patientId = await _repository.GetPatientIdByUserIdAsync(
            userId,
            cancellationToken);

        if (patientId is null)
        {
            throw new BusinessRuleException(
                "No existe un perfil de paciente asociado al usuario.");
        }

        return patientId.Value;
    }
}
