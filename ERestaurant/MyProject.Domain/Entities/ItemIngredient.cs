using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class ItemIngredient
{
    public int ItemId { get; set; }

    public int IngredientId { get; set; }

    public decimal Quantity { get; set; }

    public virtual Ingredient Ingredient { get; set; } = null!;

    public virtual Item Item { get; set; } = null!;
}
