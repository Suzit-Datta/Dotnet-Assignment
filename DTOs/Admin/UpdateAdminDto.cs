using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Admin
{
    public class UpdateAdminDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name is too long")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(150, ErrorMessage = "Email is too long")]
        public required string Email { get; set; }

        // Leave both empty to keep the current password
        public string? CurrentPassword { get; set; }

        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long")]
        public string? NewPassword { get; set; }
    }
}
