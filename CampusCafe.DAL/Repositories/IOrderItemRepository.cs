using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface IOrderItemRepository
    {
        Task<OrderItem?> GetOrderItemById(Guid id);
        Task<List<OrderItem>> GetOrderItemsByOrderId(Guid orderId);
    }
}
