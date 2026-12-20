using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CampusCafe.DTOs.Auth
{
    public class RegisterCafeDto
    {
        [Required(ErrorMessage = "Cafe Name is required")]
        [MaxLength(25, ErrorMessage = "Cafe Name is too long")]
        public required string CafeName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long")]
        public required string Password { get; set; }


    }
}
