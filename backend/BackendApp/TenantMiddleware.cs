using Microsoft.EntityFrameworkCore;
using BackendApp.Models;
using BackendApp.Data;

namespace BackendApp;
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, AppDbContext db)
    {
        var host = context.Request.Host.Host;

        var tenant = await db.Tenants
            .FirstOrDefaultAsync(t => host.Contains(t.Subdomain));

        // TEMP FIX for dev
        tenant ??= await db.Tenants.FirstOrDefaultAsync();

        context.Items["Tenant"] = tenant;

        await _next(context);
    }
}