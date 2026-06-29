using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Admin;
using Severino.Api.Contracts.Catalog;
using Severino.Infrastructure.Data;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/disputes")]
[Authorize(Roles = "Admin")]
public class DisputesController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<DisputesController> _logger;

    public DisputesController(SeverinoDbContext db, ILogger<DisputesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetDisputes(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 50) pageSize = 50;

        var query = _db.disputes
            .AsNoTracking()
            .Include(d => d.opened_by_user)
            .Include(d => d.appointment)
            .ThenInclude(a => a.order)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(d => d.status == status);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(d => d.created_at)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DisputeResponse(
                d.id,
                d.appointment_id,
                d.opened_by_user_id,
                d.opened_by_user.full_name,
                d.reason,
                d.description,
                d.status,
                d.created_at,
                d.resolved_at))
            .ToListAsync();

        return Ok(new PagedResult<DisputeResponse>(items, totalCount, page, pageSize));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetDisputeById(long id)
    {
        var dispute = await _db.disputes
            .AsNoTracking()
            .Include(d => d.opened_by_user)
            .FirstOrDefaultAsync(d => d.id == (ulong)id);

        if (dispute is null) return NotFound();

        return Ok(new DisputeResponse(
            dispute.id,
            dispute.appointment_id,
            dispute.opened_by_user_id,
            dispute.opened_by_user.full_name,
            dispute.reason,
            dispute.description,
            dispute.status,
            dispute.created_at,
            dispute.resolved_at));
    }

    [HttpPost("{id:long}/resolve")]
    public async Task<IActionResult> ResolveDispute(long id, [FromBody] ResolveDisputeRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value
                       ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim is null || !ulong.TryParse(userIdClaim, out var adminUserId))
            return Unauthorized();

        var dispute = await _db.disputes
            .Include(d => d.appointment)
            .ThenInclude(a => a.order)
            .ThenInclude(o => o.client)
            .ThenInclude(c => c.user)
            .Include(d => d.appointment)
            .ThenInclude(a => a.provider)
            .ThenInclude(p => p.user)
            .FirstOrDefaultAsync(d => d.id == (ulong)id);

        if (dispute is null) return NotFound();
        if (dispute.status != "OPEN")
            return BadRequest(new { message = "Disputa ja foi resolvida." });

        if (request.Winner != "client" && request.Winner != "provider")
            return BadRequest(new { message = "Ganhador deve ser 'client' ou 'provider'." });

        dispute.status = "RESOLVED";
        dispute.resolved_by_admin_id = adminUserId;
        dispute.resolution_notes = $"Resolvido em favor do {request.Winner}.";
        dispute.resolved_at = DateTime.UtcNow;

        // Update related order/appointment if needed
        if (dispute.appointment?.order is not null)
        {
            dispute.appointment.order.status = request.Winner == "client" ? "cancelled" : "completed";
            dispute.appointment.order.updated_at = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        var providerUserId = dispute.appointment?.provider?.user_id;
        var clientUserId = dispute.appointment?.order?.client?.user_id;

        ulong notifyUserId = request.Winner == "client"
            ? (providerUserId ?? clientUserId ?? 0)
            : (clientUserId ?? providerUserId ?? 0);

        var notification = new notification
        {
            user_id = notifyUserId,
            type = "dispute_resolved",
            title = "Disputa resolvida",
            message = $"A disputa do pedido foi resolvida em favor do {request.Winner}.",
            reference_type = "dispute",
            reference_id = dispute.id,
            status = "SENT",
            sent_at = DateTime.UtcNow,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.notifications.Add(notification);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Dispute {DisputeId} resolved by admin {AdminId} in favor of {Winner}", dispute.id, adminUserId, request.Winner);

        return Ok(new DisputeResponse(
            dispute.id,
            dispute.appointment_id,
            dispute.opened_by_user_id,
            dispute.opened_by_user.full_name,
            dispute.reason,
            dispute.description,
            dispute.status,
            dispute.created_at,
            dispute.resolved_at));
    }
}
