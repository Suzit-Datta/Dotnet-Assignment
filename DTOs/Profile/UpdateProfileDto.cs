using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Profile
{
    public class UpdateProfileDto
    {
        [Phone(ErrorMessage = "Invalid phone number")]
        [MaxLength(30, ErrorMessage = "Phone number is too long")]
        public string? PhoneNumber { get; set; }

        [MaxLength(300, ErrorMessage = "Address is too long")]
        public string? Address { get; set; }
    }
}
