using Med.Models;
using System.Security.Claims;

namespace Med.Services
{
    public class UserSettingsService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserSettingsService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public UserSetting GetCurrentUserSettings()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null || !user.Identity.IsAuthenticated)
                return new UserSetting { PageSize = 20 };

            var userId = int.Parse(user.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            var settings = _context.UserSettings.FirstOrDefault(s => s.UserID == userId);
            return settings ?? new UserSetting { UserID = userId, PageSize = 20 };
        }
    }
}
