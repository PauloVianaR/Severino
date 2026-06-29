using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Api.Contracts.Reviews;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(SeverinoDbContext db, ILogger<ReviewsController> logger)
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

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetReviews([FromQuery] ulong providerId)
    {
        var reviews = await _db.reviews
            .AsNoTracking()
            .Include(r => r.client)
            .ThenInclude(c => c.user)
            .Include(r => r.provider)
            .ThenInclude(p => p.user)
            .Where(r => r.provider_id == providerId)
            .OrderByDescending(r => r.created_at)
            .ToListAsync();

        return Ok(reviews.Select(r => new ReviewResponse(
            r.id,
            r.order_id,
            r.provider_id,
            r.provider.user.full_name,
            r.rating,
            r.comment,
            r.client.user.full_name,
            r.created_at)).ToList());
    }

    [Authorize(Roles = "Client")]
    [HttpPost]
    public async Task<IActionResult> CreateReview([FromBody] CreateReviewRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        if (request.Rating < 1 || request.Rating > 5)
            return BadRequest(new { message = "Avaliacao deve ser entre 1 e 5." });

        var client = await _db.clients
            .Include(c => c.user)
            .FirstOrDefaultAsync(c => c.user_id == userId.Value);
        if (client is null)
            return NotFound(new { message = "Perfil de cliente nao encontrado." });

        var order = await _db.orders
            .Include(o => o.provider)
            .Include(o => o.appointment)
            .FirstOrDefaultAsync(o => o.id == request.OrderId);

        if (order is null) return NotFound(new { message = "Pedido nao encontrado." });
        if (order.client_id != client.id) return Forbid();
        if (order.status != "confirmed")
            return BadRequest(new { message = "Pedido precisa estar confirmado para avaliar." });

        var existingReview = await _db.reviews
            .FirstOrDefaultAsync(r => r.order_id == order.id && r.client_id == client.id);

        if (existingReview is not null)
            return BadRequest(new { message = "Pedido ja foi avaliado." });

        var appointmentId = order.appointment?.id ?? 0;
        if (appointmentId == 0)
        {
            // Create a minimal appointment if missing
            var app = new Severino.Infrastructure.Entities.Generated.appointment
            {
                order_id = order.id,
                client_id = client.id,
                provider_id = order.provider_id,
                address_id = order.service_address_id,
                start_at = order.desired_at,
                final_amount = order.final_amount ?? order.base_amount,
                status = "COMPLETED",
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            };
            _db.appointments.Add(app);
            await _db.SaveChangesAsync();
            appointmentId = app.id;
        }

        var review = new Severino.Infrastructure.Entities.Generated.review
        {
            appointment_id = appointmentId,
            order_id = order.id,
            client_id = client.id,
            provider_id = order.provider_id,
            rating = request.Rating,
            comment = request.Comment,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.reviews.Add(review);
        await _db.SaveChangesAsync();

        // Update provider rating
        var provider = await _db.providers.FindAsync(order.provider_id);
        if (provider is not null)
        {
            var allRatings = await _db.reviews
                .Where(r => r.provider_id == provider.id)
                .Select(r => (int)r.rating)
                .ToListAsync();

            provider.average_rating = allRatings.Count > 0
                ? (decimal)allRatings.Average()
                : 0m;
            provider.total_reviews = allRatings.Count;
            provider.updated_at = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        _logger.LogInformation("Review {ReviewId} created for order {OrderId}", review.id, order.id);

        return StatusCode(201, new ReviewResponse(
            review.id,
            review.order_id,
            review.provider_id,
            provider?.user?.full_name ?? "",
            review.rating,
            review.comment,
            client.user.full_name,
            review.created_at));
    }

    [Authorize(Roles = "Provider")]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyReceivedReviews()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId.Value);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var reviews = await _db.reviews
            .AsNoTracking()
            .Include(r => r.client)
            .ThenInclude(c => c.user)
            .Where(r => r.provider_id == provider.id)
            .OrderByDescending(r => r.created_at)
            .ToListAsync();

        var providerName = await _db.users
            .Where(u => u.id == provider.user_id)
            .Select(u => u.full_name)
            .FirstOrDefaultAsync() ?? string.Empty;

        return Ok(reviews.Select(r => new ReviewResponse(
            r.id,
            r.order_id,
            r.provider_id,
            providerName,
            r.rating,
            r.comment,
            r.client.user.full_name,
            r.created_at)).ToList());
    }

    [Authorize(Roles = "Client")]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyReviews()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId.Value);
        if (client is null)
            return NotFound(new { message = "Perfil de cliente nao encontrado." });

        var reviews = await _db.reviews
            .AsNoTracking()
            .Include(r => r.client)
            .ThenInclude(c => c.user)
            .Include(r => r.provider)
            .ThenInclude(p => p.user)
            .Where(r => r.client_id == client.id)
            .OrderByDescending(r => r.created_at)
            .ToListAsync();

        var clientName = await _db.users
            .Where(u => u.id == client.user_id)
            .Select(u => u.full_name)
            .FirstOrDefaultAsync() ?? string.Empty;

        return Ok(reviews.Select(r => new ReviewResponse(
            r.id,
            r.order_id,
            r.provider_id,
            r.provider.user.full_name,
            r.rating,
            r.comment,
            clientName,
            r.created_at)).ToList());
    }
}
