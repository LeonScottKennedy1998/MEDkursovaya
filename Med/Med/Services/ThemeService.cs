using Med.Models;
using System.Security.Claims;

namespace Med.Services
{
    public interface IUserThemeService
    {
        string GetCurrentUserTheme();
        Task SetUserThemeAsync(string theme);
    }

    public class UserThemeService : IUserThemeService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserThemeService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentUserTheme()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || !user.Identity.IsAuthenticated)
                return "light";

            var userId = int.Parse(user.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            var settings = _context.UserSettings.FirstOrDefault(s => s.UserID == userId);
            return settings?.Theme ?? "light";
        }

        public async Task SetUserThemeAsync(string theme)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || !user.Identity.IsAuthenticated)
                return;

            var userId = int.Parse(user.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            var settings = _context.UserSettings.FirstOrDefault(s => s.UserID == userId);

            if (settings == null)
            {
                settings = new UserSetting { UserID = userId, Theme = theme };
                _context.UserSettings.Add(settings);
            }
            else
            {
                settings.Theme = theme;
            }

            await _context.SaveChangesAsync();
        }
    }
}