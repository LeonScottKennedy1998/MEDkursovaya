using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Админ")]

    public class OrderDetailsController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public OrderDetailsController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpPost("orderdetails")]
        public async Task<ActionResult<OrderDetail>> CreateOrderDetail([FromBody] OrderDetail orderDetail)
        {
            var product = await _appDbContext.Products.FindAsync(orderDetail.ProductID);
            if (product == null) return BadRequest("Продукт не найден");

            if (product.Stock < orderDetail.Quantity)
                return BadRequest("Недостаточно товара на складе");

            orderDetail.TotalPrice = product.Price * orderDetail.Quantity;

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();
            await SetSessionUserIdAsync();

            // вставляем запись
            await _appDbContext.Database.ExecuteSqlRawAsync(
                @"INSERT INTO OrderDetails (OrderID, ProductID, Quantity, TotalPrice)
          VALUES ({0}, {1}, {2}, {3})",
                orderDetail.OrderID, orderDetail.ProductID, orderDetail.Quantity, orderDetail.TotalPrice
            );

            // уменьшаем склад
            await _appDbContext.Database.ExecuteSqlRawAsync(
                "UPDATE Products SET Stock = Stock - {0} WHERE ProductID = {1}",
                orderDetail.Quantity, orderDetail.ProductID
            );

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetOrderDetail), new { id = orderDetail.OrderDetailID }, orderDetail);
        }


        [HttpGet("orderdetails/{id}")]
        public async Task<ActionResult<OrderDetail>> GetOrderDetail(int id)
        {
            var detail = await _appDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .FirstOrDefaultAsync(od => od.OrderDetailID == id);
            return detail == null ? NotFound() : Ok(detail);
        }


        [HttpGet("orderdetails")]
        public async Task<ActionResult<IEnumerable<OrderDetail>>> GetOrderDetails() =>
            Ok(await _appDbContext.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .ToListAsync());


        [HttpPut("orderdetails/{id}")]
        public async Task<IActionResult> UpdateOrderDetail(int id, [FromBody] OrderDetail orderDetail)
        {
            if (id != orderDetail.OrderDetailID) return BadRequest("ID mismatch");

            var product = await _appDbContext.Products.FindAsync(orderDetail.ProductID);
            if (product == null) return BadRequest("Продукт не найден");

            var existingDetail = await _appDbContext.OrderDetails.FindAsync(id);
            if (existingDetail == null) return NotFound();

            // вычисляем разницу
            var diff = orderDetail.Quantity - existingDetail.Quantity;

            if (product.Stock < diff)
                return BadRequest("Недостаточно товара на складе");

            orderDetail.TotalPrice = product.Price * orderDetail.Quantity;

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();
            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                @"UPDATE OrderDetails
          SET OrderID = {0}, ProductID = {1}, Quantity = {2}, TotalPrice = {3}
          WHERE OrderDetailID = {4}",
                orderDetail.OrderID, orderDetail.ProductID, orderDetail.Quantity, orderDetail.TotalPrice, id
            );

            // корректируем склад (если diff > 0 → уменьшаем, если < 0 → возвращаем)
            await _appDbContext.Database.ExecuteSqlRawAsync(
                "UPDATE Products SET Stock = Stock - {0} WHERE ProductID = {1}",
                diff, orderDetail.ProductID
            );

            await transaction.CommitAsync();

            return NoContent();
        }


        [HttpDelete("orderdetails/{id}")]
        public async Task<IActionResult> DeleteOrderDetail(int id)
        {
            var detail = await _appDbContext.OrderDetails.FindAsync(id);
            if (detail == null) return NotFound();

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();
            await SetSessionUserIdAsync();

            // восстанавливаем остаток
            await _appDbContext.Database.ExecuteSqlRawAsync(
                "UPDATE Products SET Stock = Stock + {0} WHERE ProductID = {1}",
                detail.Quantity, detail.ProductID
            );

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM OrderDetails WHERE OrderDetailID = {0}",
                id
            );

            await transaction.CommitAsync();

            return NoContent();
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
