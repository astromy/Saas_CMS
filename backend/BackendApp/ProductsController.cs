using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendApp.Models;
using BackendApp.Data;
using System; 

namespace BackendApp.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    
    public ProductsController(AppDbContext db)
    {
        _db = db;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var tenant = HttpContext.Items["Tenant"] as Tenant;
        if (tenant == null) return Unauthorized();
        
        var products = await _db.Products
            .Where(p => p.TenantId == tenant.Id && p.IsActive)
            .ToListAsync();
            
        return Ok(products);
    }
    
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetProduct(string slug)
    {
        var tenant = HttpContext.Items["Tenant"] as Tenant;
        if (tenant == null) return Unauthorized();
        
        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.TenantId == tenant.Id && p.Slug == slug);
            
        if (product == null) return NotFound();
        return Ok(product);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateProduct(Product product)
    {
        var tenant = HttpContext.Items["Tenant"] as Tenant;
        if (tenant == null) return Unauthorized();
        
        product.Id = Guid.NewGuid();
        product.TenantId = tenant.Id;
        
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        
        return Ok(product);
    }
}

// CartController.cs
[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;
    
    public CartController(AppDbContext db)
    {
        _db = db;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var tenant = HttpContext.Items["Tenant"] as Tenant;
        if (tenant == null) return Unauthorized();
        
        var sessionId = HttpContext.Session.Id;
        
        var cart = await _db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.TenantId == tenant.Id && c.SessionId == sessionId);
            
        if (cart == null)
        {
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                SessionId = sessionId,
                Items = new List<CartItem>()
            };
            _db.Carts.Add(cart);
            await _db.SaveChangesAsync();
        }
        
        return Ok(cart);
    }
    
    [HttpPost("add")]
    public async Task<IActionResult> AddToCart(Guid productId, int quantity = 1)
    {
        var tenant = HttpContext.Items["Tenant"] as Tenant;
        if (tenant == null) return Unauthorized();
        
        var cart = await GetOrCreateCart(tenant.Id);
        var product = await _db.Products.FindAsync(productId);
        
        if (product == null) return NotFound();
        
        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                Id = Guid.NewGuid(),
                CartId = cart.Id,
                ProductId = productId,
                Quantity = quantity
            });
        }
        
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        
        return Ok(cart);
    }
    
    private async Task<Cart> GetOrCreateCart(Guid tenantId)
    {
        var sessionId = HttpContext.Session.Id;
        var cart = await _db.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.SessionId == sessionId);
            
        if (cart == null)
        {
            cart = new Cart
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                SessionId = sessionId,
                Items = new List<CartItem>()
            };
            _db.Carts.Add(cart);
        }
        
        return cart;
    }
}