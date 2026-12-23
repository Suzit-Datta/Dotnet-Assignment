using System.ComponentModel.DataAnnotations;

namespace CampusCafe.DTOs.Cart
{
    public class AddToCartDto
    {
        public Guid FoodItemId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } = 1;
    }
}
