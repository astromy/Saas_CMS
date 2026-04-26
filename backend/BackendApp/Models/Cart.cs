namespace BackendApp.Models;

public class Cart
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public virtual List<CartItem> Items { get; set; } = new();
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}