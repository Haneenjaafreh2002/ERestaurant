using MyProject.Infrastructure.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyProject.Application.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailWithRoleAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(User user);
        Task<IEnumerable<User>> GetAllAdminsAsync();
        Task<IEnumerable<User>> GetAllAsync();
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
        

    }
}