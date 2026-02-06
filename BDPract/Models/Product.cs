using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int ProductCategoryId { get; set; }

    public int? ProductMaterialId { get; set; }

    public string? Probe { get; set; }

    public decimal? Weight { get; set; }

    public string? Stones { get; set; }

    public int? ManufacturerId { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal? Discount { get; set; }

    public int? Quantity { get; set; }

    public virtual ICollection<InventoryAuditProduct> InventoryAuditProducts { get; set; } = new List<InventoryAuditProduct>();

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ProductCategory ProductCategory { get; set; } = null!;

    public virtual ProductMaterial? ProductMaterial { get; set; }
}
