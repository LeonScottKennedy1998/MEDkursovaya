using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MedAPI.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<UserSetting> UserSettings { get; set; }



}
