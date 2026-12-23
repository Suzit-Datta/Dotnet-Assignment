using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Cafe
{
    public class UpdateCafeDto
    {
        [Required(ErrorMessage = "Cafe Name is required")]
        [MaxLength(25, ErrorMessage = "Cafe Name is too long")]
        public required string CafeName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        // Leave both empty to keep the current password
        public string? CurrentPassword { get; set; }

        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long")]
        public string? NewPassword { get; set; }
    }
}
