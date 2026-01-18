using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class CustomerAddress
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public string? BuildingNumber { get; set; }

    public virtual Customer Customer { get; set; } = null!;
}
