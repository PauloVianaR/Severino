using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Api.Contracts.Orders;
using Severino.Infrastructure.Data;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(SeverinoDbContext db, ILogger<OrdersController> logger)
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

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 50) pageSize = 50;

        IQueryable<order> query = _db.orders
            .AsNoTracking()
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.provider)
            .ThenInclude(p => p.user)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .AsQueryable();

        if (role == "Client")
        {
            var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
            if (client is null) return NotFound(new { message = "Perfil de cliente nao encontrado." });
            query = query.Where(o => o.client_id == client.id);
        }
        else if (role == "Provider")
        {
            var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
            if (provider is null) return NotFound(new { message = "Perfil de prestador nao encontrado." });
            query = query.Where(o => o.provider_id == provider.id);
        }
        else
        {
            return Forbid();
        }

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.status == status);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.created_at)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderResponse(
                o.id,
                o.provider_service.service.name,
                o.provider.user.full_name,
                o.client.user.full_name,
                o.status,
                o.final_amount ?? o.base_amount,
                o.created_at))
            .ToListAsync();

        return Ok(new PagedResult<OrderResponse>(items, totalCount, page, pageSize));
    }

    [Authorize]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetOrderById(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var order = await _db.orders
            .AsNoTracking()
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.provider)
            .ThenInclude(p => p.user)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var isClient = role == "Client";
        var isProvider = role == "Provider";

        if (isClient)
        {
            var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
            if (client is null || order.client_id != client.id) return Forbid();
        }
        else if (isProvider)
        {
            var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
            if (provider is null || order.provider_id != provider.id) return Forbid();
        }
        else
        {
            return Forbid();
        }

        var timeline = new List<OrderTimelineEvent>
        {
            new("Criado", order.created_at, null),
            new(order.status, order.updated_at, order.notes)
        };

        var detail = new OrderDetailResponse(
            order.id,
            order.provider_service.service.name,
            order.provider.user.full_name,
            order.client.user.full_name,
            order.provider.user.phone,
            order.client.user.phone,
            order.status,
            order.base_amount,
            order.final_amount,
            order.desired_at,
            order.notes,
            order.created_at,
            order.updated_at,
            timeline);

        return Ok(detail);
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var client = await _db.clients
            .Include(c => c.user)
            .FirstOrDefaultAsync(c => c.user_id == userId.Value);
        if (client is null)
            return NotFound(new { message = "Perfil de cliente nao encontrado." });

        var providerService = await _db.provider_services
            .Include(ps => ps.service)
            .ThenInclude(s => s.category)
            .Include(ps => ps.provider)
            .ThenInclude(p => p.user)
            .FirstOrDefaultAsync(ps => ps.id == request.ProviderServiceId && ps.is_active == true);

        if (providerService is null)
            return BadRequest(new { message = "Servico do prestador nao encontrado ou inativo." });

        var serviceAddress = await _db.addresses
            .FirstOrDefaultAsync(a => a.client_id == client.id && a.is_primary == true);

        if (serviceAddress is null)
            serviceAddress = await _db.addresses.FirstOrDefaultAsync(a => a.client_id == client.id);

        if (serviceAddress is null)
            return BadRequest(new { message = "Cliente precisa ter um endereco cadastrado." });

        var price = providerService.custom_price ?? providerService.service.base_price ?? 0m;

        var order = new order
        {
            client_id = client.id,
            provider_id = providerService.provider_id,
            category_id = providerService.service.category_id,
            provider_service_id = providerService.id,
            service_address_id = serviceAddress.id,
            title = providerService.service.name,
            description = providerService.service.description,
            base_amount = price,
            final_amount = price,
            desired_at = request.ScheduledDate ?? DateTime.UtcNow.AddDays(1),
            status = "pending",
            notes = request.Notes,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.orders.Add(order);
        await _db.SaveChangesAsync();

        // Also create appointment to satisfy future constraints
        var appointment = new appointment
        {
            order_id = order.id,
            client_id = client.id,
            provider_id = providerService.provider_id,
            address_id = serviceAddress.id,
            start_at = order.desired_at,
            final_amount = price,
            status = "SCHEDULED",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.appointments.Add(appointment);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} created by client {ClientId}", order.id, client.id);

        return StatusCode(201, new OrderResponse(
            order.id,
            providerService.service.name,
            providerService.provider.user.full_name,
            client.user.full_name,
            order.status,
            order.final_amount ?? order.base_amount,
            order.created_at));
    }

    [Authorize(Roles = "Provider")]
    [HttpPut("{id:long}/accept")]
    public async Task<IActionResult> AcceptOrder(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();
        if (order.provider_id != provider.id) return Forbid();
        if (order.status != "pending")
            return BadRequest(new { message = "Pedido nao esta pendente." });

        order.status = "accepted";
        order.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await CreateNotificationAsync(
            order.client.user_id,
            "order_update",
            "Pedido aceito",
            $"Seu pedido {order.id} foi aceito pelo prestador.",
            "order",
            order.id);

        return Ok(new OrderResponse(
            order.id,
            order.provider_service.service.name,
            null,
            null,
            order.status,
            order.final_amount ?? order.base_amount,
            order.created_at));
    }

    [Authorize(Roles = "Provider")]
    [HttpPut("{id:long}/reject")]
    public async Task<IActionResult> RejectOrder(long id, [FromBody] UpdateOrderStatusRequest? request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();
        if (order.provider_id != provider.id) return Forbid();
        if (order.status != "pending")
            return BadRequest(new { message = "Pedido nao esta pendente." });

        order.status = "cancelled";
        order.notes = string.IsNullOrWhiteSpace(request?.Reason)
            ? "Pedido recusado pelo prestador."
            : $"Pedido recusado: {request.Reason}";
        order.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await CreateNotificationAsync(
            order.client.user_id,
            "order_update",
            "Pedido recusado",
            $"Seu pedido {order.id} foi recusado pelo prestador.",
            "order",
            order.id);

        return Ok(new OrderResponse(
            order.id,
            order.provider_service.service.name,
            null,
            null,
            order.status,
            order.final_amount ?? order.base_amount,
            order.created_at));
    }

    [Authorize(Roles = "Provider")]
    [HttpPut("{id:long}/start")]
    public async Task<IActionResult> StartOrder(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();
        if (order.provider_id != provider.id) return Forbid();
        if (order.status != "accepted")
            return BadRequest(new { message = "Pedido precisa estar aceito para iniciar." });

        order.status = "in_progress";
        order.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var app = await _db.appointments.FirstOrDefaultAsync(a => a.order_id == order.id);
        if (app is not null)
        {
            app.status = "IN_PROGRESS";
            app.started_at = DateTime.UtcNow;
            app.updated_at = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return Ok(new OrderResponse(
            order.id,
            order.provider_service.service.name,
            null,
            null,
            order.status,
            order.final_amount ?? order.base_amount,
            order.created_at));
    }

    [Authorize(Roles = "Provider")]
    [HttpPut("{id:long}/complete")]
    public async Task<IActionResult> CompleteOrder(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();
        if (order.provider_id != provider.id) return Forbid();
        if (order.status != "in_progress")
            return BadRequest(new { message = "Pedido precisa estar em andamento para concluir." });

        order.status = "completed";
        order.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var app = await _db.appointments.FirstOrDefaultAsync(a => a.order_id == order.id);
        if (app is not null)
        {
            app.status = "AWAITING_CONFIRMATION";
            app.awaiting_confirmation_at = DateTime.UtcNow;
            app.updated_at = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        await CreateNotificationAsync(
            order.client.user_id,
            "order_update",
            "Pedido concluido",
            $"Seu pedido {order.id} foi concluido. Confirme a conclusao.",
            "order",
            order.id);

        return Ok(new OrderResponse(
            order.id,
            order.provider_service.service.name,
            null,
            null,
            order.status,
            order.final_amount ?? order.base_amount,
            order.created_at));
    }

    [Authorize(Roles = "Client")]
    [HttpPut("{id:long}/confirm")]
    public async Task<IActionResult> ConfirmOrder(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
        if (client is null)
            return NotFound(new { message = "Perfil de cliente nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider_service)
            .ThenInclude(ps => ps.service)
            .Include(o => o.provider)
            .ThenInclude(p => p.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();
        if (order.client_id != client.id) return Forbid();
        if (order.status != "completed")
            return BadRequest(new { message = "Pedido precisa estar concluido para confirmar." });

        order.status = "confirmed";
        order.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var app = await _db.appointments.FirstOrDefaultAsync(a => a.order_id == order.id);
        if (app is not null)
        {
            app.status = "COMPLETED";
            app.client_confirmed_at = DateTime.UtcNow;
            app.completed_at = DateTime.UtcNow;
            app.updated_at = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        await CreateNotificationAsync(
            order.provider.user_id,
            "order_update",
            "Pedido confirmado",
            $"O cliente confirmou a conclusao do pedido {order.id}.",
            "order",
            order.id);

        // Placeholder: trigger automatic payment
        _logger.LogInformation("Payment trigger placeholder for order {OrderId}", order.id);

        return Ok(new OrderResponse(
            order.id,
            order.provider_service.service.name,
            null,
            null,
            order.status,
            order.final_amount ?? order.base_amount,
            order.created_at));
    }

    [Authorize(Roles = "Client,Provider")]
    [HttpPost("{id:long}/disputes")]
    public async Task<IActionResult> OpenDispute(long id, [FromBody] OpenDisputeRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var order = await _db.orders
            .Include(o => o.client)
            .ThenInclude(c => c.user)
            .Include(o => o.provider)
            .ThenInclude(p => p.user)
            .FirstOrDefaultAsync(o => o.id == (ulong)id);

        if (order is null) return NotFound();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var isClient = role == "Client" && order.client?.user_id == userId.Value;
        var isProvider = role == "Provider" && order.provider?.user_id == userId.Value;

        if (!isClient && !isProvider) return Forbid();

        var appointment = await _db.appointments.FirstOrDefaultAsync(a => a.order_id == order.id);
        if (appointment is null)
            return BadRequest(new { message = "Pedido nao possui atendimento associado." });

        var existingDispute = await _db.disputes.AnyAsync(d => d.appointment_id == appointment.id);
        if (existingDispute)
            return BadRequest(new { message = "Ja existe uma disputa aberta para este pedido." });

        var dispute = new dispute
        {
            appointment_id = appointment.id,
            opened_by_user_id = userId.Value,
            reason = string.IsNullOrWhiteSpace(request.Reason) ? "Pedido com problema" : request.Reason,
            description = request.Description,
            status = "OPEN",
            created_at = DateTime.UtcNow,
        };

        _db.disputes.Add(dispute);
        await _db.SaveChangesAsync();

        return StatusCode(201, new
        {
            id = dispute.id,
            appointmentId = dispute.appointment_id,
            reason = dispute.reason,
            status = dispute.status
        });
    }

    private async Task CreateNotificationAsync(ulong userId, string type, string title, string message, string? referenceType, ulong? referenceId)
    {
        var notification = new notification
        {
            user_id = userId,
            type = type,
            title = title,
            message = message,
            reference_type = referenceType,
            reference_id = referenceId,
            status = "SENT",
            sent_at = DateTime.UtcNow,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.notifications.Add(notification);
        await _db.SaveChangesAsync();
    }
}
