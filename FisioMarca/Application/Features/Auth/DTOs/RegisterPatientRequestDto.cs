
using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Auth.DTOs;

public sealed class RegisterPatientRequestDto : IValidatableObject
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [StringLength(25)]
    public string? Phone { get; set; }

    [StringLength(15)]
    public string? DocumentType { get; set; }

    [StringLength(25)]
    public string? DocumentNumber { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        var hasDocumentType = !string.IsNullOrWhiteSpace(DocumentType);
        var hasDocumentNumber = !string.IsNullOrWhiteSpace(DocumentNumber);

        if (hasDocumentType != hasDocumentNumber)
        {
            yield return new ValidationResult(
                "El tipo y numero de documento deben proporcionarse juntos.",
                new[]
                {
                    nameof(DocumentType),
                    nameof(DocumentNumber)
                });
        }

        if (DateOfBirth.HasValue &&
            DateOfBirth.Value > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            yield return new ValidationResult(
                "La fecha de nacimiento no puede ser futura.",
                new[] { nameof(DateOfBirth) });
        }
    }
}
