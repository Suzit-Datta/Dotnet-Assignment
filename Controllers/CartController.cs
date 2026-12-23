using System.Security.Claims;
using AutoMapper;
using CampusCafe.BLL.Services;
using CampusCafe.DTOs.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusCafe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;
        private readonly IMapper _mapper;
        public CartController(ICartService cartService, ICartItemService cartItemService, IMapper mapper)
        {
            _cartService = cartService;
            _cartItemService = cartItemService;
            _mapper = mapper;
        }

        private Guid CustomerId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _cartService.CreateCart(CustomerId);
            return Ok(_mapper.Map<CartResponseDto>(cart));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteCart()
        {
            var cart = await _cartService.GetCartByCustomerId(CustomerId);
            if (cart is not null)
            {
                await _cartService.DeleteCart(cart.Id);
            }

            return NoContent();
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem(AddToCartDto dto)
        {
            var cart = await _cartService.CreateCart(CustomerId);

            try
            {
                await _cartItemService.AddCartItem(cart.Id, dto.FoodItemId, dto.Quantity);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

            return await GetCart();
        }

        [HttpPut("items/{cartItemId:guid}")]
        public async Task<IActionResult> UpdateItem(Guid cartItemId, UpdateCartItemDto dto)
        {
            if (!await IsInMyCart(cartItemId))
            {
                return NotFound(new { message = "Cart item not found." });
            }

            await _cartItemService.UpdateQuantity(cartItemId, dto.Quantity);
            return await GetCart();
        }

        [HttpDelete("items/{cartItemId:guid}")]
        public async Task<IActionResult> DeleteItem(Guid cartItemId)
        {
            if (!await IsInMyCart(cartItemId))
            {
                return NotFound(new { message = "Cart item not found." });
            }

            await _cartItemService.DeleteCartItem(cartItemId);
            return NoContent();
        }

        private async Task<bool> IsInMyCart(Guid cartItemId)
        {
            var cart = await _cartService.GetCartByCustomerId(CustomerId);
            return cart is not null && cart.CartItems.Any(i => i.Id == cartItemId);
        }
    }
}
