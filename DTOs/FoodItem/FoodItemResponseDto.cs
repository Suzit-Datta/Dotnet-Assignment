namespace CampusCafe.DTOs.FoodItem
{
    public class FoodItemResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public bool IsApproved { get; set; }
        public Guid CafeId { get; set; }
    }
}
