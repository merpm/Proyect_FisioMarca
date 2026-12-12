using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class AppointmentDetail
{
    public int AppointmentDetailId { get; set; }

    public int AppointmentId { get; set; }

    public int ServiceId { get; set; }

    public int? TreatmentPlanSessionId { get; set; }

    public short DurationMinutes { get; set; }

    public decimal UnitPrice { get; set; }

    public short LineNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual TreatmentPlanSession? TreatmentPlanSession { get; set; }
}
