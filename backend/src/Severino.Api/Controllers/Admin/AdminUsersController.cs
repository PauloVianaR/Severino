using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Admin;
using Severino.Api.Contracts.Catalog;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<AdminUsersController> _logger;

    public AdminUsersController(SeverinoDbContext db, ILogger<AdminUsersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] string? role,
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 50) pageSize = 50;

        var query = _db.users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.role == role);

        if (isActive.HasValue)
        {
            var status = isActive.Value ? "Active" : "Inactive";
            query = query.Where(u => u.status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(u =>
                (u.full_name != null && EF.Functions.Like(u.full_name.ToLower(), $"%{term}%")) ||
                (u.email != null && EF.Functions.Like(u.email.ToLower(), $"%{term}%")));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(u => u.created_at)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new AdminUserResponse(
                u.id,
                u.full_name,
                u.email,
                u.phone,
                u.role,
                u.status,
                u.last_login_at,
                u.created_at))
            .ToListAsync();

        return Ok(new PagedResult<AdminUserResponse>(items, totalCount, page, pageSize));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetUserById(long id)
    {
        var user = await _db.users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.id == (ulong)id);

        if (user is null) return NotFound();

        return Ok(new AdminUserResponse(
            user.id,
            user.full_name,
            user.email,
            user.phone,
            user.role,
            user.status,
            user.last_login_at,
            user.created_at));
    }

    [HttpPut("{id:long}/ban")]
    public async Task<IActionResult> ToggleBan(long id)
    {
        if (id == 1)
            return BadRequest(new { message = "Nao e possivel alterar o usuario raiz." });

        var user = await _db.users.FindAsync((ulong)id);
        if (user is null) return NotFound();

        user.status = user.status == "Active" ? "Inactive" : "Active";
        user.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Admin toggled user {UserId} status to {Status}", user.id, user.status);

        return Ok(new AdminUserResponse(
            user.id,
            user.full_name,
            user.email,
            user.phone,
            user.role,
            user.status,
            user.last_login_at,
            user.created_at));
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalClients = await _db.users.CountAsync(u => u.role == "Client");
        var totalProviders = await _db.users.CountAsync(u => u.role == "Provider");
        var totalAdmins = await _db.users.CountAsync(u => u.role == "Admin");
        var totalUsers = totalClients + totalProviders + totalAdmins;

        return Ok(new
        {
            TotalUsers = totalUsers,
            TotalClients = totalClients,
            TotalProviders = totalProviders,
            TotalAdmins = totalAdmins
        });
    }
}
