using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedAPI.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Админ")]
    public class RolesController : Controller
    {
        private readonly AppDbContext _appDbContext;

        public RolesController(AppDbContext context)
        {
            _appDbContext = context;
        }

        [HttpGet("roles")]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles() =>
            Ok(await _appDbContext.Roles.Include(r => r.Users).ToListAsync());

        [HttpGet("roles/{id}")]
        public async Task<ActionResult<Role>> GetRole(int id)
        {
            var role = await _appDbContext.Roles
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.RoleID == id);

            return role == null ? NotFound() : Ok(role);
        }

        [HttpPost("roles")]
        public async Task<ActionResult<Role>> CreateRole([FromBody] Role role)
        {
            if (await _appDbContext.Roles.AnyAsync(r => r.RoleName == role.RoleName))
                return Conflict("Роль с таким названием уже существует");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                    @"INSERT INTO Roles (RoleName)
                      VALUES ({0})",
                    role.RoleName
                ); ;

            await _appDbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetRole), new { id = role.RoleID }, role);
        }

        [HttpPut("roles/{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] Role role)
        {

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            if (id != role.RoleID) return BadRequest("ID mismatch");

            var existing = await _appDbContext.Roles
                .AnyAsync(r => r.RoleID != id && r.RoleName == role.RoleName);

            if (existing) return Conflict("Роль с таким названием уже существует");

            await _appDbContext.Database.ExecuteSqlRawAsync(
                    @"UPDATE Roles
                      SET RoleName = {0} WHERE RoleID = {1}",
                    role.RoleName,id
                ); ;

            await transaction.CommitAsync();
            return NoContent();
        }

        [HttpDelete("roles/{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            var role = await _appDbContext.Roles
                .Include(r => r.Users)
                .FirstOrDefaultAsync(r => r.RoleID == id);

            if (role == null) return NotFound();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Users WHERE RoleID = {0}",
                id
            );

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Roles WHERE RoleID = {0}",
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
