using MyProject.Application.DTOs;
using MyProject.Infrastructure.Entities;

public interface IOrderService
{

    Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
    Task<Order> CreateAsync(OrderCreateDto dto, int customerId);

  
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task UpdateStatusAsync(int orderId, string newStatus);
  

    
    Task<int> GetTotalOrdersAsync();
    Task<decimal> GetTotalRevenueAsync();
    Task<IEnumerable<OrderInfoDto>> GetRecentOrdersAsync(int count);
    Task<IEnumerable<TopItemDto>> GetTopItemsAsync(int count);
    Task<bool> DeleteAsync(int orderId);
}
