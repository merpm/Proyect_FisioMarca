using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class Service
{
    public int ServiceId { get; set; }

    public int? CategoryId { get; set; }

    public int? SpecialtyId { get; set; }

    public string ServiceName { get; set; } = null!;

    public string? Description { get; set; }

    public string ServiceType { get; set; } = null!;

    public short DurationMinutes { get; set; }

    public decimal Price { get; set; }

    public bool RequiresEvaluation { get; set; }

    public bool RequiresActivePlan { get; set; }

    public bool CanCombineInSameAppointment { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AppointmentDetail> AppointmentDetails { get; set; } = new List<AppointmentDetail>();

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual ServiceCategory? Category { get; set; }

    public virtual Specialty? Specialty { get; set; }

    public virtual ICollection<TreatmentPlanDetail> TreatmentPlanDetails { get; set; } = new List<TreatmentPlanDetail>();
}
