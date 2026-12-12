namespace FisioMarca.Application.Features.Cart.DTOs;

public sealed class CartResponseDto
{
    public int CartId { get; set; }

    public int PatientId { get; set; }

    public string CartStatus { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int TotalItems { get; set; }

    public int TotalDurationMinutes { get; set; }

    public decimal TotalAmount { get; set; }

    public IReadOnlyList<CartItemResponseDto> Items { get; set; }
        = [];
}