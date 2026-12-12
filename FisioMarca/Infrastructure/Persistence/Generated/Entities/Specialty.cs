using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class Specialty
{
    public int SpecialtyId { get; set; }

    public string SpecialtyName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<PhysiotherapistSpecialty> PhysiotherapistSpecialties { get; set; } = new List<PhysiotherapistSpecialty>();

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}
