using MyProject.Application.DTOs.Admin;
using MyProject.Infrastructure.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyProject.Application.Interfaces
{
    public interface IAdminUserService
    {
        Task<User> CreateAdminAsync(CreateAdminDto dto);
        Task<IEnumerable<User>> GetAllAdminsAsync();
        Task DeleteAdminAsync(int adminId);
        Task EnableAdminAsync(int adminId);
        Task DisableAdminAsync(int adminId);
    }
}