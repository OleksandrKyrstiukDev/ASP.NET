using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Laboratory_4.Pages.OrderItems;

public class EditModel : PageModel
{
    private readonly HttpClient _http;
    public EditModel(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("API");
    }

    [BindProperty]
    public Guid OrderId { get; set; }

    [BindProperty]
    public List<OrderItem> Items { get; set; } = new();

    [BindProperty]
    public OrderItem NewItem { get; set; } = new();

    public List<Pizza> Pizzas { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid orderId)
    {
        OrderId = orderId;

        Items = await _http.GetFromJsonAsync<List<OrderItem>>($"api/OrderItem?orderId={orderId}") ?? new List<OrderItem>();
        Pizzas = await _http.GetFromJsonAsync<List<Pizza>>("api/pizza") ?? new List<Pizza>();

        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (NewItem.PizzaId != Guid.Empty)
        {
            await _http.PostAsJsonAsync("api/OrderItem", new
            {
                OrderId = OrderId,
                PizzaId = NewItem.PizzaId,
                Quantity = NewItem.Quantity,
                Discount = NewItem.Discount
            });
        }

        return RedirectToPage(new { orderId = OrderId });
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid pizzaId)
    {
        await _http.DeleteAsync($"api/OrderItem/{OrderId}/{pizzaId}");
        return RedirectToPage(new { orderId = OrderId });
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        foreach (var item in Items)
        {
            await _http.PutAsJsonAsync(
                $"api/OrderItem/{item.OrderId}/{item.PizzaId}", new
                {
                    Quantity = item.Quantity,
                    Discount = item.Discount
                });
        }
        return RedirectToPage("/Orders/Index");
    }
}