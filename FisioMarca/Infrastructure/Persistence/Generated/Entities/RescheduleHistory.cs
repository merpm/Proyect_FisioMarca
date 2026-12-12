using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class RescheduleHistory
{
    public int RescheduleHistoryId { get; set; }

    public int AppointmentId { get; set; }

    public byte ChangeNumber { get; set; }

    public DateTime OldStartsAt { get; set; }

    public DateTime OldEndsAt { get; set; }

    public DateTime NewStartsAt { get; set; }

    public DateTime NewEndsAt { get; set; }

    public int ChangedByUserId { get; set; }

    public string? ChangeReason { get; set; }

    public DateTime ChangedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual User ChangedByUser { get; set; } = null!;
}
