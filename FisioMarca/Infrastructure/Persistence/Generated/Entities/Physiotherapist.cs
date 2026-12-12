using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class Physiotherapist
{
    public int PhysiotherapistId { get; set; }

    public int UserId { get; set; }

    public string? LicenseNumber { get; set; }

    public string? ProfessionalBio { get; set; }

    public bool IsBookable { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual ICollection<BlockedSchedule> BlockedSchedules { get; set; } = new List<BlockedSchedule>();

    public virtual ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();

    public virtual ICollection<PhysiotherapistSpecialty> PhysiotherapistSpecialties { get; set; } = new List<PhysiotherapistSpecialty>();

    public virtual ICollection<TherapistSchedule> TherapistSchedules { get; set; } = new List<TherapistSchedule>();

    public virtual ICollection<TreatmentPlan> TreatmentPlans { get; set; } = new List<TreatmentPlan>();

    public virtual User User { get; set; } = null!;
}
