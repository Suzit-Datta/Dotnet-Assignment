namespace CampusCafe.DTOs.Order
{
    public class OrderItemResponseDto
    {
        public Guid Id { get; set; }
        public Guid FoodItemId { get; set; }
        public string FoodItemName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
