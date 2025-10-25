using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Med.Models;
using System.Text.Json;
using System.Net.Http.Headers;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Hosting;
using System.Text;
using System.Net;
using System.IO;
using Med.Services;

namespace Med.Controllers
{
    [Authorize(Roles = "Менеджер")]
    public class ManagerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ManagerController> _logger;
        private readonly IApiService _apiService;

        public ManagerController(
            IHttpClientFactory httpClientFactory,
            IWebHostEnvironment webHostEnvironment,
            ILogger<ManagerController> logger,IApiService apiService)
        {
            _httpClientFactory = httpClientFactory;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
            _apiService = apiService;
        }

        public async Task<IActionResult> ManagerManage()
        {

            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/manager/alldata");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError($"Error fetching admin data: {response.StatusCode}");
                return View("Error");
            }

            var data = await response.Content.ReadFromJsonAsync<ManagerTables>();
            return View(data);
        }


        // Методы для работы с категориями
        public IActionResult AddCategory()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(Category category)
        {
            if (!ModelState.IsValid) return View(category);

            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.PostAsJsonAsync($"{_apiService.BaseUrl}/api/categories/categories", category);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("CategoryName", errorMessage);
                return View(category);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Произошла ошибка. Попробуйте позже.");
                return View(category);
            }

            TempData["SuccessMessage"] = "Категория успешно добавлена!";
            return RedirectToAction("ManagerManage");
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/categories/categories/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode)
            {
                return View("Error");
            }

            var category = await response.Content.ReadFromJsonAsync<Category>();
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> EditCategory(Category category)
        {
            if (!ModelState.IsValid)
            {

                return View(category);
            }

            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.PutAsJsonAsync($"{_apiService.BaseUrl}/api/categories/categories/{category.CategoryID}", category);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("CategoryName", errorMessage);
                return View(category);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Произошла ошибка. Пожалуйста, попробуйте позже.");
                return View(category);
            }

            TempData["SuccessMessage"] = "Категория успешно обновлена!";
            return RedirectToAction("ManagerManage");
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.DeleteAsync($"{_apiService.BaseUrl}/api/categories/categories/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["ErrorMessage"] = errorMessage;
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Категория не найдена.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Произошла ошибка при удалении категории.";
                }
            }
            else
            {
                TempData["SuccessMessage"] = "Категория успешно удалена!";
            }

            return RedirectToAction("ManagerManage");
        }


        // Методы для работы с поставщиками

        public IActionResult AddSupplier()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplier(Supplier supplier)
        {
            if (!ModelState.IsValid) return View(supplier);

            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.PostAsJsonAsync($"{_apiService.BaseUrl}/api/suppliers/suppliers", supplier);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("SupplierName", errorMessage);
                return View(supplier);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Произошла ошибка. Попробуйте позже.");
                return View(supplier);
            }

            TempData["SuccessMessage"] = "Поставщик успешно добавлен!";
            return RedirectToAction("ManagerManage");
        }

        public async Task<IActionResult> EditSupplier(int id)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/suppliers/suppliers/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode)
            {
                return View("Error");
            }

            var supplier = await response.Content.ReadFromJsonAsync<Supplier>();
            return View(supplier);
        }

        [HttpPost]
        public async Task<IActionResult> EditSupplier(Supplier supplier)
        {
            if (!ModelState.IsValid) return View(supplier);

            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.PutAsJsonAsync($"{_apiService.BaseUrl}/api/suppliers/suppliers/{supplier.SupplierID}", supplier);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("SupplierName", errorMessage);
                return View(supplier);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Произошла ошибка. Пожалуйста, попробуйте позже.");
                return View(supplier);
            }

            TempData["SuccessMessage"] = "Поставщик успешно обновлён!";
            return RedirectToAction("ManagerManage");
        }

        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.DeleteAsync($"{_apiService.BaseUrl}/api/suppliers/suppliers/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["ErrorMessage"] = errorMessage;
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Поставщик не найден.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Произошла ошибка при удалении поставщика.";
                }
            }
            else
            {
                TempData["SuccessMessage"] = "Поставщик успешно удален!";
            }

            return RedirectToAction("ManagerManage");
        }


        // Методы для работы с продуктами
        public async Task<IActionResult> AddProduct()
        {
            ViewBag.Categories = await GetCategoriesFromApi();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(Product product, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await ImageFile.CopyToAsync(ms);

                var content = new MultipartFormDataContent();
                content.Add(new StreamContent(new MemoryStream(ms.ToArray())), "file", ImageFile.FileName);

                var client = await _apiService.CreateAuthenticatedClient(HttpContext);
                var response = await client.PostAsync($"{_apiService.BaseUrl}/api/media/upload", content);

                if (response.IsSuccessStatusCode)
                {
                    var raw = await response.Content.ReadAsStringAsync();
                    System.IO.File.AppendAllText("D:\\ProjectMPT\\EditProduct.log", $"[{DateTime.Now}] Upload raw response: {raw}\n");

                    var result = await response.Content.ReadFromJsonAsync<UploadResponse>();
                    if (result != null)
                    {
                        product.ImageUrl = result.Url;
                    }
                }
                else
                {
                    var errorRaw = await response.Content.ReadAsStringAsync();

                }
            }

            var apiclient = await _apiService.CreateAuthenticatedClient(HttpContext);
            var productResponse = await apiclient.PostAsJsonAsync($"{_apiService.BaseUrl}/api/products/products", product);

            if (!productResponse.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Произошла ошибка. Пожалуйста, попробуйте позже.");
                ViewBag.Categories = await GetCategoriesFromApi();
                return View(product);
            }

            TempData["SuccessMessage"] = "Продукт успешно добавлен!";
            return RedirectToAction("ManagerManage");
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/products/products/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            if (!response.IsSuccessStatusCode)
            {
                return View("Error");
            }

            var product = await response.Content.ReadFromJsonAsync<Product>();
            ViewBag.Categories = await GetCategoriesFromApi();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(Product product, IFormFile ImageFile)
        {
            try
            {

                if (ImageFile != null && ImageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await ImageFile.CopyToAsync(ms);

                    var content = new MultipartFormDataContent();
                    content.Add(new StreamContent(new MemoryStream(ms.ToArray())), "file", ImageFile.FileName);

                    var client = await _apiService.CreateAuthenticatedClient(HttpContext);
                    var response = await client.PostAsync($"{_apiService.BaseUrl}/api/media/upload", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<UploadResponse>();
                        if (result != null)
                        {
                            product.ImageUrl = result.Url;
                        }
                    }
                    else
                    {
                        var errorRaw = await response.Content.ReadAsStringAsync();
                    }
                }
  
                var apiclient = await _apiService.CreateAuthenticatedClient(HttpContext);                    
                var productResponse = await apiclient.PutAsJsonAsync($"{_apiService.BaseUrl}/api/products/products/{product.ProductID}", product);

                if (!productResponse.IsSuccessStatusCode)
                {
                    var errorContent = await productResponse.Content.ReadAsStringAsync();

                    ModelState.AddModelError("", "Произошла ошибка. Пожалуйста, попробуйте позже.");
                    ViewBag.Categories = await GetCategoriesFromApi();
                    return View(product);
                }

                TempData["SuccessMessage"] = "Продукт успешно обновлён!";
                return RedirectToAction("ManagerManage");
            }
            catch (Exception ex)
            {
                return View(product);
            }
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.DeleteAsync($"{_apiService.BaseUrl}/api/products/products/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["ErrorMessage"] = errorMessage;
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    TempData["ErrorMessage"] = "Продукт не найдена.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Произошла ошибка при удалении продукта.";
                }
            }
            else
            {
                TempData["SuccessMessage"] = "Продукт успешно удален!";
            }

            return RedirectToAction("ManagerManage");
        }

        public async Task<IActionResult> SalesAnalytics(DateTime? startDate, DateTime? endDate)
        {
            try
            {
                var client = await _apiService.CreateAuthenticatedClient(HttpContext);

                string url = $"{_apiService.BaseUrl}/api/analytics/sales";
                if (startDate.HasValue && endDate.HasValue)
                    url += $"?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";

                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"Ошибка при получении аналитики: {response.StatusCode}");
                    return View();
                }

                var content = await response.Content.ReadAsStringAsync();
                var analytics = JsonSerializer.Deserialize<SalesAnalyticsResponse>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // --- Для графика "по товарам"
                ViewBag.ProductNames = JsonSerializer.Serialize(analytics.ByProduct.Select(p => p.ProductName));
                ViewBag.ProductSales = JsonSerializer.Serialize(analytics.ByProduct.Select(p => p.TotalSales));

                // --- Для графика "по датам"
                ViewBag.SalesDates = JsonSerializer.Serialize(analytics.ByDate.Select(d => d.Date));
                ViewBag.SalesValues = JsonSerializer.Serialize(analytics.ByDate.Select(d => d.TotalSales));

                // --- Для графика "по клиентам" (ФИО вместо ID)
                ViewBag.ClientLabels = JsonSerializer.Serialize(analytics.ByClient.Select(c => c.ClientName ?? $"Клиент {c.ClientID}"));
                ViewBag.ClientValues = JsonSerializer.Serialize(analytics.ByClient.Select(c => c.TotalSales));

                // --- Для таблицы
                ViewBag.ByClient = analytics.ByClient;

                // --- Для фильтров
                ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
                ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

                return View(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в SalesAnalytics");
                TempData["ErrorMessage"] = "Ошибка сервера";
                return View();
            }
        }


        public async Task<IActionResult> ExportToCSV(DateTime? startDate, DateTime? endDate)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            string url = $"{_apiService.BaseUrl}/api/analytics/sales";
            if (startDate.HasValue && endDate.HasValue)
                url += $"?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return RedirectToAction("SalesAnalytics");

            var content = await response.Content.ReadAsStringAsync();
            var analytics = JsonSerializer.Deserialize<SalesAnalyticsResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var csv = new StringBuilder();
            csv.AppendLine("Товар,Сумма продаж");
            foreach (var p in analytics.ByProduct)
                csv.AppendLine($"{p.ProductName},{p.TotalSales}");

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(bytes, "text/csv", "SalesAnalytics.csv");
        }

        private async Task<List<Category>> GetCategoriesFromApi()
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/categories/categories");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<List<Category>>()
                : new List<Category>();
        }

        private async Task<List<Supplier>> GetSuppliersFromApi()
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/suppliers/suppliers");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<Supplier>>() ?? new List<Supplier>();
            }
            return new List<Supplier>();
        }

        private async Task<List<Product>> GetProductsFromApi()
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/products/products");
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<List<Product>>()
                : new List<Product>();
        }

    }
}