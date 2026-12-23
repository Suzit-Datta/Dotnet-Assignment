using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface IFoodItemRepository
    {
        Task<FoodItem?> GetFoodItemById(Guid id);
        Task<List<FoodItem>> GetAllFoodItems();
        Task<List<FoodItem>> GetFoodItemsByCafeId(Guid cafeId);
        Task CreateFoodItem(FoodItem foodItem);
        Task UpdateFoodItem(FoodItem foodItem);
        Task DeleteFoodItem(FoodItem foodItem);
    }
}
