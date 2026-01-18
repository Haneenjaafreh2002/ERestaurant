using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.DTOs
{
    
        public class OrderInfoDto
        {
            public string OrderNumber { get; set; }
            public string CustomerName { get; set; }
            public DateTime CreatedAt { get; set; }
            public string Status { get; set; }
            public decimal TotalPrice { get; set; }
        }

        public class TopItemDto
        {
            public string ItemName { get; set; }
            public int QuantitySold { get; set; }
        }

        public class ReviewInfoDto
        {
            public string CustomerName { get; set; }
            public string OrderNumber { get; set; }
            public int Rating { get; set; }
            public string Feedback { get; set; }
        }
    }

