using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;

namespace CampusCafe.BLL.Services
{
    public interface ICafeService
    {
        Task<IEnumerable<Cafe>> GetUsers();
        Task CreateUser(Cafe user);
    }
}
