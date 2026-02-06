using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BDPract.Models;

public partial class User
{
    public int UserId { get; set; }
    [Required]
    [StringLength(50)]
    public string? Name { get; set; }
    [Required]
    [StringLength(50)]
    public string? Surname { get; set; }
    [StringLength(50)]
    public string? Patronymic { get; set; }
    [Required]
    [StringLength(100)]
    public string? Login { get; set; }
    [Required]
    [StringLength(50)]
    public string? Password { get; set; }
    [Required]
    public int RoleId { get; set; }
    [Required]
    public DateOnly RegistrationDate { get; set; }
    [StringLength(20)]
    public string? Phone { get; set; }
    [StringLength(100)]
    public string? ContactEmail { get; set; }

    public decimal? MaxDiscount { get; set; }

    public virtual ICollection<InventoryAudit> InventoryAudits { get; set; } = new List<InventoryAudit>();

    public virtual ICollection<MaterialQualityCheck> MaterialQualityChecks { get; set; } = new List<MaterialQualityCheck>();

    public virtual ICollection<Order> OrderManagers { get; set; } = new List<Order>();

    public virtual ICollection<Order> OrderMasters { get; set; } = new List<Order>();

    public virtual ICollection<ProductQualityCheck> ProductQualityChecks { get; set; } = new List<ProductQualityCheck>();

    public virtual UserRole Role { get; set; } = null!;
}
