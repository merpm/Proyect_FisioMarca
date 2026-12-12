using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class CartItem
{
    public int CartItemId { get; set; }

    public int CartId { get; set; }

    public int ServiceId { get; set; }

    public int? TreatmentPlanSessionId { get; set; }

    public short DurationMinutes { get; set; }

    public decimal UnitPrice { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual TreatmentPlanSession? TreatmentPlanSession { get; set; }
}
