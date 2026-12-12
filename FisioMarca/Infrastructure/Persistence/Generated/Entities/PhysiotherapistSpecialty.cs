using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class PhysiotherapistSpecialty
{
    public int PhysiotherapistId { get; set; }

    public int SpecialtyId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual Physiotherapist Physiotherapist { get; set; } = null!;

    public virtual Specialty Specialty { get; set; } = null!;
}
