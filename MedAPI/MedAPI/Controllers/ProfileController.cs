using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetProfile()
        {
            var userId = int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);

            var user = _context.Users.FirstOrDefault(u => u.UserID == userId);
            var settings = _context.UserSettings.FirstOrDefault(s => s.UserID == userId);

            if (settings == null)
            {
                settings = new UserSetting { UserID = userId };
                _context.UserSettings.Add(settings);
                _context.SaveChanges();
            }

            var model = new ProfileViewModel
            {
                UserID = userId,
                LastName = user?.LastName ?? "",
                FirstName = user?.FirstName ?? "",
                Patronymic = user?.Patronymic ?? "",
                Email = user?.Email ?? "",
                Username = user?.Username ?? "",
                AddressUser = user?.AddressUser ?? "",
                Theme = settings.Theme,
                PageSize = settings.PageSize
            };

            return Ok(model);
        }

        // PUT api/profile
        [HttpPut]
        public IActionResult UpdateProfile([FromBody] ProfileViewModel model)
        {
            if (model == null)
                return BadRequest(new { message = "Модель не передана!" });

            if (model.UserID <= 0)
                return BadRequest(new { message = "UserID некорректен" });

            try
            {
                var rowsAffected = _context.Database.ExecuteSqlRaw(
                    @"UPDATE Users
              SET LastName = {0}, FirstName = {1}, Patronymic = {2}, Email = {3},
                  Username = {4}, AddressUser = {5}
              WHERE UserID = {6}",
                    model.LastName, model.FirstName, model.Patronymic, model.Email,
                    model.Username, model.AddressUser, model.UserID
                );

                if (rowsAffected == 0)
                    return BadRequest(new { message = "Пользователь не найден или данные не изменились" });

                var settings = _context.UserSettings.FirstOrDefault(s => s.UserID == model.UserID);
                if (settings == null)
                {
                    settings = new UserSetting
                    {
                        UserID = model.UserID,
                        Theme = model.Theme,
                        PageSize = model.PageSize
                    };
                    _context.UserSettings.Add(settings);
                }
                else
                {
                    settings.Theme = model.Theme;
                    settings.PageSize = model.PageSize;
                }

                _context.SaveChanges();

                return Ok(new { message = "Профиль успешно обновлён!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ошибка сервера", error = ex.Message });
            }
        }

        // ДОБАВИТЬ ЭТОТ МЕТОД СЮДА:
        [HttpPost("theme")]
        public async Task<IActionResult> UpdateTheme([FromBody] ThemeUpdateRequest request)
        {
            var userId = int.Parse(User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            var settings = _context.UserSettings.FirstOrDefault(s => s.UserID == userId);

            if (settings == null)
            {
                settings = new UserSetting { UserID = userId, Theme = request.Theme };
                _context.UserSettings.Add(settings);
            }
            else
            {
                settings.Theme = request.Theme;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Theme updated" });
        }
    }

    public class ThemeUpdateRequest
    {
        public string Theme { get; set; }
    }
}

