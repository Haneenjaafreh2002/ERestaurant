using MyProject.Application.Interfaces.Repositories;
using MyProject.Application.Repositories;
using MyProject.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.Services
{
    public class UserService
    {
        private readonly IGenericRepository<User> _repo;

        public UserService(IGenericRepository<User> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<User>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<User?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(User user, string password)
        {
            SetPassword(user, password);
            await _repo.AddAsync(user); 
        }

        public async Task UpdateAsync(User user, string? newPassword = null)
        {
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                SetPassword(user, newPassword);
            }

            _repo.Update(user);              
            await _repo.SaveChangesAsync();  
        }



        public async Task DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity != null)
                _repo.Delete(entity); 
        }

        
        private void SetPassword(User user, string password)
        {
            using var hmac = new HMACSHA512();
            user.PasswordSalt = hmac.Key;
            user.PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }
}
