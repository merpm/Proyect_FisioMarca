using System;
using System.Collections.Generic;

namespace FisioMarca.Infrastructure.Persistence.Generated.Entities;

public partial class PaymentMethod
{
    public byte PaymentMethodId { get; set; }

    public string MethodCode { get; set; } = null!;

    public string MethodName { get; set; } = null!;

    public bool RequiresProof { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
