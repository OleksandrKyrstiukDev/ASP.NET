using Laboratory_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace Laboratory_4.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _http;

        public IndexModel(IHttpClientFactory httpFactory)
        {
            _http = httpFactory.CreateClient("API");
        }

        public IList<Customer> Customers { get; set; } = new List<Customer>();

        public async Task OnGetAsync()
        {
            try
            {
                var requestUrl = "api/customers"; 
                var customers = await _http.GetFromJsonAsync<List<Customer>>(requestUrl);

                if (customers != null)
                {
                    Customers = customers
                        .Where(c => !(c.Name != null && c.Surname != null &&
                                      c.Name.Equals("Anonymous", StringComparison.OrdinalIgnoreCase) &&
                                      c.Surname.Equals("Customer", StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, $"Помилка при отриманні даних з API: {ex.Message}");
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(Guid id)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/customers/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(string.Empty, "Не вдалося видалити клієнта через API.");
                }
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(string.Empty, $"Помилка при зверненні до API: {ex.Message}");
            }

            return RedirectToPage();
        }
    }
}
