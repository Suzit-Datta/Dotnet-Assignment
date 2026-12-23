using CampusCafe.DAL.Models;
using CampusCafe.DTOs.Cafe;
using CampusCafe.DTOs.FoodItem;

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
        }
    }
}
