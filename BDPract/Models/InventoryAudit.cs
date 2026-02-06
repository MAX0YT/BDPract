using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class InventoryAudit
{
    public int InventoryAuditId { get; set; }

    public DateOnly Date { get; set; }

    public int AdminId { get; set; }

    public string? Notes { get; set; }

    public virtual User Admin { get; set; } = null!;

    public virtual ICollection<InventoryAuditMaterial> InventoryAuditMaterials { get; set; } = new List<InventoryAuditMaterial>();

    public virtual ICollection<InventoryAuditProduct> InventoryAuditProducts { get; set; } = new List<InventoryAuditProduct>();
}
