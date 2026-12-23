using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface ICartRepository
    {
        Task<Cart?> GetCartById(Guid id);
        Task<Cart?> GetCartByCustomerId(Guid customerId);
        Task CreateCart(Cart cart);
        Task DeleteCart(Cart cart);
    }
}
