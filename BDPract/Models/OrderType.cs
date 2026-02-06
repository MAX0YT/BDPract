using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class OrderType
{
    public int TypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
