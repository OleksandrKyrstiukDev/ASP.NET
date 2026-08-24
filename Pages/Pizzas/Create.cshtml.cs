using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Laboratory_4.Pages.Pizzas;

public class CreateModel : PageModel
{
    private readonly HttpClient _http;
    public CreateModel(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("API");
    }

    [BindProperty]
    public Pizza Pizza { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _http.PostAsJsonAsync("api/pizza", Pizza);
        return RedirectToPage("./Index");
    }
}