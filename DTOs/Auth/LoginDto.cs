using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public required string Password { get; set; }

        // Admins, cafes and customers are in separate tables, so login needs to know which one to check
        [Required(ErrorMessage = "Role is required")]
        [RegularExpression("^(Admin|Cafe|Customer)$", ErrorMessage = "Role must be Admin, Cafe or Customer")]
        public required string Role { get; set; }
    }
}
