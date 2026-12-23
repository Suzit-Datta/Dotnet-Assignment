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
        public AdminController(ICafeService cafeService)
        {
            _cafeService = cafeService;
        }

        [HttpGet("cafes/pending")]
        public async Task<IActionResult> GetPendingCafes()
        {
            var cafes = await _cafeService.GetCafes();
            return Ok(cafes.Where(c => !c.IsApproved).Select(c => new CafeResponseDto
            {
                Id = c.Id,
                CafeName = c.CafeName,
                Email = c.Email,
                IsApproved = c.IsApproved
            }));
        }

        [HttpPut("cafes/{id:guid}/approve")]
        public async Task<IActionResult> ApproveCafe(Guid id)
        {
            return await _cafeService.ApproveCafe(id) ? NoContent() : NotFound();
        }
    }
}
