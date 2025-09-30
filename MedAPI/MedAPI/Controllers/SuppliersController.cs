using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Админ,Менеджер")]
    public class SuppliersController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public SuppliersController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpGet("suppliers")]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers() =>
             Ok(await _appDbContext.Suppliers
                 .Include(s => s.Products)
                 .ToListAsync());

        [HttpGet("suppliers/{id}")]
        public async Task<ActionResult<Supplier>> GetSupplier(int id)
        {
            var supplier = await _appDbContext.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.SupplierID == id);

            return supplier == null ? NotFound() : Ok(supplier);
        }

        [HttpPost("suppliers")]
        public async Task<ActionResult<Supplier>> CreateSupplier([FromBody] Supplier supplier)
        {
            if (await _appDbContext.Suppliers.AnyAsync(s => s.SupplierName == supplier.SupplierName))
                return Conflict("Поставщик с таким названием уже существует");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO Suppliers (SupplierName, ContactName, Email, Phone, AddressS)
                      VALUES ({0},{1},{2},{3},{4})",
                    supplier.SupplierName, supplier.ContactName, supplier.Email, supplier.Phone, supplier.AddressS
                ); ;

            await _appDbContext.SaveChangesAsync();

            await transaction.CommitAsync();
            return CreatedAtAction(nameof(GetSupplier), new { id = supplier.SupplierID }, supplier);
        }

        [HttpPut("suppliers/{id}")]
        public async Task<IActionResult> UpdateSupplier(int id, [FromBody] Supplier supplier)
        {
            if (id != supplier.SupplierID) return BadRequest("ID mismatch");

            var existing = await _appDbContext.Suppliers
                .AnyAsync(s => s.SupplierID != id && s.SupplierName == supplier.SupplierName);

            if (existing) return Conflict("Поставщик с таким названием уже существует");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                    @"UPDATE Suppliers
                    SET SupplierName = {0}, ContactName = {1}, Email = {2}, Phone = {3}, AddressS = {4}
                    WHERE SupplierID = {5}"
            ,
                    supplier.SupplierName, supplier.ContactName, supplier.Email, supplier.Phone, supplier.AddressS, id
                );

            _appDbContext.Entry(supplier).State = EntityState.Modified;
            await transaction.CommitAsync();
            return NoContent();
        }

        [HttpDelete("suppliers/{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var supplier = await _appDbContext.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.SupplierID == id);

            if (supplier == null) return NotFound();

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Products WHERE SupplierID = {0}",
                id
            );

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Suppliers WHERE SupplierID = {0}",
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
