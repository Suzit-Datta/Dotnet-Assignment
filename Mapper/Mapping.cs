using CampusCafe.DAL.Models;
using CampusCafe.DTOs.Cafe;

namespace CampusCafe.Mapper
{
    public class Mapping : AutoMapper.Profile
    {
        public Mapping()
        {
            CreateMap<Cafe, CafeResponseDto>();
        }
    }
}
