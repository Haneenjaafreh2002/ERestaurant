using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProject.Application.DTOs.Admin
{
    public class CreateRoleDto
    {
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }


    public class UpdateRoleDto
    {
        
        public bool IsActive { get; set; }
    }
    public class RoleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        public int UsersCount { get; set; }
    }
    public class ActionResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
    }
}
