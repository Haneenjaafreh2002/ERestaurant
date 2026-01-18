using MyProject.Application.DTOs;
using MyProject.Application.ViewModels;
using MyProject.Application.Interfaces;
using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace MyProject.Application.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardDataAsync(string role);
    }

    public class DashboardService : IDashboardService
    {
        private readonly IGenericRepository<User> _userRepo;
        private readonly IGenericRepository<Customer> _customerRepo;
        private readonly IGenericRepository<Review> _reviewRepo;
        private readonly IOrderService _orderService;

        public DashboardService(
            IGenericRepository<User> userRepo,
            IGenericRepository<Customer> customerRepo,
            IGenericRepository<Review> reviewRepo,
            IOrderService orderService)
        {
            _userRepo = userRepo;
            _customerRepo = customerRepo;
            _reviewRepo = reviewRepo;
            _orderService = orderService;
        }

        public async Task<DashboardViewModel> GetDashboardDataAsync(string role)
        {
            
            var allUsers = await _userRepo.GetAllAsync();


            var allCustomers = (await _customerRepo.GetAllAsync())
                               .Where(c => c.IsActive || !c.IsActive) 
                               .ToList();

            var allReviews = await _reviewRepo.GetAllAsync();

            int totalUsers = allUsers.Count();
            int activeUsers = allUsers.Count(u => u.IsActive);

            
            int totalCustomers = allCustomers.Count();               
            int activeCustomers = allCustomers.Count(c => c.IsActive); 

            int totalOrders = await _orderService.GetTotalOrdersAsync();
            decimal totalRevenue = await _orderService.GetTotalRevenueAsync();

            var dashboard = new DashboardViewModel
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                TotalCustomers = totalCustomers,
                ActiveCustomers = activeCustomers,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue
            };

            if (role == "SuperAdmin")
            {
                dashboard.RecentReviews = allReviews
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(5)
                    .Select(r => new ReviewInfoDto
                    {
                        CustomerName = r.Order.Customer.FullName,
                        OrderNumber = r.Order.OrderNumber,
                        Rating = r.Rating ?? 0,
                        Feedback = r.Feedback
                    }).ToList();

                dashboard.TopSellingItems = (await _orderService.GetTopItemsAsync(5)).ToList();
                dashboard.RecentOrders = (await _orderService.GetRecentOrdersAsync(5)).ToList();
            }
            else if (role == "Admin")
            {
                dashboard.RecentReviews = null;
                dashboard.TopSellingItems = null;

                dashboard.RecentAdminOrders = (await _orderService.GetRecentOrdersAsync(5))
                    .Select(o => new AdminOrderDto
                    {
                        OrderNumber = o.OrderNumber,
                        TotalPrice = o.TotalPrice
                    })
                    .ToList();
            }

            return dashboard;
        }
    }
}
