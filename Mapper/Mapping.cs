using CampusCafe.DAL.Models;
using CampusCafe.DTOs.Cafe;
using CampusCafe.DTOs.Cart;
using CampusCafe.DTOs.FoodItem;
using CampusCafe.DTOs.Order;

namespace CampusCafe.Mapper
{
    public class Mapping : AutoMapper.Profile
    {
        public Mapping()
        {
            CreateMap<Cafe, CafeResponseDto>();

            // Food items
            CreateMap<CreateFoodItemDto, FoodItem>();
            CreateMap<UpdateFoodItemDto, FoodItem>();
            CreateMap<FoodItem, FoodItemResponseDto>();

            // Cart: fields whose names differ from the model are filled in by hand
            CreateMap<Cart, CartResponseDto>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.CartItems));
            CreateMap<CartItem, CartItemResponseDto>()
                .ForMember(d => d.FoodItemName, o => o.MapFrom(s => s.FoodItem.Name))
                .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.FoodItem.Price));

            // Orders
            CreateMap<Order, OrderResponseDto>()
                .ForMember(d => d.Items, o => o.MapFrom(s => s.OrderItems));
            CreateMap<OrderItem, OrderItemResponseDto>()
                .ForMember(d => d.FoodItemName, o => o.MapFrom(s => s.FoodItem.Name));
        }
    }
}
