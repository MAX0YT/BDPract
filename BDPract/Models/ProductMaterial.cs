using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class ProductMaterial
{
    public int ProductMaterialId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
