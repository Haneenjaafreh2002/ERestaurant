using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.DTOs.Auth;
using MyProject.Application.DTOs;
using MyProject.Application.Interfaces;

namespace MyProject.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Authorize] 
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

     
        [AllowAnonymous] 
        [HttpPost("admin/login")]
        public async Task<IActionResult> AdminLogin([FromBody] LoginDto dto)
        {
            var result = await _authService.AdminLoginAsync(dto);

            if (result == null)
                return Unauthorized(new
                {
                    message = "Invalid email or password, or account is inactive"
                });

            return Ok(result);
        }

        
        [AllowAnonymous] 
        [HttpPost("customer/login")]
        public async Task<IActionResult> CustomerLogin([FromBody] LoginDto dto)
        {
            var result = await _authService.CustomerLoginAsync(dto);

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(result);
        }

       
        [AllowAnonymous] 
        [HttpPost("customer/register")]
        public async Task<IActionResult> CustomerRegister([FromBody] RegisterDto dto)
        {
            var result = await _authService.CustomerRegisterAsync(dto);
            return Created("", result);
        }
    }
}
