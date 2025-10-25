using MedAPI.Models;
using MedAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MedAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly EmailService _emailService;

        public AuthController(AppDbContext context, IConfiguration config, EmailService emailService)
        {
            _context = context;
            _config = config;
            _emailService = emailService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _context.Users
        .FirstOrDefaultAsync(u => u.Username == model.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.PasswordUser, user.PasswordUser))
                return Unauthorized(new { Message = "Неверный логин или пароль" });


            var role = await _context.Roles
                .Where(r => r.RoleID == user.RoleID)
                .Select(r => r.RoleName)
                .FirstOrDefaultAsync();

            var token = GenerateJwtToken(user, role);
            return Ok(new
            {
                token,
                user = new
                {
                    user.UserID,
                    user.Username,
                    user.LastName,
                    user.FirstName,
                    user.Patronymic,
                    Role = role
                }
            });
        }

        private string GenerateJwtToken(User user, string role)
        {

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
            new Claim("FullName", $"{user.LastName} {user.FirstName} {user.Patronymic}"),
            new Claim(ClaimTypes.Role, role)

        };


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                return BadRequest(new { Message = "Этот email уже используется." });

            if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                return BadRequest(new { Message = "Этот логин уже используется." });

            model.RoleID = 2;

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.PasswordUser);

            using var transaction = await _context.Database.BeginTransactionAsync();

            await SetSessionUserIdAsync();

            await _context.Database.ExecuteSqlRawAsync(
                @"INSERT INTO Users (LastName, FirstName, Patronymic, Email, Username, AddressUser, RoleID, PasswordUser)
                VALUES ({0},{1},{2},{3},{4},{5},{6},{7})",
                model.LastName, model.FirstName, model.Patronymic, model.Email, model.Username, model.AddressUser, model.RoleID, hashedPassword
            );

            await transaction.CommitAsync();

            return Ok(new { Message = "Регистрация прошла успешно" });
        }

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel model)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
                return BadRequest(new { Message = "Пользователь с таким email не найден." });

            var token = Guid.NewGuid().ToString();

            user.ResetToken = token;
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            await _context.Database.ExecuteSqlRawAsync(
                @"UPDATE Users
                  SET ResetToken = {0}, ResetTokenExpiry = {1}
                  WHERE UserID = {2}",
                token, DateTime.UtcNow.AddHours(1), user.UserID
            );

            var resetLink = $"{_config["AppSettings:FrontendUrl"]}/Auth/ResetPassword?email={user.Email}&token={token}";

            var emailBody = $@"
                <h3>Сброс пароля</h3>
                <p>Для сброса пароля перейдите по ссылке:</p>
                <a href='{resetLink}'>Сбросить пароль</a>
                <p>Ссылка действительна 1 час.</p>";

            await _emailService.SendEmailAsync(user.Email, "Сброс пароля - Медятина", emailBody);

            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
        {

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email &&
                                          u.ResetToken == model.Token &&
                                          u.ResetTokenExpiry > DateTime.UtcNow);
            if (user == null)
                return BadRequest(new { Message = "Неверный или просроченный токен." });

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            await _context.Database.ExecuteSqlRawAsync(
             @"UPDATE Users 
               SET PasswordUser = {0}, ResetToken = NULL, ResetTokenExpiry = NULL
               WHERE UserID = {1}"
                 ,
             passwordHash, user.UserID
         );

            return Ok();
        }

        private async Task SetSessionUserIdAsync()
        {
            if (User.Identity.IsAuthenticated)
            {
                var currentUserId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_set_session_context @key=N'UserID', @value=@UserID",
                    new Microsoft.Data.SqlClient.SqlParameter("@UserID", currentUserId)
                );
            }
        }


    }

}
