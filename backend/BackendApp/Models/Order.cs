namespace BackendApp.Models;

public class Order
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public virtual List<OrderItem> Items { get; set; } = new();
}