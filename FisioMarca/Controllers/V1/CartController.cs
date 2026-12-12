
using System.IdentityModel.Tokens.Jwt;
using FisioMarca.Application.Features.Cart.DTOs;
using FisioMarca.Application.Features.Cart.Interfaces;
using FisioMarca.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FisioMarca.Controllers.V1;

[ApiController]
[Route("api/v1/cart")]
[Authorize(Roles = "PATIENT", Policy = "PasswordChanged")]
public sealed class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    // =====================================================
    // CONSULTAR CARRITO
    // GET /api/v1/cart/me
    // =====================================================

    [HttpGet("me")]
    [ProducesResponseType(
        typeof(CartResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetMyCart(
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        try
        {
            var cart = await _cartService.GetMyCartAsync(
                userId.Value,
                cancellationToken);

            return Ok(cart);
        }
        catch (BusinessRuleException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
    }

    // =====================================================
    // AGREGAR SERVICIO
    // POST /api/v1/cart/items
    // =====================================================

    [HttpPost("items")]
    [ProducesResponseType(
        typeof(CartResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddItem(
        [FromBody] AddCartItemRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        try
        {
            var cart = await _cartService.AddItemAsync(
                userId.Value,
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                cart);
        }
        catch (BusinessRuleException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (SqlException exception)
            when (exception.Number is 51010 or 51011 or 51012
                or 510121 or 51013)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (SqlException exception)
            when (exception.Number is 2601 or 2627)
        {
            return Conflict(new
            {
                message = "El servicio ya se encuentra en el carrito."
            });
        }
    }

    // =====================================================
    // ELIMINAR SERVICIO
    // DELETE /api/v1/cart/items/{cartItemId}
    // =====================================================

    [HttpDelete("items/{cartItemId:int}")]
    [ProducesResponseType(
        typeof(CartResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveItem(
        int cartItemId,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        try
        {
            var cart = await _cartService.RemoveItemAsync(
                userId.Value,
                cartItemId,
                cancellationToken);

            return Ok(cart);
        }
        catch (BusinessRuleException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (SqlException exception)
            when (exception.Number is 51014 or 51015)
        {
            return NotFound(new
            {
                message = exception.Message
            });
        }
    }

    // =====================================================
    // IDENTIDAD DEL USUARIO AUTENTICADO
    // =====================================================

    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        return int.TryParse(userIdClaim, out var userId)
            ? userId
            : null;
    }
}
