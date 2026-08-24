using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace Laboratory_4.Pages.Customers
{
    public class EditModel : PageModel
    {
        private readonly HttpClient _http;
        public EditModel(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient("API");
        }

        [BindProperty]
        public Customer Customer { get; set; } = new Customer();

        public async Task<IActionResult> OnGetAsync(Guid id)
        {
            var customer = await _http.GetFromJsonAsync<Customer>($"api/customers/{id}");
            if (customer == null) return NotFound();

            Customer = customer;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var response = await _http.PutAsJsonAsync($"api/customers/{Customer.CustomerId}", Customer);
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Не вдалося оновити клієнта через API.");
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
