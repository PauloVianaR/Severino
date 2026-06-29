using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Admin;
using Severino.Api.Contracts.Catalog;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/orders")]
[Authorize(Roles = "Admin")]
public class AdminOrdersController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<AdminOrdersController> _logger;

    public AdminOrdersController(SeverinoDbContext db, ILogger<AdminOrdersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllOrders(
        [FromQuery] string? status,
        [FromQuery] DateTime? dateFrom,
        [FromQuery] DateTime? dateTo,
        [FromQuery] ulong? clientId,
        [FromQuery] ulong? providerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 50) pageSize = 50;

        var query = _db.orders
            .AsNoTracking()
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .Include(o => o.provider)
            .ThenInclude(p => p.user)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.status == status);

        if (dateFrom.HasValue)
            query = query.Where(o => o.created_at >= dateFrom.Value);

        if (dateTo.HasValue)
            query = query.Where(o => o.created_at <= dateTo.Value);

        if (clientId.HasValue)
            query = query.Where(o => o.client_id == clientId.Value);

        if (providerId.HasValue)
            query = query.Where(o => o.provider_id == providerId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.created_at)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new AdminOrderResponse(
                o.id,
                o.client.user.full_name,
                o.provider.user.full_name,
                o.provider_service.service.name,
                o.status,
                o.base_amount,
                o.final_amount,
                o.desired_at,
                o.created_at))
            .ToListAsync();

        return Ok(new PagedResult<AdminOrderResponse>(items, totalCount, page, pageSize));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetOrderById(long id)
    {
        var order = await _db.orders
            .AsNoTracking()
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .Include(o => o.provider)
            .ThenInclude(p => p.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();

        return Ok(new AdminOrderResponse(
            order.id,
            order.client.user.full_name,
            order.provider.user.full_name,
            order.provider_service.service.name,
            order.status,
            order.base_amount,
            order.final_amount,
            order.desired_at,
            order.created_at));
    }

    [HttpPut("{id:long}/status")]
    public async Task<IActionResult> UpdateOrderStatus(long id, [FromBody] string status)
    {
        var order = await _db.orders.FindAsync((ulong)id);
        if (order is null) return NotFound();

        order.status = status;
        order.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Admin updated order {OrderId} status to {Status}", order.id, status);

        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var total = await _db.orders.CountAsync();
        var pending = await _db.orders.CountAsync(o => o.status == "pending");
        var accepted = await _db.orders.CountAsync(o => o.status == "accepted");
        var inProgress = await _db.orders.CountAsync(o => o.status == "in_progress");
        var completed = await _db.orders.CountAsync(o => o.status == "completed");
        var cancelled = await _db.orders.CountAsync(o => o.status == "cancelled");

        var revenue = (await _db.orders
                .Where(o => o.status == "confirmed" && o.final_amount.HasValue)
                .Select(o => o.final_amount ?? 0m)
                .ToListAsync())
            .Sum();

        var dailyRaw = await _db.orders
            .Where(o => o.status == "confirmed" && o.final_amount.HasValue)
            .Select(o => new { o.created_at, o.final_amount })
            .ToListAsync();

        var daily = dailyRaw
            .GroupBy(o => o.created_at.Date)
            .Select(g => new DailyRevenue(g.Key, g.Sum(o => o.final_amount ?? 0m)))
            .OrderBy(d => d.Date)
            .Take(30)
            .ToList();

        return Ok(new
        {
            Total = total,
            Pending = pending,
            Accepted = accepted,
            InProgress = inProgress,
            Completed = completed,
            Cancelled = cancelled,
            Revenue = revenue,
            DailyRevenue = daily
        });
    }
}
