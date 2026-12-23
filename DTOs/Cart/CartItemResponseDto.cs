namespace CampusCafe.DTOs.Cart
{
    public class CartItemResponseDto
    {
        public Guid Id { get; set; }
        public Guid FoodItemId { get; set; }
        public string FoodItemName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
