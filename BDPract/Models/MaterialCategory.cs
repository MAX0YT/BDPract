using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class MaterialCategory
{
    public int MaterialCategoryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
}
