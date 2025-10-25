using Med.Services;
using Microsoft.AspNetCore.Mvc;

namespace Med.ViewComponents
{
    public class ThemeViewComponent: ViewComponent
    {
        private readonly IUserThemeService _themeService;

        public ThemeViewComponent(IUserThemeService themeService)
        {
            _themeService = themeService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var theme = _themeService.GetCurrentUserTheme();
            return View("Default", theme);
        }
    }
}
