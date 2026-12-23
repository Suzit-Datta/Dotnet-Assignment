using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.FoodItem
{
    public class UpdateFoodItemDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name is too long")]
        public required string Name { get; set; }

        [Range(0.01, 999999.99, ErrorMessage = "Price must be between 0.01 and 999999.99")]
        public decimal Price { get; set; }

        [MaxLength(500, ErrorMessage = "Description is too long")]
        public string? Description { get; set; }
    }
}
