using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly DbPizzeria _context;
    public OrderController(DbPizzeria context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrders()
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Pizza)
            .ToListAsync();

        var result = orders.Select(o => new OrderDto
        {
            OrderId = o.OrderId,
            CustomerName = $"{o.Customer!.Name} {o.Customer!.Surname}",
            OrderDate = o.OrderDate,
            Items = o.OrderItems.Select(i => new OrderItemDto
            {
                PizzaId = i.PizzaId,
                PizzaName = i.Pizza!.Name,
                Quantity = i.Quantity,
                Discount = i.Discount,
                Price = i.Price
            }).ToList()
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(Guid id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
            return NotFound();

        return order;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            return BadRequest("Order must contain at least one item");

        var order = new Order
        {
            OrderId = Guid.NewGuid(),
            CustomerId = dto.CustomerId,
            OrderDate = DateTime.Now
        };

        await using var tx = await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var itemDto in dto.Items)
            {
                var pizza = await _context.Pizzas.FindAsync(itemDto.PizzaId);
                if (pizza == null)
                {
                    await tx.RollbackAsync();
                    return BadRequest("Invalid pizza id");
                }

                order.OrderItems.Add(new OrderItem
                {
                    PizzaId = itemDto.PizzaId,
                    Quantity = itemDto.Quantity,
                    Discount = itemDto.Discount,
                    Price = pizza.Price
                });
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order.OrderId);
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(Guid id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}