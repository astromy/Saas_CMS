namespace BackendApp.Models;

public class Product
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }  // Added ?
    public string Name { get; set; } = string.Empty;  // Initialized
    public string Description { get; set; } = string.Empty;  // Initialized
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Slug { get; set; } = string.Empty;  // Initialized
    public string ImageUrl { get; set; } = string.Empty;  // Initialized
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}