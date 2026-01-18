using MyProject.Application.DTOs.Admin;
using MyProject.Application.Interfaces;
using MyProject.Application.Repositories;
using MyProject.Infrastructure.Entities;
using System.Security.Cryptography;
using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyProject.Application.Interfaces.Repositories;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MyProject.Application.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IGenericRepository<Role> _roleRepo;

        public AdminUserService(IUserRepository userRepo, IGenericRepository<Role> roleRepo)
        {
            _userRepo = userRepo;
            _roleRepo = roleRepo;
        }


        public async Task<User> CreateAdminAsync(CreateAdminDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new Exception("All fields are required");
            }

           
            if (!IsValidEmail(dto.Email))
                throw new Exception("Invalid email format");

            if (await _userRepo.EmailExistsAsync(dto.Email))
                throw new Exception("Email already exists");

           
            if (!IsValidPassword(dto.Password))
                throw new Exception("Password must be at least 8 characters and contain uppercase, lowercase, number, and special character");

            
            var roles = await _roleRepo.GetAllAsync();
            var adminRole = roles.FirstOrDefault(r => r.Name == "Admin");
            if (adminRole == null)
            {
                adminRole = new Role
                {
                    Name = "Admin",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                await _roleRepo.AddAsync(adminRole);
            }

           
            using var hmac = new HMACSHA256();
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password)),
                PasswordSalt = hmac.Key,
                RoleId = adminRole.Id,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _userRepo.AddAsync(user);
            return user;
        }

        private bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true; 
            }

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        public async Task<IEnumerable<User>> GetAllAdminsAsync()
        {
            return await _userRepo.GetAllAdminsAsync();
        }
        public async Task DeleteAdminAsync(int adminId)
        {
            var admins = await _userRepo.GetAllAdminsAsync();
            var admin = admins.FirstOrDefault(a => a.Id == adminId);

            if (admin == null)
                throw new Exception("Admin not found");

            await _userRepo.DeleteAsync(admin); 
        }



        public async Task EnableAdminAsync(int adminId)
        {
            var admins = await _userRepo.GetAllAdminsAsync();
            var admin = admins.FirstOrDefault(a => a.Id == adminId);

            if (admin == null) throw new Exception("Admin not found");

            admin.IsActive = true;
            await _userRepo.UpdateAsync(admin);
        }

        public async Task DisableAdminAsync(int adminId)
        {
            var admins = await _userRepo.GetAllAdminsAsync();
            var admin = admins.FirstOrDefault(a => a.Id == adminId);

            if (admin == null) throw new Exception("Admin not found");

            admin.IsActive = false;
            await _userRepo.UpdateAsync(admin);
        }



    }
}