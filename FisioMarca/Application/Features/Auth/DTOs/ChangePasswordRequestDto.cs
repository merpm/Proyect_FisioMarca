
using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Application.Features.Auth.DTOs;

public sealed class ChangePasswordRequestDto
{
    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 12)]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [Compare(
        nameof(NewPassword),
        ErrorMessage = "Las nuevas contraseñas no coinciden.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
