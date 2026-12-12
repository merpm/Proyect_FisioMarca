using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class BlockedSchedule
{
    public int BlockedScheduleId { get; set; }

    public int PhysiotherapistId { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string? BlockReason { get; set; }

    public int CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual Physiotherapist Physiotherapist { get; set; } = null!;
}
