using CampusCafe.BLL.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using CampusCafe.DAL;

namespace CampusCafe.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<ICafeService, CafeService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IFoodItemService, FoodItemService>();
            services.AddScoped<IOrderService, OrderService>();
            return services;
        }
    }

}
