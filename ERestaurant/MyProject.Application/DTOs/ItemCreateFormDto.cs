using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
namespace MyProject.Application.DTOs
{
    public class ItemCreateFormDto
    {
        public string NameEn { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public bool IsMeal { get; set; }
        public bool IsAvailable { get; set; }

       public List<IFormFile>? Images { get; set; }
    }
}
