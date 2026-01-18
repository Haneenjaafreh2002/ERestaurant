using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.DTOs
{
    public class AdminOrderDto
    {
        public string OrderNumber { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
