using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class ProductQualityCheck
{
    public int ProductQualityCheckId { get; set; }

    public DateOnly CheckDate { get; set; }

    public int AdminId { get; set; }

    public int OrderId { get; set; }

    public bool Result { get; set; }

    public string? Notes { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
