namespace BackendApp.Models;

public class Page
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}