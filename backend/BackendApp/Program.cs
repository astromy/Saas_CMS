using Microsoft.EntityFrameworkCore;
using BackendApp.Data;
using BackendApp.Models;
using BackendApp;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("MultiTenantDb")
       .EnableSensitiveDataLogging());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();

// Add CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Seed database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Tenants.Any())
    {
        Console.WriteLine("SEED RUNNING...");
        
        var defaultTenant = new Tenant  // Changed from 'tenant' to 'defaultTenant'
        {
            Id = Guid.NewGuid(),
            Name = "Company1",
            Subdomain = "company1"
        };

        db.Tenants.Add(defaultTenant);  // Changed from 'tenant' to 'defaultTenant'

        db.Pages.Add(new Page
        {
            Id = Guid.NewGuid(),
            Slug = "home",
            Content = "<h1>Welcome to Company 1</h1><p>This is your multi-tenant CMS homepage.</p>",
            TenantId = defaultTenant.Id  // Changed from 'tenant' to 'defaultTenant'
        });
        
        db.Pages.Add(new Page
        {
            Id = Guid.NewGuid(),
            Slug = "about",
            Content = "<h1>About Us</h1><p>This is the about page for Company 1.</p>",
            TenantId = defaultTenant.Id  // Changed from 'tenant' to 'defaultTenant'
        });

        // Add sample products
        db.Products.AddRange(
            new Product
            {
                Id = Guid.NewGuid(),
                TenantId = defaultTenant.Id,  // Changed from 'tenant' to 'defaultTenant'
                Name = "Sample Product 1",
                Description = "This is a sample product for Company 1",
                Price = 29.99m,
                Stock = 100,
                Slug = "sample-product-1",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                TenantId = defaultTenant.Id,  // Changed from 'tenant' to 'defaultTenant'
                Name = "Sample Product 2",
                Description = "Another great product from Company 1",
                Price = 49.99m,
                Stock = 50,
                Slug = "sample-product-2",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );

        await db.SaveChangesAsync();  // Added 'await' and 'Async'
        Console.WriteLine("SEED COMPLETED!");
    }
}

// Configure middleware
app.UseCors("AllowFrontend");
app.UseMiddleware<TenantMiddleware>();
app.MapControllers();

// Enable Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();