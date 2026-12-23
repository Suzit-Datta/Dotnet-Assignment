using System.Security.Claims;
using AutoMapper;
using CampusCafe.BLL.Services;
using CampusCafe.DTOs.Cafe;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusCafe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CafeController : ControllerBase
    {
        private readonly ICafeService _cafeService;
        private readonly IMapper _mapper;
        public CafeController(ICafeService cafeService, IMapper mapper)
        {
            _cafeService = cafeService;
            _mapper = mapper;
        }

        [HttpGet("cafes")]
        public async Task<IActionResult> GetAllCafes()
        {
            var cafes = await _cafeService.GetCafes();
            var approvedCafes = cafes.Where(c => c.IsApproved);

            return Ok(_mapper.Map<List<CafeResponseDto>>(approvedCafes));
        }
    }
}
