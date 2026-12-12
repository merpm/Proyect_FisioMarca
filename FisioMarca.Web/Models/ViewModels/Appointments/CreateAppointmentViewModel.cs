using System.ComponentModel.DataAnnotations;

namespace FisioMarca.Web.Models.ViewModels.Appointments;

public sealed class CreateAppointmentViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Selecciona un fisioterapeuta.")]
    public int PhysiotherapistId { get; set; }

    [Required(ErrorMessage = "Selecciona una fecha y hora.")]
    public DateTime? StartsAt { get; set; }

    [StringLength(1000,
        ErrorMessage = "Las observaciones no pueden superar 1000 caracteres.")]
    public string? PatientNotes { get; set; }
}