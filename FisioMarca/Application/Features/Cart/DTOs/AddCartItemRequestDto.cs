using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Cart.DTOs;

public sealed class AddCartItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int ServiceId { get; set; }

    public int? TreatmentPlanSessionId { get; set; }
}