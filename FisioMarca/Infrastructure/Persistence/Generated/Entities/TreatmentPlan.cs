using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class TreatmentPlan
{
    public int TreatmentPlanId { get; set; }

    public int PatientId { get; set; }

    public int EvaluationId { get; set; }

    public int CreatedByPhysioId { get; set; }

    public string PlanTitle { get; set; } = null!;

    public string PlanStatus { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? GeneralNotes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ActivatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Physiotherapist CreatedByPhysio { get; set; } = null!;

    public virtual Evaluation Evaluation { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;

    public virtual ICollection<TreatmentPlanDetail> TreatmentPlanDetails { get; set; } = new List<TreatmentPlanDetail>();
}
