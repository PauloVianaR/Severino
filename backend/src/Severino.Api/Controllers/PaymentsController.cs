using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Payments;
using Severino.Api.Services.Payment;
using Severino.Infrastructure.Data;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly IPagBankService _pagBank;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(SeverinoDbContext db, IPagBankService pagBank, ILogger<PaymentsController> logger)
    {
        _db = db;
        _pagBank = pagBank;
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
    public async Task<IActionResult> GetPayments()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        IQueryable<payment> query = _db.payments
            .AsNoTracking()
            .Include(p => p.order)
            .AsQueryable();

        if (role == "Client")
        {
            var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
            if (client is null) return NotFound(new { message = "Perfil de cliente nao encontrado." });
            query = query.Where(p => p.client_id == client.id);
        }
        else if (role == "Provider")
        {
            var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
            if (provider is null) return NotFound(new { message = "Perfil de prestador nao encontrado." });
            query = query.Where(p => p.provider_id == provider.id);
        }
        else
        {
            return Forbid();
        }

        var items = await query
            .OrderByDescending(p => p.created_at)
            .Select(p => new PaymentResponse(
                p.id,
                p.order_id,
                p.gross_amount,
                p.status,
                p.gateway,
                p.payment_method,
                p.paid_at,
                p.created_at))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetPaymentById(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var payment = await _db.payments
            .AsNoTracking()
            .Include(p => p.order)
            .FirstOrDefaultAsync(p => p.id == (ulong)id);

        if (payment is null) return NotFound();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role == "Client")
        {
            var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
            if (client is null || payment.client_id != client.id) return Forbid();
        }
        else if (role == "Provider")
        {
            var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
            if (provider is null || payment.provider_id != provider.id) return Forbid();
        }
        else
        {
            return Forbid();
        }

        return Ok(new PaymentResponse(
            payment.id,
            payment.order_id,
            payment.gross_amount,
            payment.status,
            payment.gateway,
            payment.payment_method,
            payment.paid_at,
            payment.created_at));
    }

    [HttpPost]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
        if (client is null)
            return NotFound(new { message = "Perfil de cliente nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider)
            .FirstOrDefaultAsync(o => o.id == request.OrderId);

        if (order is null) return NotFound(new { message = "Pedido nao encontrado." });
        if (order.client_id != client.id) return Forbid();

        var appFee = 0.05m; // TODO: ler da config
        var feeAmount = (order.final_amount ?? order.base_amount) * appFee;
        var providerNet = (order.final_amount ?? order.base_amount) - feeAmount;

        var pagBankOrderId = await _pagBank.CreateOrderPagBankAsync(order.final_amount ?? order.base_amount);

        var payment = new payment
        {
            order_id = order.id,
            client_id = client.id,
            provider_id = order.provider_id,
            gateway = "PagBank",
            gateway_order_id = pagBankOrderId,
            idempotency_key = Guid.NewGuid().ToString("N"),
            gross_amount = order.final_amount ?? order.base_amount,
            app_fee_amount = feeAmount,
            provider_net_amount = providerNet,
            currency = "BRL",
            payment_method = request.Method,
            status = "PENDING",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.payments.Add(payment);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Payment placeholder created {PaymentId} for order {OrderId}", payment.id, order.id);

        return StatusCode(201, new PaymentResponse(
            payment.id,
            payment.order_id,
            payment.gross_amount,
            payment.status,
            payment.gateway,
            payment.payment_method,
            payment.paid_at,
            payment.created_at));
    }

    [HttpGet("{id:long}/status")]
    public async Task<IActionResult> GetPaymentStatus(long id)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var payment = await _db.payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.id == (ulong)id);

        if (payment is null) return NotFound();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role == "Client")
        {
            var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
            if (client is null || payment.client_id != client.id) return Forbid();
        }
        else if (role == "Provider")
        {
            var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
            if (provider is null || payment.provider_id != provider.id) return Forbid();
        }
        else
        {
            return Forbid();
        }

        // Simulate PagBank status check
        var simulatedStatus = payment.id % 3 == 0 ? "REJECTED" : "APPROVED";
        var message = simulatedStatus == "APPROVED" ? "Pagamento aprovado (simulado)." : "Pagamento rejeitado (simulado).";

        return Ok(new PaymentStatusResponse(payment.id, simulatedStatus, message));
    }
}
