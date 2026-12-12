using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class ScheduleBlockRequestDto : IValidatableObject
{
    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    [StringLength(250)]
    public string? BlockReason { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (StartsAt == default || EndsAt == default)
        {
            yield return new ValidationResult(
                "Las fechas del bloqueo son obligatorias.");
        }

        if (EndsAt <= StartsAt)
        {
            yield return new ValidationResult(
                "La fecha final debe ser posterior a la inicial.");
        }
    }
}