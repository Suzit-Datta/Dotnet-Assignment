using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface IAdminRepository
    {
        Task<Admin?> GetAdminById(Guid id);
        Task<Admin?> GetAdminByEmail(string email);
        Task CreateAdmin(Admin admin);
        Task UpdateAdmin(Admin admin);
    }
}
