using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class MealItem
{
    public int MealId { get; set; }

    public int ItemId { get; set; }

    public int Quantity { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual Item Meal { get; set; } = null!;
}
