namespace FisioMarca.Application.Features.Cart.DTOs;

public sealed class CartItemResponseDto
{
    public int CartItemId { get; set; }

    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = string.Empty;

    public int? TreatmentPlanSessionId { get; set; }

    public short DurationMinutes { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime AddedAt { get; set; }
}