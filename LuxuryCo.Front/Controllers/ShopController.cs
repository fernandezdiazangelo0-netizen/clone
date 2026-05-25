using LuxuryCo.Front.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LuxuryCo.Front.Controllers
{
    public class ShopController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        private readonly IConfiguration _configuration;

        public ShopController(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient();
            // Forzamos la URL correcta del backend (puerto 5037)
            _apiBaseUrl = "http://localhost:5037/api";
        }

        // GET: /Shop/Category/Hombre
        public async Task<IActionResult> Category(string id)
        {
            var categoryName = id ?? "Hombre";
            ViewData["CategoryName"] = categoryName.ToUpper();

            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/producto/category/{categoryName}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var productos = JsonSerializer.Deserialize<List<ProductoViewModel>>(content, options)
                                   ?? new List<ProductoViewModel>();
                    return View(productos);
                }
            }
            catch
            {
                // Silently return empty list on error for production look
            }

            return View(new List<ProductoViewModel>());
        }

        // GET: /Shop/Search?q=termino
        public async Task<IActionResult> Search(string q)
        {
            ViewData["CategoryName"] = $"Resultados para \"{q}\"";

            if (string.IsNullOrWhiteSpace(q))
            {
                return View("Category", new List<ProductoViewModel>());
            }

            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/producto/search?q={Uri.EscapeDataString(q)}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var productos = JsonSerializer.Deserialize<List<ProductoViewModel>>(content, options)
                                   ?? new List<ProductoViewModel>();
                    return View("Category", productos);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "No pudimos realizar la búsqueda: " + ex.Message;
            }

            return View("Category", new List<ProductoViewModel>());
        }

        // GET: /Shop/Product/1
        public async Task<IActionResult> Product(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/producto/{id}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var producto = JsonSerializer.Deserialize<ProductoViewModel>(content, options);
                    return View(producto);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "No se pudo cargar el producto: " + ex.Message;
            }

            return RedirectToAction("Index", "Home");
        }
        // GET: /Shop/VirtualFitting
        public async Task<IActionResult> VirtualFitting(string gender = "female")
        {
            ViewData["Gender"] = gender;
            string categoryName = gender == "female" ? "Mujer" : "Hombre";
            var productos = new List<ProductoViewModel>();

            try
            {
                var response = await _httpClient.GetAsync($"{_apiBaseUrl}/producto/category/{categoryName}");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    productos = JsonSerializer.Deserialize<List<ProductoViewModel>>(content, options)
                                   ?? new List<ProductoViewModel>();
                }
            }
            catch
            {
                // Manejar error si la API no está disponible
            }

            return View(productos);
        }
    }
}
