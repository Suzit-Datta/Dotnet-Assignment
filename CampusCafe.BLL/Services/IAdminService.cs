using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface IAdminService
    {
        Task<Admin?> GetAdminById(Guid id);
        Task<Admin?> GetAdminByEmail(string email);
        Task<Admin> CreateAdmin(Admin admin);
        Task<Admin?> UpdateAdmin(Guid id, Admin admin);
        
    }
}
