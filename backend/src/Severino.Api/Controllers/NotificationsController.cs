using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Notifications;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(SeverinoDbContext db, ILogger<NotificationsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    private ulong? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim is not null && ulong.TryParse(userIdClaim, out var userId))
            return userId;
        return null;
    }

    [HttpGet]
    public async Task<IActionResult> GetNotifications()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var items = await _db.notifications
            .AsNoTracking()
            .Where(n => n.user_id == userId.Value)
            .OrderByDescending(n => n.created_at)
            .Select(n => new NotificationResponse(
                n.id,
                n.type,
                n.title,
                n.message,
                n.reference_type,
                n.reference_id,
                n.status,
                n.read_at,
                n.created_at))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var count = await _db.notifications
            .CountAsync(n => n.user_id == userId.Value && n.read_at == null);

        return Ok(new UnreadCountResponse(count));
    }

    [HttpPut("{id:long}/read")]
    public async Task<IActionResult> MarkAsRead(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var notification = await _db.notifications
            .FirstOrDefaultAsync(n => n.id == (ulong)id && n.user_id == userId.Value);

        if (notification is null) return NotFound();

        notification.status = "READ";
        notification.read_at = DateTime.UtcNow;
        notification.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var notifications = await _db.notifications
            .Where(n => n.user_id == userId.Value && n.read_at == null)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.status = "READ";
            notification.read_at = DateTime.UtcNow;
            notification.updated_at = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
