using FisioMarca.Application.Features.Cart.DTOs;

namespace FisioMarca.Application.Features.Cart.Interfaces;

public interface ICartRepository
{
    Task<int?> GetPatientIdByUserIdAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<int?> GetActiveCartIdAsync(
        int patientId,
        CancellationToken cancellationToken);

    Task<int> GetOrCreateActiveCartIdAsync(
        int patientId,
        CancellationToken cancellationToken);

    Task<CartResponseDto> GetCartAsync(
        int patientId,
        int cartId,
        CancellationToken cancellationToken);

    Task AddItemAsync(
        int cartId,
        int patientId,
        AddCartItemRequestDto request,
        CancellationToken cancellationToken);

    Task RemoveItemAsync(
        int cartId,
        int patientId,
        int cartItemId,
        CancellationToken cancellationToken);
}