using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(SeverinoDbContext db, ILogger<ServicesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _db.categories
            .AsNoTracking()
            .Where(c => c.is_active == true)
            .OrderBy(c => c.sort_order)
            .ThenBy(c => c.name)
            .Select(c => new CategoryDto(c.id, c.name, c.slug, c.description, c.icon, true, c.sort_order))
            .ToListAsync();
        return Ok(categories);
    }

    [AllowAnonymous]
    [HttpGet("categories/{id:long}")]
    public async Task<IActionResult> GetCategoryById(long id)
    {
        var category = await _db.categories
            .AsNoTracking()
            .Where(c => c.id == (ulong)id && c.is_active == true)
            .FirstOrDefaultAsync();

        if (category is null)
            return NotFound();

        var services = await _db.services
            .AsNoTracking()
            .Where(s => s.category_id == category.id && s.is_active == true)
            .OrderBy(s => s.name)
            .Select(s => new ServiceDto(s.id, s.category_id, category.name, s.name, s.description, s.base_price, true))
            .ToListAsync();

        return Ok(new
        {
            category.id,
            category.name,
            category.slug,
            category.description,
            category.icon,
            category.sort_order,
            Services = services
        });
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetServices(
        [FromQuery] ulong? categoryId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.services
            .AsNoTracking()
            .Include(s => s.category)
            .Where(s => s.is_active == true);

        if (categoryId.HasValue)
            query = query.Where(s => s.category_id == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(s => (s.name != null && EF.Functions.Like(s.name.ToLower(), $"%{term}%")) ||
                                     (s.description != null && EF.Functions.Like(s.description.ToLower(), $"%{term}%")));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(s => s.category.name)
            .ThenBy(s => s.name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new ServiceDto(s.id, s.category_id, s.category.name, s.name, s.description, s.base_price, true))
            .ToListAsync();

        return Ok(new PagedResult<ServiceDto>(items, totalCount, page, pageSize));
    }

    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetServiceById(long id)
    {
        var service = await _db.services
            .AsNoTracking()
            .Include(s => s.category)
            .Where(s => s.id == (ulong)id && s.is_active == true)
            .Select(s => new ServiceDto(s.id, s.category_id, s.category.name, s.name, s.description, s.base_price, true))
            .FirstOrDefaultAsync();

        if (service is null)
            return NotFound();

        return Ok(service);
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyServices()
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (userIdClaim is null || !ulong.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role != "Provider")
            return Forbid();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var items = await _db.provider_services
            .AsNoTracking()
            .Include(ps => ps.service)
            .Where(ps => ps.provider_id == provider.id)
            .Select(ps => new ProviderServiceDto(ps.id, ps.provider_id, ps.service_id, ps.service.name, ps.service.description, ps.custom_price, ps.custom_radius_km, ps.is_active == true))
            .ToListAsync();

        return Ok(items);
    }

    [Authorize]
    [HttpPost("my")]
    public async Task<IActionResult> AddMyService([FromBody] VincularServiceRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (userIdClaim is null || !ulong.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role != "Provider")
            return Forbid();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var service = await _db.services.FindAsync(request.ServiceId);
        if (service is null || service.is_active != true)
            return BadRequest(new { message = "Servico invalido ou inativo." });

        var existing = await _db.provider_services.FirstOrDefaultAsync(ps => ps.provider_id == provider.id && ps.service_id == request.ServiceId);
        if (existing is not null)
            return BadRequest(new { message = "Servico ja vinculado ao seu perfil." });

        
var ps = new Severino.Infrastructure.Entities.Generated.provider_service
        {
            provider_id = provider.id,
            service_id = request.ServiceId,
            custom_price = request.CustomPrice,
            custom_radius_km = request.CustomRadiusKm,
            is_active = true,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.provider_services.Add(ps);
        await _db.SaveChangesAsync();

        return StatusCode(201, new ProviderServiceDto(ps.id, ps.provider_id, ps.service_id, service.name, service.description, ps.custom_price, ps.custom_radius_km, true));
    }

    [Authorize]
    [HttpPut("my/{id:long}")]
    public async Task<IActionResult> UpdateMyService(long id, [FromBody] UpdateProviderServiceRequest request)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (userIdClaim is null || !ulong.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role != "Provider")
            return Forbid();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var ps = await _db.provider_services
            .Include(x => x.service)
            .FirstOrDefaultAsync(x => x.id == (ulong)id && x.provider_id == provider.id);

        if (ps is null)
            return NotFound();

        ps.custom_price = request.CustomPrice;
        ps.custom_radius_km = request.CustomRadiusKm;
        ps.is_active = request.IsActive;
        ps.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new ProviderServiceDto(ps.id, ps.provider_id, ps.service_id, ps.service.name, ps.service.description, ps.custom_price, ps.custom_radius_km, ps.is_active == true));
    }

    [Authorize]
    [HttpDelete("my/{id:long}")]
    public async Task<IActionResult> DeleteMyService(long id)
    {
        var userIdClaim = User.FindFirst("sub")?.Value;
        if (userIdClaim is null || !ulong.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        if (role != "Provider")
            return Forbid();

        var provider = await _db.providers.FirstOrDefaultAsync(p => p.user_id == userId);
        if (provider is null)
            return NotFound(new { message = "Perfil de prestador nao encontrado." });

        var ps = await _db.provider_services
            .FirstOrDefaultAsync(x => x.id == (ulong)id && x.provider_id == provider.id);
        if (ps is null)
            return NotFound();

        ps.is_active = false;
        ps.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
