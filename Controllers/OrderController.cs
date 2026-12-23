using System.Security.Claims;
using AutoMapper;
using CampusCafe.BLL.Services;
using CampusCafe.DAL.Models;
using CampusCafe.DTOs.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusCafe.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IMapper _mapper;
        public OrderController(IOrderService orderService, ICartService cartService, IMapper mapper)
        {
            _orderService = orderService;
            _cartService = cartService;
            _mapper = mapper;
        }

        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [Authorize(Roles = "Customer")]
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CreateOrderDto dto)
        {
            var cart = await _cartService.GetCartByCustomerId(CurrentUserId);
            if (cart is null || cart.CartItems.Count == 0)
            {
                return BadRequest(new { message = "Your cart is empty." });
            }

            var items = cart.CartItems
                .Select(i => new OrderItem { FoodItemId = i.FoodItemId, Quantity = i.Quantity })
                .ToList();

            Order order;
            try
            {
                order = await _orderService.CreateOrder(CurrentUserId, dto.CafeId, items);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

            await _cartService.DeleteCart(cart.Id);
            return StatusCode(StatusCodes.Status201Created, _mapper.Map<OrderResponseDto>(order));
        }

        [Authorize(Roles = "Customer")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _orderService.GetOrdersByCustomerId(CurrentUserId);
            return Ok(_mapper.Map<List<OrderResponseDto>>(orders));
        }

        [Authorize(Roles = "Cafe")]
        [HttpGet("cafe")]
        public async Task<IActionResult> GetCafeOrders()
        {
            var orders = await _orderService.GetOrdersByCafeId(CurrentUserId);
            return Ok(_mapper.Map<List<OrderResponseDto>>(orders));
        }

        [Authorize(Roles = "Cafe")]
        [HttpPatch("{orderId:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid orderId, UpdateOrderStatusDto dto)
        {
            var order = await _orderService.GetOrderById(orderId);

            // A cafe can only change orders placed with it
            if (order is null || order.CafeId != CurrentUserId)
            {
                return NotFound(new { message = "Order not found." });
            }

            // A finished order stays finished
            if (order.Status is "Completed" or "Cancelled")
            {
                return Conflict(new { message = $"An order that is {order.Status} can't be changed." });
            }

            var updatedOrder = await _orderService.UpdateOrderStatus(orderId, dto.Status);
            return Ok(_mapper.Map<OrderResponseDto>(updatedOrder));
        }

        // Admins can see any order; customers and cafes only their own
        [Authorize(Roles = "Customer,Cafe,Admin")]
        [HttpGet("{orderId:guid}")]
        public async Task<IActionResult> GetOrderById(Guid orderId)
        {
            var order = await _orderService.GetOrderById(orderId);

            var canSee = order is not null
                && (User.IsInRole("Admin")
                    || (User.IsInRole("Customer") && order.CustomerId == CurrentUserId)
                    || (User.IsInRole("Cafe") && order.CafeId == CurrentUserId));
            if (!canSee)
            {
                return NotFound(new { message = "Order not found." });
            }

            return Ok(_mapper.Map<OrderResponseDto>(order));
        }

        [Authorize(Roles = "Customer")]
        [HttpPatch("{orderId:guid}/cancel")]
        public async Task<IActionResult> CancelOrder(Guid orderId)
        {
            var order = await _orderService.GetOrderById(orderId);

            if (order is null || order.CustomerId != CurrentUserId)
            {
                return NotFound(new { message = "Order not found." });
            }

            if (order.Status != "Pending")
            {
                return Conflict(new { message = $"An order that is {order.Status} can't be cancelled." });
            }

            var cancelledOrder = await _orderService.UpdateOrderStatus(orderId, "Cancelled");
            return Ok(_mapper.Map<OrderResponseDto>(cancelledOrder));
        }
    }
}
