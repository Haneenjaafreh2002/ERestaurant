using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Application.Services;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace MyProject.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,SuperAdmin")]
  
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
           
            var role = User.Claims.FirstOrDefault(c =>
                c.Type == "role" || c.Type == ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(role))
                return Unauthorized(new { message = "Role not found in token" });

            if (role != "Admin" && role != "SuperAdmin")
                return Forbid("ليس لديك صلاحية الدخول");

            var data = await _dashboardService.GetDashboardDataAsync(role);

            return Ok(data);
        }
    }
}
