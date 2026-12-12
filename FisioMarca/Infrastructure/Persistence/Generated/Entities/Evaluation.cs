using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class Evaluation
{
    public int EvaluationId { get; set; }

    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int PhysiotherapistId { get; set; }

    public DateTime EvaluatedAt { get; set; }

    public string? PatientReason { get; set; }

    public string? AssessmentSummary { get; set; }

    public string? Goals { get; set; }

    public string? Recommendations { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Appointment Appointment { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;

    public virtual Physiotherapist Physiotherapist { get; set; } = null!;

    public virtual ICollection<TreatmentPlan> TreatmentPlans { get; set; } = new List<TreatmentPlan>();
}
