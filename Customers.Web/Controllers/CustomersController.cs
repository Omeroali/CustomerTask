using Customers.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Customers.Web.Controllers
{
    public class CustomersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index(bool onlyActive = true)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("CustomersApi");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"api/customers?onlyActive={onlyActive.ToString().ToLower()}");
            if (!response.IsSuccessStatusCode)
                return Content($"API Error: {(int)response.StatusCode} - {response.ReasonPhrase}");

            var json = await response.Content.ReadAsStringAsync();
            var customers = JsonSerializer.Deserialize<List<CustomerViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<CustomerViewModel>();

            return View(customers);
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("CustomersApi");
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.DeleteAsync($"api/customers/{id}");

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Create()
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            return View(new Customers.Web.Models.CustomerCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customers.Web.Models.CustomerCreateViewModel model)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("CustomersApi");
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var payload = new
            {
                fullName = model.FullName,
                phoneNumber = model.PhoneNumber,
                email = model.Email,
                address = model.Address
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync("api/customers", content);

            if (!response.IsSuccessStatusCode)
                return Content($"API Error: {(int)response.StatusCode} - {response.ReasonPhrase}");

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("CustomersApi");
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"api/customers/{id}");
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var json = await response.Content.ReadAsStringAsync();
            var model = System.Text.Json.JsonSerializer.Deserialize<CustomerEditViewModel>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CustomerEditViewModel model)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (string.IsNullOrWhiteSpace(token))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("CustomersApi");
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var payload = new
            {
                fullName = model.FullName,
                phoneNumber = model.PhoneNumber,
                email = model.Email,
                address = model.Address
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(payload),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = await client.PutAsync($"api/customers/{model.Id}", content);

            if (!response.IsSuccessStatusCode)
                return Content($"API Error: {(int)response.StatusCode}");

            return RedirectToAction("Index");
        }



    }


}
