using AutoMapper;
using CampusCafe.BLL.Services;
using CampusCafe.DAL.Models;
using CampusCafe.DTOs.FoodItem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusCafe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodItemController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IFoodItemService _foodItemService;
        public FoodItemController(IFoodItemService foodItemService, IMapper mapper)
        {
            _foodItemService = foodItemService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllFoodItems()
        {
            var foodItems = await _foodItemService.GetAllFoodItems();
            return Ok(_mapper.Map<List<FoodItemResponseDto>>(foodItems));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetFoodItemById(Guid id)
        {
            var foodItem = await _foodItemService.GetFoodItemById(id);
            if (foodItem is null)
            {
                return NotFound(new { message = "Food item not found." });
            }

            return Ok(_mapper.Map<FoodItemResponseDto>(foodItem));
        }

        [HttpGet("cafe/{cafeId:guid}")]
        public async Task<IActionResult> GetFoodItemsByCafe(Guid cafeId)
        {
            var foodItems = await _foodItemService.GetFoodItemsByCafeId(cafeId);
            return Ok(_mapper.Map<List<FoodItemResponseDto>>(foodItems));
        }

        
        [Authorize(Roles = "Cafe")]
        [HttpPost("cafe/fooditems")]
        public async Task<IActionResult> CreateFoodItem(CreateFoodItemDto dto)
        {
            var cafeId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                var foodItem = await _foodItemService.CreateFoodItem(cafeId, _mapper.Map<FoodItem>(dto));
                return StatusCode(StatusCodes.Status201Created, _mapper.Map<FoodItemResponseDto>(foodItem));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Cafe")]
        [HttpPut("cafe/fooditems/{id:guid}")]
        public async Task<IActionResult> UpdateFoodItem(Guid id, UpdateFoodItemDto dto)
        {
            var cafeId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existingFoodItem = await _foodItemService.GetFoodItemById(id);

            // A cafe can only edit its own items
            if (existingFoodItem is null || existingFoodItem.CafeId != cafeId)
            {
                return NotFound(new { message = "Food item not found." });
            }

            var updatedFoodItem = await _foodItemService.UpdateFoodItem(id, _mapper.Map<FoodItem>(dto));
            return Ok(_mapper.Map<FoodItemResponseDto>(updatedFoodItem));
        }

        [Authorize(Roles = "Cafe")]
        [HttpDelete("cafe/fooditems/{id:guid}")]
        public async Task<IActionResult> DeleteFoodItem(Guid id)
        {
            var cafeId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var foodItem = await _foodItemService.GetFoodItemById(id);

            if (foodItem is null || foodItem.CafeId != cafeId)
            {
                return NotFound(new { message = "Food item not found." });
            }

            try
            {
                await _foodItemService.DeleteFoodItem(id);
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "This food item has been ordered, so it can't be deleted." });
            }
        }

    }


}
