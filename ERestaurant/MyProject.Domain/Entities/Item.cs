using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class Item
{
    public int Id { get; set; }

    public string NameEn { get; set; } = null!;

    public string NameAr { get; set; } = null!;

    public string? DescriptionEn { get; set; }

    public string? DescriptionAr { get; set; }

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public bool IsMeal { get; set; }

    public bool IsAvailable { get; set; }

    public DateTime CreatedAt { get; set; }
  

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<ItemImage> ItemImages { get; set; } = new List<ItemImage>();

    public virtual ICollection<ItemIngredient> ItemIngredients { get; set; } = new List<ItemIngredient>();

    public virtual ICollection<MealItem> MealItemItems { get; set; } = new List<MealItem>();

    public virtual ICollection<MealItem> MealItemMeals { get; set; } = new List<MealItem>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
