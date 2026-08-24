using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace Laboratory_4.Pages.Customers
{
    public class CreateModel : PageModel
    {
        private readonly HttpClient _http;
        public CreateModel(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient("API");
        }

        [BindProperty]
        public Customer Customer { get; set; } = new Customer();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var response = await _http.PostAsJsonAsync("api/customers", Customer);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Не вдалося додати клієнта через API.");
                return Page();
            }

            return RedirectToPage("/Customers/Index");
        }
    }
}
