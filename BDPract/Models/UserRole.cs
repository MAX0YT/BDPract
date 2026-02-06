using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class UserRole
{
    public int RoleId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
