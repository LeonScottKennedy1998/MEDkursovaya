using Med.Models;
using Med.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace Med.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IApiService _apiService;
        private readonly UserSettingsService _userSettingsService;

        public HomeController(ILogger<HomeController> logger, IApiService apiService, UserSettingsService userSettingsService)
        {
            _logger = logger;
            _apiService = apiService;
            _userSettingsService = userSettingsService;
        }

        public async Task<IActionResult> Index()
        {

            return View();
        }

        public IActionResult Cart()
        {
            return RedirectToAction("Cart", "Cart");
        }

        public async Task<IActionResult> Catalog(string? searchQuery, int? categoryId, int page = 1)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);


            var url = $"{_apiService.BaseUrl}/api/catalog/catalog";

            var queryParams = new List<string>();
            if (!string.IsNullOrEmpty(searchQuery))
                queryParams.Add($"searchQuery={Uri.EscapeDataString(searchQuery)}");
            if (categoryId.HasValue)
                queryParams.Add($"categoryId={categoryId.Value}");
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            var products = await client.GetFromJsonAsync<List<Product>>(url) ?? new();

            var categories = await client.GetFromJsonAsync<List<Category>>($"{_apiService.BaseUrl}/api/catalog/categories") ?? new();

            var userSettings = _userSettingsService.GetCurrentUserSettings();
            int pageSize = userSettings.PageSize;
            int totalProducts = products.Count;
            int totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);
            var pagedProducts = products.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            ViewBag.Categories = categories;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;

            return View(pagedProducts);
        }


        [Authorize]
        public async Task<IActionResult> Reviews(int productId)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);

            var product = await client.GetFromJsonAsync<Product>($"{_apiService.BaseUrl}/api/catalog/product/{productId}");
            if (product == null)
                return NotFound();

            var reviews = await client.GetFromJsonAsync<List<Review>>($"{_apiService.BaseUrl}/api/reviews/product/{productId}") ?? new();

            var canReviewResponse = await client.GetFromJsonAsync<Dictionary<string, bool>>($"{_apiService.BaseUrl}/api/reviews/can-review/{productId}");
            bool canReview = canReviewResponse != null && canReviewResponse.TryGetValue("canReview", out var value) && value;

            int? userId = null;
            if (User.Identity.IsAuthenticated)
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (userIdClaim != null)
                    userId = int.Parse(userIdClaim);
            }

            Review? userReview = null;
            if (userId.HasValue)
                userReview = reviews.FirstOrDefault(r => r.UserID == userId.Value);

            ViewBag.CanReview = canReview;
            ViewBag.Product = product;
            ViewBag.ProductID = productId;
            ViewBag.UserReview = userReview;

            return View(reviews);
        }




        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


    }
}
