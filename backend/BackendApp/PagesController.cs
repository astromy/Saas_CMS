using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BackendApp.Models;
using BackendApp.Data;

[ApiController]
[Route("api/pages")]
public class PagesController : ControllerBase
{
    private readonly AppDbContext _db;

    public PagesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Get(string slug)
    {
        var tenant = HttpContext.Items["Tenant"] as Tenant;

        if (tenant == null)
            return Unauthorized();

        var page = await _db.Pages
            .FirstOrDefaultAsync(p =>
                p.TenantId == tenant.Id &&
                p.Slug == slug);

        if (page == null)
            return NotFound();

        return Ok(page);
    }
}