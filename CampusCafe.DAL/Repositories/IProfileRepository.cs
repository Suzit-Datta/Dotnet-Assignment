using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.DAL.Repositories
{
    public interface IProfileRepository
    {
        Task<Profile?> GetProfileById(Guid id);
        Task<Profile?> GetProfileByAdminId(Guid adminId);
        Task<Profile?> GetProfileByCafeId(Guid cafeId);
        Task<Profile?> GetProfileByCustomerId(Guid customerId);
        Task CreateProfile(Profile profile);
        Task UpdateProfile(Profile profile);
        Task DeleteProfile(Profile profile);
    }
}
