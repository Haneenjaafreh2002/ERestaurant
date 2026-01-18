using System;
using System.Collections.Generic;

namespace MyProject.Infrastructure.Entities;

public partial class Review
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int? Rating { get; set; }

    public string? Feedback { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
