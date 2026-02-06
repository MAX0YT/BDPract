using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class MaterialQualityCheck
{
    public int MaterialQualityCheckId { get; set; }

    public DateOnly CheckDate { get; set; }

    public int AdminId { get; set; }

    public int SupplyItemId { get; set; }

    public bool Result { get; set; }

    public string? Notes { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual SupplyItem SupplyItem { get; set; } = null!;
}
