using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class InventoryAuditProduct
{
    public int InventoryAuditProductId { get; set; }

    public int InventoryAuditId { get; set; }

    public int ProductId { get; set; }

    public int AccountedQuantity { get; set; }

    public int ActualQuantity { get; set; }

    public virtual InventoryAudit InventoryAudit { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
