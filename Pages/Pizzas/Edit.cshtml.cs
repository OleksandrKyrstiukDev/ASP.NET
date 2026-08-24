using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Laboratory_4.Pages.Pizzas;

public class EditModel : PageModel
{
    private readonly HttpClient _http;
    public EditModel(IHttpClientFactory httpFactory)
    {
        _http = httpFactory.CreateClient("API");
    }

    [BindProperty]
    public Pizza Pizza { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        Pizza = await _http.GetFromJsonAsync<Pizza>($"api/pizza/{id}") ?? new Pizza();
        if (Pizza == null) return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        await _http.PutAsJsonAsync($"api/pizza/{Pizza.PizzaId}", Pizza);
        return RedirectToPage("./Index");
    }
}
