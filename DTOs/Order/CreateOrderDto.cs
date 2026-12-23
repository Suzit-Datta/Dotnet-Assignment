namespace CampusCafe.DTOs.Order
{
    // Items come from the customer's cart, and the customer comes from the login
    public class CreateOrderDto
    {
        public Guid CafeId { get; set; }
    }
}
