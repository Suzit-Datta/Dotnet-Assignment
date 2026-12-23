using CampusCafe.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusCafe.BLL.Services
{
    public interface IProfileService
    {
        Task<Profile?> GetProfileById(Guid id);
        Task<Profile?> GetProfileByAdminId(Guid adminId);
        Task<Profile?> GetProfileByCafeId(Guid cafeId);
        Task<Profile?> GetProfileByCustomerId(Guid customerId);
        Task<Profile> CreateProfile(Profile profile);
        Task<Profile?> UpdateProfile(Guid id, Profile profile);
        Task<bool> DeleteProfile(Guid id);
    }
}
