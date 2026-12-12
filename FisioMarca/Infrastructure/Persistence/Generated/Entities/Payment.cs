using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int AppointmentId { get; set; }

    public byte PaymentMethodId { get; set; }

    public decimal Amount { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public string? PaymentReference { get; set; }

    public string? ProofFilePath { get; set; }

    public DateTime SubmittedAt { get; set; }

    public DateTime? ValidatedAt { get; set; }

    public int? ValidatedByUserId { get; set; }

    public string? RejectionReason { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual User? ValidatedByUser { get; set; }
}
