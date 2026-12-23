using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.BLL.Services
{
    public interface ICafeService
    {
        Task<IEnumerable<Cafe>> GetCafes();
        Task<Cafe?> GetCafeById(Guid id);
        Task<Cafe?> GetCafeByEmail(string email);
        Task<Cafe> CreateCafe(Cafe cafe);
        Task<Cafe?> UpdateCafe(Guid id, Cafe updatedCafe);
        Task<bool> ApproveCafe(Guid id);
    }
}
