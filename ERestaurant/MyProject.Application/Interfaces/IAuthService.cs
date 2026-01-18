using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProject.Application.DTOs;
using MyProject.Application.DTOs.Auth;
using MyProject.Infrastructure.Entities;

namespace MyProject.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> AdminLoginAsync(LoginDto dto);
        Task<AuthResponseDto> CustomerLoginAsync(LoginDto dto);
        Task<AuthResponseDto> CustomerRegisterAsync(RegisterDto dto);
    }
}
