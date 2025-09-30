using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedAPI.Controllers
{

    [Route("api/manager")]
    [ApiController]
    [Authorize(Roles = "Менеджер")]
    public class ManagerController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<AdminApiController> _logger;

        public ManagerController(
            AppDbContext appDbContext,
            IWebHostEnvironment webHostEnvironment,
            ILogger<AdminApiController> logger)
        {
            _appDbContext = appDbContext;
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        [HttpGet("alldata")]
        public async Task<ActionResult<ManagerTables>> GetAllData()
        {
            var data = new ManagerTables
            {
                Products = await _appDbContext.Products.Include(p => p.Category).Include(p => p.Supplier).ToListAsync(),
                Categories = await _appDbContext.Categories.Include(c => c.Products).ToListAsync(),
                Suppliers = await _appDbContext.Suppliers.Include(c => c.Products).ToListAsync(),
            };
            return Ok(data);
        }
    }
}
