using MyProject.Application.DTOs.Admin;
using MyProject.Application.Interfaces.Repositories;
using MyProject.Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyProject.Application.Services
{
    public class RoleService
    {
        private readonly IGenericRepository<Role> _roleRepo;
        private readonly IGenericRepository<User> _userRepo;

        public RoleService(IGenericRepository<Role> roleRepo, IGenericRepository<User> userRepo)
        {
            _roleRepo = roleRepo;
            _userRepo = userRepo;
        }

        public async Task<IEnumerable<RoleResponseDto>> GetAllAsync()
        {
            var roles = await _roleRepo.GetAllAsync(r => r.Users, r => r.Permissions);
            return roles.Select(r => new RoleResponseDto
            {
                Id = r.Id,
                Name = r.Name,
                IsActive = r.IsActive,
                UsersCount = r.Users.Count
            });
        }

        public async Task<RoleResponseDto?> GetByIdAsync(int id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) return null;

            return new RoleResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                IsActive = role.IsActive,
                UsersCount = role.Users.Count
            };
        }

        public async Task<RoleResponseDto> CreateAsync(CreateRoleDto dto)
        {
            var role = new Role
            {
                Name = dto.Name,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };
            await _roleRepo.AddAsync(role);

            return new RoleResponseDto
            {
                Id = role.Id,
                Name = role.Name,
                IsActive = role.IsActive,
                UsersCount = 0
            };
        }

        public async Task UpdateAsync(int id, UpdateRoleDto dto)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) return;

            role.IsActive = dto.IsActive;

            _roleRepo.Update(role);
        }


        public async Task EnableAsync(int id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) throw new Exception("Role not found");

            role.IsActive = true;

            _roleRepo.Update(role); 
        }

        public async Task DisableAsync(int id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) throw new Exception("Role not found");

            role.IsActive = false;

            _roleRepo.Update(role);
        }




        public async Task DeleteAsync(int id)
        {
            var role = await _roleRepo.GetByIdAsync(id);
            if (role == null) throw new Exception("Role not found");

            var users = await _userRepo.GetAllAsync(u => u.RoleId == id);
            if (users.Any()) throw new Exception("Role is assigned to users");

            _roleRepo.Delete(role);
        }
    }
}
