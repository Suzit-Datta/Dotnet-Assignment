using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface IFoodItemService
    {
        Task<FoodItem?> GetFoodItemById(Guid id);
        Task<List<FoodItem>> GetAllFoodItems();
        Task<List<FoodItem>> GetFoodItemsByCafeId(Guid cafeId);
        Task<FoodItem> CreateFoodItem(Guid cafeId, FoodItem foodItem);
        Task<FoodItem?> UpdateFoodItem(Guid id, FoodItem foodItem);
        Task<bool> DeleteFoodItem(Guid id);
    }
}
