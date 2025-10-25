using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Менеджер")]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesAnalytics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var orderDetails = _context.OrderDetails
                 .Include(od => od.Order)
                     .ThenInclude(o => o.User)
                 .Include(od => od.Product)
                 .AsQueryable();

            if (startDate.HasValue)
                orderDetails = orderDetails.Where(od => od.Order.OrderDate >= startDate.Value);

            if (endDate.HasValue)
                orderDetails = orderDetails.Where(od => od.Order.OrderDate <= endDate.Value);

            var data = await orderDetails.ToListAsync();

            var byProduct = data
                .GroupBy(od => od.Product.NameProduct)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalSales = g.Sum(od => od.TotalPrice)
                })
                .OrderByDescending(x => x.TotalSales)
                .ToList();

            var byDate = data
                .GroupBy(od => od.Order.OrderDate.Date)
                .Select(g => new
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    TotalSales = g.Sum(od => od.TotalPrice)
                })
                .OrderBy(x => x.Date)
                .ToList();

            var byClient = data
                 .GroupBy(od => new
                 {
                     od.Order.UserID,
                     od.Order.User.FirstName,
                     od.Order.User.LastName,
                     od.Order.User.Patronymic
                 })
                 .Select(g => new
                 {
                     ClientID = g.Key.UserID,
                     ClientName = string.Join(" ",
                         new[] { g.Key.LastName, g.Key.FirstName, g.Key.Patronymic }
                             .Where(s => !string.IsNullOrEmpty(s))
                     ),
                     TotalSales = g.Sum(od => od.TotalPrice),
                     Orders = g.Count()
                 })
                 .OrderByDescending(x => x.TotalSales)
                 .ToList();

            return Ok(new
            {
                ByProduct = byProduct,
                ByDate = byDate,
                ByClient = byClient
            });
        }
    }

}
