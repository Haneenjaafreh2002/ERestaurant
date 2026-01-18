using System.Collections.Generic;
using MyProject.Application.DTOs;

namespace MyProject.Application.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }


        public List<OrderInfoDto> RecentOrders { get; set; }
        public List<TopItemDto> TopSellingItems { get; set; }
        public List<ReviewInfoDto> RecentReviews { get; set; }

        
        public List<AdminOrderDto> RecentAdminOrders { get; set; }
    }
}