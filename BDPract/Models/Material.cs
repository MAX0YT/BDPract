using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class Material
{
    public int MaterialId { get; set; }

    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public string? Probe { get; set; }

    public int UnitId { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal? Quantity { get; set; }

    public virtual MaterialCategory Category { get; set; } = null!;

    public virtual ICollection<InventoryAuditMaterial> InventoryAuditMaterials { get; set; } = new List<InventoryAuditMaterial>();

    public virtual ICollection<MaterialSupplier> MaterialSuppliers { get; set; } = new List<MaterialSupplier>();

    public virtual ICollection<OrderMaterial> OrderMaterials { get; set; } = new List<OrderMaterial>();

    public virtual ICollection<SupplyItem> SupplyItems { get; set; } = new List<SupplyItem>();

    public virtual Unit Unit { get; set; } = null!;
}
