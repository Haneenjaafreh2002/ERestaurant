using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
namespace MyProject.Application.DTOs
{

    
        public class ItemCreateDto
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

    public class ItemUpdateDto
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

   
        public List<string>? ImageUrls { get; set; } = new();
    }

    public class ItemDto
    {
        public int Id { get; set; }
        public string NameEn { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public bool IsMeal { get; set; }
        public bool IsAvailable { get; set; }
        public List<string> ImageUrls { get; set; } = new List<string>();
    }


    public class ItemIngredientDto
    {
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
        public string IngredientName { get; set; } = null!;
    }
  

}










