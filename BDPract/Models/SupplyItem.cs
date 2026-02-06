using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class SupplyItem
{
    public int SupplyItemId { get; set; }

    public int SupplyId { get; set; }

    public int MaterialId { get; set; }

    public decimal Quantity { get; set; }

    public decimal Subtotal { get; set; }

    public bool? IsChecked { get; set; }

    public bool? IsDefective { get; set; }

    public virtual Material Material { get; set; } = null!;

    public virtual ICollection<MaterialQualityCheck> MaterialQualityChecks { get; set; } = new List<MaterialQualityCheck>();

    public virtual Supply Supply { get; set; } = null!;
}
