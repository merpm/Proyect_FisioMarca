using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int PhysiotherapistId { get; set; }

    public string AppointmentType { get; set; } = null!;

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public decimal TotalAmount { get; set; }

    public string AppointmentStatus { get; set; } = null!;

    public DateTime? HoldExpiresAt { get; set; }

    public byte RescheduleCount { get; set; }

    public byte RescheduleLimit { get; set; }

    public string? PatientNotes { get; set; }

    public int CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<AppointmentDetail> AppointmentDetails { get; set; } = new List<AppointmentDetail>();

    public virtual ICollection<AppointmentStatusHistory> AppointmentStatusHistories { get; set; } = new List<AppointmentStatusHistory>();

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual Evaluation? Evaluation { get; set; }

    public virtual Patient Patient { get; set; } = null!;

    public virtual Payment? Payment { get; set; }

    public virtual Physiotherapist Physiotherapist { get; set; } = null!;

    public virtual ICollection<RescheduleHistory> RescheduleHistories { get; set; } = new List<RescheduleHistory>();
}
