using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Laboratory_4.Pages.Orders;

public class CreateModel : PageModel
{
    private readonly HttpClient _http;
    public CreateModel(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("API");
    }

    [BindProperty]
    public Order Order { get; set; } = new Order();

    public IList<Customer> Customers { get; set; } = new List<Customer>();
    public IList<Pizza> Pizzas { get; set; } = new List<Pizza>();

    public async Task OnGetAsync()
    {
        Customers = await _http.GetFromJsonAsync<List<Customer>>("api/customers") ?? new List<Customer>();

        Pizzas = await _http.GetFromJsonAsync<List<Pizza>>("api/pizza") ?? new List<Pizza>();
    }

    public async Task<IActionResult> OnPostAsync(List<Guid> PizzaId, List<int> Quantity, List<decimal> Discount)
    {
        if (!ModelState.IsValid) return Page();

        Order.OrderItems = new List<OrderItem>();

        for (int i = 0; i < PizzaId.Count; i++)
        {
            Order.OrderItems.Add(new OrderItem
            {
                PizzaId = PizzaId[i],
                Quantity = Quantity[i],
                Discount = Discount[i]
            });
        }

        var response = await _http.PostAsJsonAsync("api/Order", Order);

        if (!response.IsSuccessStatusCode) return Page();

        return RedirectToPage("./Index");
    }
}