using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Laboratory_4.Pages.OrderItems;

public class IndexModel : PageModel
{
    public decimal TotalAmount { get; set; } = 0;

    private readonly HttpClient _http;
    public IndexModel(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("API");
    }

    public Order Order { get; set; } = default!;
    public IList<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public async Task<IActionResult> OnGetAsync(Guid orderId)
    {
        Order = await _http.GetFromJsonAsync<Order>($"api/Order/{orderId}") ?? new Order();
        if (Order == null) return NotFound();

        OrderItems = await _http.GetFromJsonAsync<List<OrderItem>>($"api/OrderItem?orderId={orderId}") ?? new List<OrderItem>();
        TotalAmount = OrderItems.Sum(item => item.Price * item.Quantity * (1 - item.Discount / 100));

        return Page();
    }
}