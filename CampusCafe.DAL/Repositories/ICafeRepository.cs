using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.DAL.Repositories
{
    public interface ICafeRepository
    {
        Task<IEnumerable<Cafe>> GetCafes();
        Task<Cafe?> GetCafeById(Guid id);
        Task<Cafe?> GetCafeByEmail(string email);
        Task CreateCafe(Cafe cafe);
        Task UpdateCafe(Cafe cafe);
    }
}
