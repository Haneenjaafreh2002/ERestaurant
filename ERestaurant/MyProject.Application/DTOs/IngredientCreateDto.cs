using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.DTOs
{
    public class IngredientCreateDto
    {
        public string NameEn { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string Unit { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
