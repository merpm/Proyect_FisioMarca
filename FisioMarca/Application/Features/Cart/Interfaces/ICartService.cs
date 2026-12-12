using FisioMarca.Application.Features.Cart.DTOs;

namespace FisioMarca.Application.Features.Cart.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetMyCartAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<CartResponseDto> AddItemAsync(
        int userId,
        AddCartItemRequestDto request,
        CancellationToken cancellationToken);

    Task<CartResponseDto> RemoveItemAsync(
        int userId,
        int cartItemId,
        CancellationToken cancellationToken);
}