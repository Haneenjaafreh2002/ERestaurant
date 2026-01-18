using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class Order
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = null!;

    public int CustomerId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? DeliveryDate { get; set; }

    public string? Notes { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }
    public string DeliveryType { get; set; } = null!; 
    public string PhoneNumber { get; set; } = null!;

    public string? DeliveryLocation { get; set; }


    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
