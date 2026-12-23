using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface ICartItemService
    {
        Task<List<CartItem>> GetCartItemsByCartId(Guid cartId);
        Task<CartItem> AddCartItem(Guid cartId, Guid foodItemId, int quantity);
        Task<CartItem?> UpdateQuantity(Guid id, int quantity);
        Task<bool> DeleteCartItem(Guid id);
    }
}
