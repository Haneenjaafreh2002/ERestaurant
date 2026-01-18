using MyProject.Application.DTOs;
using MyProject.Application.Interfaces;
using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MyProject.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<Item> _itemRepo;
        private readonly IGenericRepository<OrderItem> _orderItemRepo;
        private readonly IGenericRepository<Review> _reviewRepo;

        public OrderService(
      IGenericRepository<Order> orderRepo,
      IGenericRepository<Item> itemRepo,
      IGenericRepository<OrderItem> orderItemRepo,
      IGenericRepository<Review> reviewRepo)
        {
            _orderRepo = orderRepo;
            _itemRepo = itemRepo;
            _orderItemRepo = orderItemRepo;
            _reviewRepo = reviewRepo;
        }

   

        public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId)
        {
   
            return await _orderRepo.Query()
                .Where(o => o.CustomerId == customerId)
                .ToListAsync();
        }


        public async Task<Order> CreateAsync(OrderCreateDto dto, int customerId)
        {
            if (dto.DeliveryType == "Delivery" &&
                string.IsNullOrWhiteSpace(dto.DeliveryLocation))
            {
                throw new Exception("Delivery location is required");
            }

            var order = new Order
            {
                CustomerId = customerId,
                
                OrderNumber = $"ORD-{DateTime.Now:yyMMddHHmmss}",

                Status = "Pending",
                Notes = dto.Notes,
                DeliveryDate = dto.DeliveryDate,
                CreatedAt = DateTime.Now,

                DeliveryType = dto.DeliveryType,
                PhoneNumber = dto.PhoneNumber,

                DeliveryLocation =
                    dto.DeliveryType == "Delivery"
                        ? dto.DeliveryLocation
                        : null
            };

            decimal totalPrice = 0;

            foreach (var i in dto.Items)
            {
                var item = await _itemRepo.GetByIdAsync(i.ItemId);
                if (item == null)
                    throw new Exception($"Item {i.ItemId} not found");

                var orderItem = new OrderItem
                {
                    ItemId = item.Id,
                    Quantity = i.Quantity,
                    UnitPrice = item.Price,
                    NetPrice = item.Price * i.Quantity,
                    Order = order
                };

                totalPrice += orderItem.NetPrice;
                order.OrderItems.Add(orderItem);
            }

            order.TotalPrice = totalPrice;

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveChangesAsync();

            return order;
        }







     

        public async Task<IEnumerable<Order>> GetAllAsync()
            => await _orderRepo.GetAllAsync();

        public async Task<Order?> GetByIdAsync(int id)
            => await _orderRepo.GetByIdAsync(id);

        public async Task UpdateStatusAsync(int orderId, string newStatus)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null)
                throw new Exception($"Order with id {orderId} not found");

            order.Status = newStatus;
            _orderRepo.Update(order);
        }
        public async Task<bool> DeleteAsync(int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null) return false;

         

            _orderRepo.Delete(order);
            await _orderRepo.SaveChangesAsync();

            return true;
        }








        public async Task<int> GetTotalOrdersAsync()
        {
            var orders = await _orderRepo.GetAllAsync();
            return orders.Count();
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            var orders = await _orderRepo.GetAllAsync();
            return orders.Sum(o => o.TotalPrice);
        }

        public async Task<IEnumerable<OrderInfoDto>> GetRecentOrdersAsync(int count)
        {
            var orders = await _orderRepo.GetAllAsync();
            return orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(count)
                .Select(o => new OrderInfoDto
                {
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FullName,
                    CreatedAt = o.CreatedAt,
                    Status = o.Status,
                    TotalPrice = o.TotalPrice
                });
        }

        public async Task<IEnumerable<TopItemDto>> GetTopItemsAsync(int count)
        {
            var orders = await _orderRepo.GetAllAsync();

            return orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.Item)
                .Select(g => new TopItemDto
                {
                    ItemName = g.Key.NameEn,
                    QuantitySold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(count);
        }
    }
}
