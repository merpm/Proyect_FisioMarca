using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class TreatmentPlanDetail
{
    public int TreatmentPlanDetailId { get; set; }

    public int TreatmentPlanId { get; set; }

    public int ServiceId { get; set; }

    public short SessionsRecommended { get; set; }

    public decimal? FrequencyPerWeek { get; set; }

    public short? RecommendedIntervalDays { get; set; }

    public string? ProfessionalInstructions { get; set; }

    public bool CanCombineInSameAppointment { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Service Service { get; set; } = null!;

    public virtual TreatmentPlan TreatmentPlan { get; set; } = null!;

    public virtual ICollection<TreatmentPlanSession> TreatmentPlanSessions { get; set; } = new List<TreatmentPlanSession>();
}
