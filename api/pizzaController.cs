using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratory_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class pizzaController : ControllerBase
    {
        private readonly DbPizzeria _context;
        public pizzaController(DbPizzeria context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pizza>>> GetPizzas()
        {
            return await _context.Pizzas
                .Where(p => !p.IsDeleted)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pizza>> GetPizza(Guid id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);
            if (pizza == null || pizza.IsDeleted)
                return NotFound();

            return pizza;
        }

        [HttpPost]
        public async Task<ActionResult<Pizza>> CreatePizza(Pizza pizza)
        {
            pizza.PizzaId = Guid.NewGuid();
            _context.Pizzas.Add(pizza);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPizza), new { id = pizza.PizzaId }, pizza);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePizza(Guid id, Pizza pizza)
        {
            if (id != pizza.PizzaId)
                return BadRequest();

            _context.Entry(pizza).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePizza(Guid id)
        {
            var pizza = await _context.Pizzas.FindAsync(id);
            if (pizza == null)
                return NotFound();

            pizza.IsDeleted = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}