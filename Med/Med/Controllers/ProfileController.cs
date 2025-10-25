using Med.Models;
using Med.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Med.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IApiService _apiService;

        public ProfileController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.GetAsync($"{_apiService.BaseUrl}/api/profile");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Ошибка при загрузке профиля";
                return View();
            }

            var model = await response.Content.ReadFromJsonAsync<ProfileViewModel>();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(ProfileViewModel model)
        {
            var client = await _apiService.CreateAuthenticatedClient(HttpContext);
            var response = await client.PutAsJsonAsync($"{_apiService.BaseUrl}/api/profile", model);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Ошибка при сохранении профиля";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "Профиль успешно обновлён!";
            return RedirectToAction("Index");
        }
    }
}