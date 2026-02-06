using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class Supply
{
    public int SupplyId { get; set; }

    public int SupplierId { get; set; }

    public DateOnly Date { get; set; }

    public decimal TotalCost { get; set; }

    public string? Notes { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual ICollection<SupplyItem> SupplyItems { get; set; } = new List<SupplyItem>();
}
