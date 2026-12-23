using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Customer
{
    public class UpdateCustomerDto
    {
        [Required(ErrorMessage = "Customer name is required")]
        [MaxLength(50, ErrorMessage = "Customer name is too long")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        [MaxLength(10, ErrorMessage = "Student ID is too long")]
        public required string StudentId { get; set; }

        // Leave both empty to keep the current password
        public string? CurrentPassword { get; set; }

        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long")]
        public string? NewPassword { get; set; }
    }
}
