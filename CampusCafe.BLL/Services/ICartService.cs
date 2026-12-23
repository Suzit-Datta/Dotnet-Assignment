using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface ICartService
    {
        Task<Cart?> GetCartByCustomerId(Guid customerId);
        Task<Cart> CreateCart(Guid customerId);
        Task<bool> DeleteCart(Guid id);
    }
}
