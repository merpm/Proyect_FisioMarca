using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class AppointmentStatusHistory
{
    public int AppointmentStatusHistoryId { get; set; }

    public int AppointmentId { get; set; }

    public string? PreviousStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public int? ChangedByUserId { get; set; }

    public string? ChangeReason { get; set; }

    public DateTime ChangedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual User? ChangedByUser { get; set; }
}
