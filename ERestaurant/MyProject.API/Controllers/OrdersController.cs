using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.DTOs;
using MyProject.Application.Interfaces;
using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize] 
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;
        private readonly IGenericRepository<Customer> _customerRepo;

        public OrdersController(
            IOrderService service,
            IGenericRepository<Customer> customerRepo)
        {
            _service = service;
            _customerRepo = customerRepo;
        }

       
        [Authorize(Roles = "Customer")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized("Email not found in token");

            var customers = await _customerRepo.GetAllAsync();
            var customer = customers.FirstOrDefault(c => c.Email == userEmail);

            if (customer == null)
                return NotFound("Customer not found");

            var orders = await _service.GetByCustomerIdAsync(customer.Id);

            var result = orders.Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.Status,
                o.TotalPrice,
                o.CreatedAt,
                o.DeliveryDate,
                o.Notes,
                o.DeliveryType,
                o.DeliveryLocation,
                o.PhoneNumber
            });

            return Ok(result);
        }

      
        [Authorize(Roles = "Customer")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(userEmail))
                return BadRequest("Email not found in token");

            var customers = await _customerRepo.GetAllAsync();
            var customer = customers.FirstOrDefault(c => c.Email == userEmail);
            if (customer == null)
                return BadRequest("Customer not found");

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("Order has no items");

            var order = await _service.CreateAsync(dto, customer.Id);

            return Ok(new
            {
                order.Id,
                order.OrderNumber,
                order.Status,
                order.TotalPrice,
                order.CreatedAt,
                order.DeliveryDate,
                order.Notes,
                dto.PhoneNumber,
                DeliveryLocation = dto.DeliveryType == "Delivery"
                    ? dto.DeliveryLocation
                    : null
            });
        }

      
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _service.GetAllAsync();

            var result = orders.Select(o => new
            {
                o.Id,
                o.OrderNumber,
                o.Status,
                o.TotalPrice,
                o.CreatedAt,
                o.DeliveryDate,
                o.Notes,
                o.CustomerId,
                o.PhoneNumber,
                o.DeliveryType,
                o.DeliveryLocation
            });

            return Ok(result);
        }

       
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _service.GetByIdAsync(id);
            if (order == null) return NotFound();

            return Ok(new
            {
                order.Id,
                order.OrderNumber,
                order.Status,
                order.TotalPrice,
                order.CreatedAt,
                order.DeliveryDate,
                order.Notes,
                order.CustomerId
            });
        }

 
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromQuery] string status)
        {
            await _service.UpdateStatusAsync(id, status);
            return NoContent();
        }

   
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Order not found" });

            return Ok(new { message = "Order deleted successfully" });
        }
    }
}
