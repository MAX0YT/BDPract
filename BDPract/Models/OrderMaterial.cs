using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class OrderMaterial
{
    public int OrderMaterialId { get; set; }

    public int OrderId { get; set; }

    public int MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public virtual Material Material { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
