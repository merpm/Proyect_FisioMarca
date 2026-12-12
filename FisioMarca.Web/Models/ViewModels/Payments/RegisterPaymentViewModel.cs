using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Web.Models.ViewModels.Payments;

public sealed class RegisterPaymentViewModel
{
    [Required(ErrorMessage = "El identificador de la cita es obligatorio.")]
    [Range(1, int.MaxValue,
        ErrorMessage = "El identificador de la cita no es válido.")]
    public int AppointmentId { get; set; }

    [Required(ErrorMessage = "Selecciona un método de pago.")]
    [Range(1, byte.MaxValue,
        ErrorMessage = "El método de pago no es válido.")]
    [Display(Name = "Método de pago")]
    public byte PaymentMethodId { get; set; }

    [StringLength(120,
        ErrorMessage = "La referencia no puede superar los 120 caracteres.")]
    [Display(Name = "Número de operación")]
    public string? PaymentReference { get; set; }

    [StringLength(500,
        ErrorMessage = "La ruta del comprobante no es válida.")]
    public string? ProofFilePath { get; set; }
}