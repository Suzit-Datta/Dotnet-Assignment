using System;
using System.Collections.Generic;
using System.Text;
using CampusCafe.DAL.Models;
using CampusCafe.DAL.Repositories;

namespace CampusCafe.BLL.Services
{
    public class UserService : ICafeService
    {
        private readonly ICafeRepository _repo;
        public UserService(ICafeRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Cafe>> GetCafes()
        {
            return await _repo.GetCafes();
        }

        public async Task CreateCafe(Cafe user)
        {
            await _repo.CreateCafe(user);
        }

    }
}
