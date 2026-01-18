using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace MyProject.Application.DTOs.Admin
{
    public class CreateAdminDto
    {
        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress(ErrorMessage = "Email is not valid")]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = null!;

        public bool IsValidPassword()
        {
            var pattern = @"^(?=.[a-z])(?=.[A-Z])(?=.\d)(?=.[\W_]).{8,}$";
            return Regex.IsMatch(Password, pattern);
        }
    }
}