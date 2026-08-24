using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratory_4.Controllers
{
    public class UpdateOrderItemDto
    {
        public int Quantity { get; set; }
        public decimal Discount { get; set; }
    }

    [Route("api/OrderItem")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly DbPizzeria _context;

        public OrderItemController(DbPizzeria context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderItem>>> GetOrderItems([FromQuery] Guid orderId)
        {
            var items = await _context.OrderItems
                .Include(oi => oi.Pizza)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("{orderId:guid}/{pizzaId:guid}")]
        public async Task<ActionResult<OrderItem>> GetOrderItem(Guid orderId, Guid pizzaId)
        {
            var item = await _context.OrderItems
                .Include(oi => oi.Pizza)
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.PizzaId == pizzaId);

            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<OrderItem>> CreateOrderItem(OrderItem item)
        {
            if (item.Quantity < 1)
                return BadRequest("Quantity must be at least 1");

            if (item.Discount < 0 || item.Discount > 100)
                return BadRequest("Discount must be between 0 and 100");

            if (!await _context.Orders.AnyAsync(o => o.OrderId == item.OrderId))
                return BadRequest("Order not found");

            var pizza = await _context.Pizzas.FindAsync(item.PizzaId);
            if (pizza == null)
                return BadRequest("Pizza not found");

            item.Price = pizza.Price;

            _context.OrderItems.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOrderItem),
                new { orderId = item.OrderId, pizzaId = item.PizzaId }, item);
        }

        [HttpPut("{orderId:guid}/{pizzaId:guid}")]
        public async Task<IActionResult> UpdateOrderItem(Guid orderId, Guid pizzaId, UpdateOrderItemDto dto)
        {
            var existingItem = await _context.OrderItems
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.PizzaId == pizzaId);

            if (existingItem == null)
                return NotFound();

            var pizza = await _context.Pizzas.FindAsync(pizzaId);
            if (pizza == null)
                return BadRequest("Pizza not found");

            existingItem.Quantity = dto.Quantity;
            existingItem.Discount = dto.Discount;
            existingItem.Price = pizza.Price;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{orderId:guid}/{pizzaId:guid}")]
        public async Task<IActionResult> DeleteOrderItem(Guid orderId, Guid pizzaId)
        {
            var item = await _context.OrderItems
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.PizzaId == pizzaId);

            if (item == null) return NotFound();

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}