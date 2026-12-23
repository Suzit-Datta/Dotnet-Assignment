using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface ICartItemRepository
    {
        Task<CartItem?> GetCartItemById(Guid id);
        Task<CartItem?> GetCartItem(Guid cartId, Guid foodItemId);
        Task<List<CartItem>> GetCartItemsByCartId(Guid cartId);
        Task CreateCartItem(CartItem cartItem);
        Task UpdateCartItem(CartItem cartItem);
        Task DeleteCartItem(CartItem cartItem);
    }
}
