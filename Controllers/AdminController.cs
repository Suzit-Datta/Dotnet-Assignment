using AutoMapper;
using CampusCafe.BLL.Services;
using CampusCafe.DTOs.Cafe;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusCafe.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ICafeService _cafeService;
        private readonly IMapper _mapper;
        public AdminController(ICafeService cafeService, IMapper mapper)
        {
            _cafeService = cafeService;
            _mapper = mapper;
        }

        [HttpGet("cafes/pending")]
        public async Task<IActionResult> GetPendingCafes()
        {
            var cafes = await _cafeService.GetCafes();
            var pendingCafes = cafes.Where(c => !c.IsApproved);
            return Ok(_mapper.Map<List<CafeResponseDto>>(pendingCafes));
        }

        [HttpPut("cafes/{id:guid}/approve")]
        public async Task<IActionResult> ApproveCafe(Guid id)
        {
            return await _cafeService.ApproveCafe(id) ? NoContent() : NotFound();
        }
    }
}
