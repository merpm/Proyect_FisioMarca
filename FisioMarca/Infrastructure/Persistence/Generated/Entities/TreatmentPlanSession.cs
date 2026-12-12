using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class TreatmentPlanSession
{
    public int TreatmentPlanSessionId { get; set; }

    public int TreatmentPlanDetailId { get; set; }

    public short SessionNumber { get; set; }

    public DateOnly? SuggestedDateFrom { get; set; }

    public DateOnly? SuggestedDateTo { get; set; }

    public string? RecommendationNote { get; set; }

    public string SessionStatus { get; set; } = null!;

    public DateTime? CompletedAt { get; set; }

    public string? CompletionNotes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AppointmentDetail> AppointmentDetails { get; set; } = new List<AppointmentDetail>();

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual TreatmentPlanDetail TreatmentPlanDetail { get; set; } = null!;
}
