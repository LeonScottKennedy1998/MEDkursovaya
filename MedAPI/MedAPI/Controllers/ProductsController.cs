using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedAPI.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Админ,Менеджер")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(AppDbContext context, ILogger<ProductsController> logger)
        {
            _appDbContext = context;
            _logger = logger;
        }

        [HttpGet("products")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts() =>
            Ok(await _appDbContext.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToListAsync());

        [HttpPost("products")]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            var supplierExists = await _appDbContext.Suppliers.AnyAsync(s => s.SupplierID == product.SupplierID);
            if (!supplierExists)
                return BadRequest("Указанный поставщик не найден");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO Products (NameProduct, DescriptionProduct, Price, CategoryID, SupplierID, Stock, ImageUrl)
                      VALUES ({0},{1},{2},{3},{4},{5}, {6})",
                    product.NameProduct, product.DescriptionProduct, product.Price, product.CategoryID, product.SupplierID, product.Stock, product.ImageUrl
                ); ;

            await _appDbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductID }, product);
        }

        [HttpGet("products/{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            var product = await _appDbContext.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            return product == null ? NotFound() : Ok(product);
        }

        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            if (id != product.ProductID) return BadRequest();

            var supplierExists = await _appDbContext.Suppliers.AnyAsync(s => s.SupplierID == product.SupplierID);
            if (!supplierExists)
                return BadRequest("Указанный поставщик не найден");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                    @"UPDATE Products
                    SET NameProduct = {0}, DescriptionProduct = {1}, Price = {2}, CategoryID = {3}, SupplierID = {4}, Stock = {5}, ImageUrl = {6}
                    WHERE ProductID = {7}"
            ,
                    product.NameProduct, product.DescriptionProduct, product.Price, product.CategoryID, product.SupplierID, product.Stock, product.ImageUrl, id
                );

            await transaction.CommitAsync();

            _appDbContext.Entry(product).State = EntityState.Modified;
            return NoContent();
        }

        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _appDbContext.Products.FindAsync(id);
            if (product == null) return NotFound();

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Reviews WHERE ProductID = {0}",
                id
            );

            await _appDbContext.Database.ExecuteSqlRawAsync(
            "DELETE FROM OrderDetails WHERE ProductID = {0}", id
                );

            await _appDbContext.Database.ExecuteSqlRawAsync(@"
                DELETE FROM Orders 
                WHERE OrderID IN (
                    SELECT o.OrderID
                    FROM Orders o
                    LEFT JOIN OrderDetails od ON o.OrderID = od.OrderID
                    WHERE od.OrderID IS NULL
                )"
                    );

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Products WHERE ProductID = {0}",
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
