using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.DTOs
{
    public class OrderItemDto
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }


    public class OrderCreateDto
    {
       
        public List<OrderItemDto> Items { get; set; } = new();

      
        public string? Notes { get; set; }

      
        public DateTime? DeliveryDate { get; set; }
        public string DeliveryType { get; set; } = null!;

        public string? DeliveryLocation { get; set; }
        public string PhoneNumber { get; set; } = null!;

   
       

    }



 
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string? Notes { get; set; }
     
        public string? PhoneNumber { get; set; }
     

        public List<OrderItemResponseDto> Items { get; set; } = new();

     
     
    }

    public class OrderItemResponseDto
    {
        public string ItemName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
