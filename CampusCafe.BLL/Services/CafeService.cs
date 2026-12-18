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
        public async Task<IEnumerable<Cafe>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task CreateUser(Cafe user)
        {
            await _repo.CreateUser(user);
        }

    }
}
