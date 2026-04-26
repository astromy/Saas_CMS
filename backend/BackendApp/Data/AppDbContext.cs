using Microsoft.EntityFrameworkCore;
using BackendApp.Models;

namespace BackendApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Page> Pages { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tenant filtering for multi-tenancy
        modelBuilder.Entity<Product>().HasQueryFilter(p => p.TenantId == GetCurrentTenantId());
        modelBuilder.Entity<Order>().HasQueryFilter(o => o.TenantId == GetCurrentTenantId());
        modelBuilder.Entity<Cart>().HasQueryFilter(c => c.TenantId == GetCurrentTenantId());
    }
    
    private Guid GetCurrentTenantId()
    {
        // You'll need to implement this to get current tenant ID from HttpContext
        return Guid.Empty; // Placeholder
    }
}