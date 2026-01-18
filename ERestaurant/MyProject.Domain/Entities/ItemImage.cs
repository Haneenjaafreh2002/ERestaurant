using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class ItemImage
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public string ImageUrl { get; set; } = null!;

    public bool IsDefault { get; set; }

    public virtual Item Item { get; set; } = null!;
}
