using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Agenda.DTOs;

public sealed class ScheduleSaveRequestDto : IValidatableObject
{
    [Range(1, 7)]
    public byte DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (StartTime >= EndTime)
        {
            yield return new ValidationResult(
                "La hora de inicio debe ser anterior a la hora de finalizacion.",
                new[] { nameof(StartTime), nameof(EndTime) });
        }

        if (EffectiveFrom == default)
        {
            yield return new ValidationResult(
                "La fecha inicial de vigencia es obligatoria.",
                new[] { nameof(EffectiveFrom) });
        }

        if (EffectiveTo.HasValue && EffectiveTo.Value < EffectiveFrom)
        {
            yield return new ValidationResult(
                "La fecha final no puede ser anterior a la fecha inicial.",
                new[] { nameof(EffectiveTo) });
        }
    }
}