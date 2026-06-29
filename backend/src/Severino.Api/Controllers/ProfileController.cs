using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Profile;
using Severino.Api.Services.Auth;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(SeverinoDbContext db, IPasswordHasher passwordHasher, ILogger<ProfileController> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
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
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var user = await _db.users
            .AsNoTracking()
            .Include(u => u.client)
            .Include(u => u.provider)
            .FirstOrDefaultAsync(u => u.id == userId.Value);

        if (user is null) return NotFound();

        var response = new ProfileResponse(
            user.id,
            user.full_name,
            user.email,
            user.phone,
            user.role,
            user.status,
            user.client?.tax_id,
            user.client?.birth_date,
            user.provider?.primary_document,
            user.provider?.description,
            user.client?.latitude ?? user.provider?.latitude,
            user.client?.longitude ?? user.provider?.longitude,
            user.client?.radius_km ?? user.provider?.radius_km,
            user.provider?.default_service_radius_km,
            user.provider?.average_rating,
            user.provider?.total_reviews,
            user.created_at);

        return Ok(response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var user = await _db.users
            .Include(u => u.client)
            .Include(u => u.provider)
            .FirstOrDefaultAsync(u => u.id == userId.Value);

        if (user is null) return NotFound();

        if (!string.IsNullOrWhiteSpace(request.FullName))
            user.full_name = request.FullName.Trim();

        if (request.Phone is not null)
            user.phone = request.Phone;

        user.updated_at = DateTime.UtcNow;

        if (user.role == "Client" && user.client is not null)
        {
            if (request.TaxId is not null)
                user.client.tax_id = request.TaxId;
            if (request.BirthDate.HasValue)
                user.client.birth_date = request.BirthDate.Value;
            if (request.Latitude.HasValue)
                user.client.latitude = request.Latitude.Value;
            if (request.Longitude.HasValue)
                user.client.longitude = request.Longitude.Value;
            if (request.RadiusKm.HasValue)
                user.client.radius_km = request.RadiusKm.Value;
            user.client.updated_at = DateTime.UtcNow;
        }
        else if (user.role == "Provider" && user.provider is not null)
        {
            if (request.PrimaryDocument is not null)
                user.provider.primary_document = request.PrimaryDocument;
            if (request.Description is not null)
                user.provider.description = request.Description;
            if (request.Latitude.HasValue)
                user.provider.latitude = request.Latitude.Value;
            if (request.Longitude.HasValue)
                user.provider.longitude = request.Longitude.Value;
            if (request.RadiusKm.HasValue)
                user.provider.radius_km = request.RadiusKm.Value;
            if (request.DefaultServiceRadiusKm.HasValue)
                user.provider.default_service_radius_km = request.DefaultServiceRadiusKm.Value;
            user.provider.updated_at = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        var response = new ProfileResponse(
            user.id,
            user.full_name,
            user.email,
            user.phone,
            user.role,
            user.status,
            user.client?.tax_id,
            user.client?.birth_date,
            user.provider?.primary_document,
            user.provider?.description,
            user.client?.latitude ?? user.provider?.latitude,
            user.client?.longitude ?? user.provider?.longitude,
            user.client?.radius_km ?? user.provider?.radius_km,
            user.provider?.default_service_radius_km,
            user.provider?.average_rating,
            user.provider?.total_reviews,
            user.created_at);

        return Ok(response);
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var user = await _db.users.FirstOrDefaultAsync(u => u.id == userId.Value);
        if (user is null) return NotFound();

        if (!_passwordHasher.Verify(request.CurrentPassword, user.password_hash))
            return BadRequest(new { message = "Senha atual incorreta." });

        user.password_hash = _passwordHasher.Hash(request.NewPassword);
        user.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("avatar")]
    public async Task<IActionResult> UploadAvatar()
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var user = await _db.users.FirstOrDefaultAsync(u => u.id == userId.Value);
        if (user is null) return NotFound();

        // Placeholder: do not actually save file bytes; just store a simulated path
        var fakePath = $"/avatars/{user.id}_avatar.png";
        _logger.LogInformation("Avatar upload placeholder for user {UserId}: {Path}", user.id, fakePath);

        return Ok(new AvatarUploadResponse("Avatar salvo (placeholder).", fakePath));
    }
}
