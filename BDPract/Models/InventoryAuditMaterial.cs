using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class InventoryAuditMaterial
{
    public int InventoryAuditMaterialId { get; set; }

    public int InventoryAuditId { get; set; }

    public int MaterialId { get; set; }

    public decimal AccountedQuantity { get; set; }

    public decimal ActualQuantity { get; set; }

    public virtual InventoryAudit InventoryAudit { get; set; } = null!;

    public virtual Material Material { get; set; } = null!;
}
