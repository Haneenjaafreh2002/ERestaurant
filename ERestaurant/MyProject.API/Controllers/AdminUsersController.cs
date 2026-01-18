using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using MyProject.Application.DTOs.Admin;
using MyProject.Application.Interfaces;

namespace AdminServer.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin")]
    public class AdminUserController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;

        public AdminUserController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllAdmins()
        {
            var admins = await _adminUserService.GetAllAdminsAsync();
            var result = admins.Select(a => new { a.Id, a.FullName, a.Email, Role = new { a.Role.Id, a.Role.Name } });
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminDto dto)
        {
            try
            {
                var admin = await _adminUserService.CreateAdminAsync(dto);
                var result = new { admin.Id, admin.FullName, admin.Email, Role = new { admin.Role.Id, admin.Role.Name } };
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message,
                inner = ex.InnerException?.Message});
            }
        }
       
        [HttpPatch("{id}/enable")]
        public async Task<IActionResult> EnableAdmin(int id)
        {
            try
            {
                await _adminUserService.EnableAdminAsync(id);
                return Ok(new { message = "Admin enabled successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPatch("{id}/disable")]
        public async Task<IActionResult> DisableAdmin(int id)
        {
            try
            {
                await _adminUserService.DisableAdminAsync(id);
                return Ok(new { message = "Admin disabled successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdmin(int id)
        {
            await _adminUserService.DeleteAdminAsync(id);
            return Ok(new { message = "Admin deleted (deactivated) successfully" });
        }
    }
}