using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.DTOs;
using MyProject.Application.Interfaces.Repositories;
using MyProject.Application.Interfaces;
using MyProject.Infrastructure.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MyProject.Application.Helpers;
using MyProject.Application.Repositories;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IGenericRepository<Role> _roleRepo;
    private readonly IGenericRepository<Customer> _customerRepo;
    private readonly IConfiguration _config;

    public AuthService(
        IUserRepository userRepo,
        IGenericRepository<Role> roleRepo,
        IGenericRepository<Customer> customerRepo,
        IConfiguration config)
    {
        _userRepo = userRepo;
        _roleRepo = roleRepo;
        _customerRepo = customerRepo;
        _config = config;
    }


    public async Task<AuthResponseDto?> AdminLoginAsync(LoginDto dto)
    {
        var user = await _userRepo.GetByEmailWithRoleAsync(dto.Email);

        if (user == null)
            return null;

     
        if (user.Role == null || (user.Role.Name != "SuperAdmin" && user.Role.Name != "Admin"))
            return null;

      
        if (!user.IsActive)
            return null; 

        using var hmac = new HMACSHA512(user.PasswordSalt);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dto.Password));

        if (!hash.SequenceEqual(user.PasswordHash))
            return null;

        return GenerateAuthResponse(user);
    }


    public async Task<AuthResponseDto> CustomerLoginAsync(LoginDto dto)
    {
        var user = await _userRepo.GetByEmailWithRoleAsync(dto.Email);

        if (user == null || user.Role.Name == "SuperAdmin")
            throw new Exception("Invalid credentials");

        if (!VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
            throw new Exception("Invalid credentials");

        return GenerateAuthResponse(user);
    }


    public async Task<AuthResponseDto> CustomerRegisterAsync(RegisterDto dto)
    {
        if (!ValidationHelper.IsValidEmail(dto.Email))
            throw new Exception("Invalid email format");

        if (!ValidationHelper.IsValidPassword(dto.Password))
            throw new Exception("Password must be at least 8 characters and contain uppercase, lowercase, number, and special character");

        if (await _userRepo.EmailExistsAsync(dto.Email))
            throw new Exception("Email already exists");

        var roles = await _roleRepo.GetAllAsync();
        var customerRole = roles.First(r => r.Name == "Customer");

        
        CreatePasswordHash(dto.Password, out var hash, out var salt);

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = hash,
            PasswordSalt = salt,
            RoleId = customerRole.Id,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepo.AddAsync(user);
        user.Role = customerRole;

   
        var customer = new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            PasswordHash = Convert.ToBase64String(hash),  
            PasswordSalt = Convert.ToBase64String(salt), 
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _customerRepo.AddAsync(customer);

        return GenerateAuthResponse(user);
    }






    private void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
    {
        using var hmac = new HMACSHA512();
        salt = hmac.Key;
        hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPassword(string password, byte[] hash, byte[] salt)
    {
        using var hmac = new HMACSHA512(salt);
        var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computed.SequenceEqual(hash);
    }

    private AuthResponseDto GenerateAuthResponse(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.Name)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            RoleName = user.Role.Name,
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }
}
