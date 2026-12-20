using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.BLL.Services
{
    public interface ICafeService
    {
        Task<IEnumerable<Cafe>> GetCafes();
        Task CreateCafe(Cafe cafe);
    }
}
