using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratory_4.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly DbPizzeria _context;
    public CustomersController(DbPizzeria context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
    {
        return await _context.Customers
     .Where(c => c.Name != null && c.Surname != null)
     .Where(c =>
         !(c.Name!.ToLower() == "anonymous" &&
           c.Surname!.ToLower() == "customer"))
     .ToListAsync();

    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetCustomer(Guid id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null ||
            (customer.Name != null && customer.Surname != null &&
             customer.Name.Equals("Anonymous", StringComparison.OrdinalIgnoreCase) &&
             customer.Surname.Equals("Customer", StringComparison.OrdinalIgnoreCase)))
        {
            return NotFound();
        }

        return customer;
    }

    [HttpPost]
    public async Task<ActionResult<Customer>> CreateCustomer(Customer customer)
    {
        customer.CustomerId = Guid.NewGuid();
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.CustomerId }, customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(Guid id, Customer customer)
    {
        if (id != customer.CustomerId) return BadRequest();

        _context.Entry(customer).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Customers.AnyAsync(c => c.CustomerId == id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return NotFound();

        customer.Name = "Anonymous";
        customer.Surname = "Customer";
        customer.Patronymic = "";
        customer.Phone = "";
        customer.Address = "";

        await _context.SaveChangesAsync();
        return NoContent();
    }
}