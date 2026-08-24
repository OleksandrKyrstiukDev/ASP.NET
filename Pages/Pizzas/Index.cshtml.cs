using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Laboratory_4.Pages.Pizzas
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _http;
        public IndexModel(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient("API");
        }

        public IList<Pizza> Pizzas { get; set; } = new List<Pizza>();

        public async Task OnGetAsync()
        {
            Pizzas = await _http.GetFromJsonAsync<List<Pizza>>("api/pizza") ?? new();
        }

        public async Task<IActionResult> OnPostDeleteAsync(Guid id)
        {
            await _http.DeleteAsync($"api/pizza/{id}");
            return RedirectToPage();
        }
    }
}
