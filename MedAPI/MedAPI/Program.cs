using MedAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.FileProviders;
using MedAPI.Middleware;
using Prometheus;
using MedAPI.Services;

public class Program  // Сделай Program public
{
    public static void Main(string[] args)
    {

        var builder = WebApplication.CreateBuilder(args);


        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                options.JsonSerializerOptions.WriteIndented = true;
            });

        builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });
        builder.Services.AddScoped<MedAPI.Services.EmailService>();
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "MedAPI",
                    ValidAudience = "MedClient",
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes("super-mega-duper-puper-secretkey12345ya-idu-iskat"))
                };
            });


        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();
        builder.Logging.SetMinimumLevel(LogLevel.Trace);

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString)
                   .EnableSensitiveDataLogging()
                   .LogTo(Console.WriteLine, LogLevel.Information)
        );

        builder.Services.AddScoped<BusinessMetricsService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "media", "catalog")),
            RequestPath = "/media/catalog"
        });

        app.UseRouting();
        app.UseSession();
        app.UseMiddleware<JwtValidationMiddleware>();

        app.Use(async (context, next) =>
        {
            if (context.Request.Path == "/metrics")
            {
                using var scope = app.Services.CreateScope();
                var metricsService = scope.ServiceProvider.GetRequiredService<BusinessMetricsService>();
                metricsService.UpdateMetrics();
            }

            await next();
        });

        app.UseHttpMetrics();
        app.MapMetrics();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        using (var scope = app.Services.CreateScope())
        {
            var metricsService = scope.ServiceProvider.GetRequiredService<BusinessMetricsService>();
            metricsService.UpdateMetrics();
        }

        app.Run();
    }
}