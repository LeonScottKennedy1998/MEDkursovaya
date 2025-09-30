using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MedAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public OrdersController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var orders = await _appDbContext.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Where(o => o.UserID == userId)
                .ToListAsync();

            var result = orders.Select(o => new OrderDto
            {
                OrderID = o.OrderID,
                OrderDate = o.OrderDate,
                OrderDetails = o.OrderDetails.Select(od => new OrderDetailDto
                {
                    ProductID = od.ProductID,
                    ProductName = od.Product?.NameProduct ?? "Unknown",
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] List<CartItemRequest> cartItems)
        {
            if (cartItems == null || !cartItems.Any())
                return BadRequest("Корзина пуста");

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _appDbContext.Users.FindAsync(userId);
            if (user == null) return Unauthorized();

            var productIds = cartItems.Select(i => i.ProductID).ToList();
            var products = await _appDbContext.Products
                .Where(p => productIds.Contains(p.ProductID))
                .ToDictionaryAsync(p => p.ProductID);

            foreach (var item in cartItems)
            {
                if (!products.TryGetValue(item.ProductID, out var product))
                    return BadRequest($"Товар {item.ProductID} не найден");

                if (product.Stock < item.Quantity)
                    return BadRequest($"Недостаточно товара: {product.NameProduct}");
            }

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();
            await SetSessionUserIdAsync();

            // Вставляем заказ
            await _appDbContext.Database.ExecuteSqlRawAsync(
                "INSERT INTO Orders (UserID, OrderDate) VALUES ({0}, {1})",
                userId, DateTime.UtcNow
            );

            // Получаем последний OrderID
            var orderId = await _appDbContext.Orders
                .OrderByDescending(o => o.OrderID)
                .Select(o => o.OrderID)
                .FirstAsync();

            // Вставляем детали заказа и уменьшаем Stock
            foreach (var item in cartItems)
            {
                var totalPrice = products[item.ProductID].Price * item.Quantity;

                await _appDbContext.Database.ExecuteSqlRawAsync(
                    "INSERT INTO OrderDetails (OrderID, ProductID, Quantity, TotalPrice) VALUES ({0}, {1}, {2}, {3})",
                    orderId, item.ProductID, item.Quantity, totalPrice
                );

                await _appDbContext.Database.ExecuteSqlRawAsync(
                    "UPDATE Products SET Stock = Stock - {0} WHERE ProductID = {1}",
                    item.Quantity, item.ProductID
                );
            }

            await transaction.CommitAsync();

            // Формируем DTO для ответа
            var result = new OrderDto
            {
                OrderID = orderId,
                OrderDate = DateTime.UtcNow,
                OrderDetails = cartItems.Select(item => new OrderDetailDto
                {
                    ProductID = item.ProductID,
                    ProductName = products[item.ProductID].NameProduct,
                    Quantity = item.Quantity,
                    TotalPrice = products[item.ProductID].Price * item.Quantity
                }).ToList()
            };

            return Ok(result);
        }

        private async Task SetSessionUserIdAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                await _appDbContext.Database.ExecuteSqlRawAsync(
                    "EXEC sp_set_session_context @key=N'UserID', @value=@UserID",
                    new Microsoft.Data.SqlClient.SqlParameter("@UserID", currentUserId)
                );
            }
        }

    }
}
