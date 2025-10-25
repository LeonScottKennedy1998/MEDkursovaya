using MedAPI.Models;
using Microsoft.EntityFrameworkCore;
using Prometheus;

namespace MedAPI.Services
{
    public class BusinessMetricsService
    {
        private readonly IServiceProvider _serviceProvider;

        private static readonly Gauge UsersByRole = Metrics.CreateGauge(
            "business_users_by_role",
            "Количество пользователей по ролям",
            new GaugeConfiguration { LabelNames = new[] { "role" } }
        );

        private static readonly Gauge ProductsByCategory = Metrics.CreateGauge(
            "business_products_by_category",
            "Количество продуктов по категориям",
            new GaugeConfiguration { LabelNames = new[] { "category" } }
        );

        private static readonly Gauge OrdersByUser = Metrics.CreateGauge(
            "business_orders_by_user",
            "Количество заказов по пользователям",
            new GaugeConfiguration { LabelNames = new[] { "userId" } }
        );

        public BusinessMetricsService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void UpdateMetrics()
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();


            var usersByRole = dbContext.Users
                .Join(dbContext.Roles,
                    user => user.RoleID,
                    role => role.RoleID,
                    (user, role) => new { role.RoleName })
                .GroupBy(x => x.RoleName)
                .Select(g => new { Role = g.Key, Count = g.Count() })
                .ToList();

            foreach (var u in usersByRole)
                UsersByRole.WithLabels(u.Role).Set(u.Count);


            var productsByCategory = dbContext.Products
                .Join(dbContext.Categories,
                    p => p.CategoryID,
                    c => c.CategoryID,
                    (p, c) => new { c.CategoryName })
                .GroupBy(x => x.CategoryName)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToList();

            foreach (var p in productsByCategory)
                ProductsByCategory.WithLabels(p.Category).Set(p.Count);


            var ordersByUser = dbContext.Orders
                .GroupBy(o => o.UserID)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToList();

            foreach (var o in ordersByUser)
                OrdersByUser.WithLabels(o.UserId.ToString()).Set(o.Count);
        }
    }
}
