using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Api.Contracts.Search;
using Severino.Api.Services;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly IConfigService _config;
    private readonly ILogger<SearchController> _logger;

    public SearchController(SeverinoDbContext db, IConfigService config, ILogger<SearchController> logger)
    {
        _db = db;
        _config = config;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet("services")]
    public async Task<IActionResult> SearchServices(
        [FromQuery] ulong? categoryId,
        [FromQuery] ulong? serviceId,
        [FromQuery] decimal lat,
        [FromQuery] decimal lng,
        [FromQuery] decimal? maxDistance,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] decimal? minRating,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var maxSearchRadiusStr = await _config.GetAsync("MaxSearchRadiusKm");
        var maxSearchRadius = decimal.TryParse(maxSearchRadiusStr, out var parsedRadius) ? parsedRadius : 100m;

        var effectiveMaxDistance = maxDistance ?? maxSearchRadius;
        if (effectiveMaxDistance > maxSearchRadius)
            effectiveMaxDistance = maxSearchRadius;

        var query = _db.provider_services
            .AsNoTracking()
            .Include(ps => ps.provider).ThenInclude(p => p.user)
            .Include(ps => ps.service).ThenInclude(s => s.category)
            .Where(ps => ps.is_active == true && ps.provider.is_active == true);

        if (categoryId.HasValue)
            query = query.Where(ps => ps.service.category_id == categoryId.Value);

        if (serviceId.HasValue)
            query = query.Where(ps => ps.service_id == serviceId.Value);

        if (minRating.HasValue)
            query = query.Where(ps => ps.provider.average_rating >= minRating.Value);

        var effectiveMinPrice = minPrice ?? 0m;
        var effectiveMaxPrice = maxPrice ?? decimal.MaxValue;

        query = query.Where(ps =>
            (ps.custom_price != null && ps.custom_price >= effectiveMinPrice && ps.custom_price <= effectiveMaxPrice) ||
            (ps.custom_price == null && ps.service.base_price >= effectiveMinPrice && ps.service.base_price <= effectiveMaxPrice));

        var rawResults = await query
            .Select(ps => new
            {
                ps.provider_id,
                Provider = ps.provider,
                User = ps.provider.user,
                ps.service_id,
                ServiceName = ps.service.name,
                Price = ps.custom_price ?? ps.service.base_price,
                ps.custom_radius_km,
                ProviderRadius = ps.provider.radius_km ?? ps.provider.default_service_radius_km
            })
            .ToListAsync();

        var grouped = rawResults
            .GroupBy(r => r.provider_id)
            .Select(g => new
            {
                ProviderId = g.Key,
                Provider = g.First().Provider,
                User = g.First().User,
                Services = g.Select(x => new ProviderServiceSearchItem(x.service_id, x.ServiceName, x.Price, x.custom_radius_km)).ToList(),
                ProviderRadius = g.First().ProviderRadius
            })
            .ToList();

        var results = new List<ProviderSearchResult>();
        foreach (var item in grouped)
        {
            var providerLat = item.Provider.latitude;
            var providerLng = item.Provider.longitude;
            if (providerLat == null || providerLng == null)
                continue;

            var distance = HaversineKm((double)lat, (double)lng, (double)providerLat.Value, (double)providerLng.Value);
            var effectiveRadius = (double)Math.Min(effectiveMaxDistance, item.ProviderRadius);
            if (distance > effectiveRadius)
                continue;

            results.Add(new ProviderSearchResult(
                item.ProviderId,
                item.User.full_name,
                null,
                item.Provider.average_rating,
                item.Provider.total_reviews,
                distance,
                item.Services.Min(s => s.Price),
                item.Services));
        }

        results = results
            .OrderBy(r => r.DistanceKm)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var totalCount = results.Count;

        return Ok(new PagedResult<ProviderSearchResult>(results, totalCount, page, pageSize));
    }

    [AllowAnonymous]
    [HttpGet("providers/{id:long}")]
    public async Task<IActionResult> GetProviderDetail(long id, [FromQuery] decimal? lat, [FromQuery] decimal? lng)
    {
        var provider = await _db.providers
            .AsNoTracking()
            .Include(p => p.user)
            .Include(p => p.provider_services).ThenInclude(ps => ps.service)
            .Include(p => p.reviews).ThenInclude(r => r.client).ThenInclude(c => c.user)
            .Where(p => p.id == (ulong)id && p.is_active == true)
            .FirstOrDefaultAsync();

        if (provider is null)
            return NotFound();

        double? distance = null;
        if (lat.HasValue && lng.HasValue && provider.latitude.HasValue && provider.longitude.HasValue)
            distance = HaversineKm((double)lat.Value, (double)lng.Value, (double)provider.latitude.Value, (double)provider.longitude.Value);

        var services = provider.provider_services
            .Where(ps => ps.is_active == true)
            .Select(ps => new ProviderServiceDetailItem(
                ps.service_id,
                ps.service.name,
                ps.service.description,
                ps.custom_price ?? ps.service.base_price,
                ps.custom_radius_km))
            .ToList();

        var reviews = provider.reviews
            .OrderByDescending(r => r.created_at)
            .Take(20)
            .Select(r => new ProviderReviewItem(
                r.id,
                r.client.user.full_name,
                r.rating,
                r.comment,
                r.created_at))
            .ToList();

        var response = new ProviderDetailResponse(
            provider.id,
            provider.user.full_name,
            null,
            provider.description,
            provider.average_rating,
            provider.total_reviews,
            distance,
            services,
            reviews);

        return Ok(response);
    }

    [Authorize]
    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearby(
        [FromQuery] ulong? categoryId,
        [FromQuery] ulong? serviceId,
        [FromQuery] decimal? maxDistance,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] decimal? minRating,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (userIdClaim is null || !ulong.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var client = await _db.clients.FirstOrDefaultAsync(c => c.user_id == userId);
        if (client is null)
            return BadRequest(new { message = "Perfil de cliente nao encontrado." });

        if (client.latitude == null || client.longitude == null)
            return BadRequest(new { message = "Localizacao do cliente nao configurada." });

        return await SearchServices(categoryId, serviceId, client.latitude.Value, client.longitude.Value, maxDistance, minPrice, maxPrice, minRating, page, pageSize);
    }

    private static double HaversineKm(double lat1, double lng1, double lat2, double lng2)
    {
        const double R = 6371.0;
        var dLat = DegreesToRadians(lat2 - lat1);
        var dLng = DegreesToRadians(lng2 - lng1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}
