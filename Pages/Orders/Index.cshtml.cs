using Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
namespace Laboratory_4.Pages.Orders;

public class IndexModel : PageModel
{
    private readonly HttpClient _http;
    public IndexModel(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("API");
    }

    public IList<OrderDto> Orders { get; set; } = new List<OrderDto>();

    public async Task OnGetAsync()
    {
        try
        {
            var resp = await _http.GetAsync("api/Order");
            Console.WriteLine("Status: " + resp.StatusCode);

            var text = await resp.Content.ReadAsStringAsync();
            Console.WriteLine("Body: " + text);

            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, $"API error: {resp.StatusCode}");
                Orders = new List<OrderDto>();
                return;
            }

            Orders = JsonSerializer.Deserialize<List<OrderDto>>(text, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<OrderDto>();

        }
        catch (Exception ex)
        {
            Console.WriteLine("Client exception: " + ex);
            ModelState.AddModelError(string.Empty, $"Client error: {ex.Message}");
            Orders = new List<OrderDto>();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/Order/{id}");
        return RedirectToPage();
    }
}
