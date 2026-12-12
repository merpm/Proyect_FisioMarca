using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class AgendaQueryDto : IValidatableObject
{
    public DateOnly DateFrom { get; set; }

    public DateOnly DateTo { get; set; }

    [StringLength(20)]
    public string? AppointmentStatus { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (DateTo < DateFrom)
        {
            yield return new ValidationResult(
                "La fecha final debe ser posterior o igual a la fecha inicial.");
        }
    }
}