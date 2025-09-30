using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MedAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using System.Security.Claims;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Админ")]

    public class UsersController : Controller
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<UsersController> _logger;

        public UsersController(AppDbContext context, ILogger<UsersController> logger)
        {
            _appDbContext = context;
            _logger = logger;   
        }

        [HttpGet("users")]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers() =>
            Ok(await _appDbContext.Users.ToListAsync());

        [HttpGet("users/{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _appDbContext.Users.FindAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost("users")]
        public async Task<ActionResult<User>> CreateUser([FromBody] User user)
        {
            if (await _appDbContext.Users.AnyAsync(u => u.Email == user.Email))
                return Conflict("Этот email уже используется");

            if (await _appDbContext.Users.AnyAsync(u => u.Username == user.Username))
                return Conflict("Этот логин уже используется");

            user.RoleID = 2;

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.PasswordUser);

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                @"INSERT INTO Users (LastName, FirstName, Patronymic, Email, Username, AddressUser, RoleID, PasswordUser)
                VALUES ({0},{1},{2},{3},{4},{5},{6},{7})",
                user.LastName, user.FirstName, user.Patronymic, user.Email, user.Username, user.AddressUser, user.RoleID, hashedPassword
            );

            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetUser), new { id = user.UserID }, user);
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User user)
        {
            if (id != user.UserID) return BadRequest();

            var existingUser = await _appDbContext.Users.FindAsync(id);
            if (existingUser == null) return NotFound();

            if (await _appDbContext.Users.AnyAsync(u => u.Email == user.Email && u.UserID != id))
                return Conflict("Этот email уже используется");

            if (await _appDbContext.Users.AnyAsync(u => u.Username == user.Username && u.UserID != id))
                return Conflict("Этот логин уже используется");

            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();


            var newPassword = string.IsNullOrEmpty(user.PasswordUser) || user.PasswordUser == "******"
                ? existingUser.PasswordUser
                : BCrypt.Net.BCrypt.HashPassword(user.PasswordUser);

            await _appDbContext.Database.ExecuteSqlRawAsync(
            @"UPDATE Users
              SET LastName = {0}, FirstName = {1}, Patronymic = {2}, 
                  Email = {3}, Username = {4}, AddressUser = {5}, RoleID = {6}, PasswordUser = {7}
              WHERE UserID = {8}",
            user.LastName, user.FirstName, user.Patronymic,
            user.Email, user.Username, user.AddressUser, user.RoleID, newPassword, id
                );

            await transaction.CommitAsync();
            return NoContent();
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _appDbContext.Users
            .Include(u => u.Orders)
            .ThenInclude(o => o.OrderDetails)
            .FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null) return NotFound();


            using var transaction = await _appDbContext.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM OrderDetails WHERE OrderID IN (SELECT OrderID FROM Orders WHERE UserID = {0})",
                id
            );

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Orders WHERE UserID = {0}",
                id
            );

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "DELETE FROM Users WHERE UserID = {0}",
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
