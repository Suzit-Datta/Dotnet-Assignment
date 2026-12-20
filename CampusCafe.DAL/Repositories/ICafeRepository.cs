using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.DAL.Repositories
{
    public interface ICafeRepository
    {
        Task<IEnumerable<Cafe>> GetCafes();

        Task CreateCafe(Cafe cafe);

    }
}
