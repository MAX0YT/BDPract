using System;
using System.Collections.Generic;

namespace BDPract.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int TypeId { get; set; }

    public int ClientId { get; set; }

    public int ManagerId { get; set; }

    public int? MasterId { get; set; }

    public int OrderStatusId { get; set; }

    public DateOnly DateCreated { get; set; }

    public DateOnly? DateExpected { get; set; }

    public DateOnly? DateCompleted { get; set; }

    public string? DeliveryAddress { get; set; }

    public decimal? Prepayment { get; set; }

    public decimal? ManagerDiscount { get; set; }

    public string? Notes { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual User Manager { get; set; } = null!;

    public virtual User? Master { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<OrderMaterial> OrderMaterials { get; set; } = new List<OrderMaterial>();

    public virtual OrderStatus OrderStatus { get; set; } = null!;

    public virtual ICollection<ProductQualityCheck> ProductQualityChecks { get; set; } = new List<ProductQualityCheck>();

    public virtual OrderType Type { get; set; } = null!;
}
