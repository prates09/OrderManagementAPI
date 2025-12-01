using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementApi.Data;
using OrderManagementApi.DTOs;
using OrderManagementApi.Models;
using System.Security.Claims;

namespace OrderManagementApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public OrdersController(AppDbContext db)
        {
            _db = db;
        }

        // Logged-in UserId (from JWT)
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // --------------------- GET ALL ORDERS FOR LOGGED-IN USER ---------------------
        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _db.Orders
                .Where(o => o.UserId == UserId)
                .ToListAsync();

            return Ok(orders);
        }

        // --------------------- GET ORDER BY ID ---------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        // --------------------- CREATE ORDER ---------------------
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderCreateUpdateDto dto)
        {
            var order = new Order
            {
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                TotalAmount = dto.Quantity * dto.UnitPrice,
                UserId = UserId
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }

        // --------------------- UPDATE ORDER ---------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, OrderCreateUpdateDto dto)
        {
            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId);

            if (order == null)
                return NotFound();

            order.ProductName = dto.ProductName;
            order.Quantity = dto.Quantity;
            order.UnitPrice = dto.UnitPrice;
            order.TotalAmount = dto.Quantity * dto.UnitPrice;

            await _db.SaveChangesAsync();
            return Ok(order);
        }

        // --------------------- DELETE ORDER ---------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _db.Orders
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId);

            if (order == null)
                return NotFound();

            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
