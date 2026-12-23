using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface IOrderItemService
    {
        Task<OrderItem?> GetOrderItemById(Guid id);
        Task<List<OrderItem>> GetOrderItemsByOrderId(Guid orderId);
    }
}
