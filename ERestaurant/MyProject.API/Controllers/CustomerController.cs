using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.DTOs;
using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize(Roles = "Admin,SuperAdmin")] 
    public class CustomersController : ControllerBase
    {
        private readonly IGenericRepository<Customer> _repo;

        public CustomersController(IGenericRepository<Customer> repo)
        {
            _repo = repo;
        }

      
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _repo.GetAllAsync();
            return Ok(customers);
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _repo.GetByIdAsync(id);
            if (customer == null)
                return NotFound();

            return Ok(customer);
        }

       
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            byte[] passwordHash, passwordSalt;
            CreatePasswordHash(dto.Password, out passwordHash, out passwordSalt);

            var customer = new Customer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = Convert.ToBase64String(passwordHash),
                PasswordSalt = Convert.ToBase64String(passwordSalt),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(customer);
            return Ok(customer);
        }

    
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            var customer = await _repo.GetByIdAsync(id);
            if (customer == null)
                return NotFound();

            customer.FullName = dto.FullName;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.IsActive = dto.IsActive;

            _repo.Update(customer);
            return NoContent();
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _repo.GetByIdAsync(id);
            if (customer == null)
                return NotFound();

            _repo.Delete(customer);
            return NoContent();
        }

     
        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new System.Security.Cryptography.HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(
                System.Text.Encoding.UTF8.GetBytes(password)
            );
        }
    }
}
