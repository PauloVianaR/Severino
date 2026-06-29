using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Catalog;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers.Admin;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminServicesController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly ILogger<AdminServicesController> _logger;

    public AdminServicesController(SeverinoDbContext db, ILogger<AdminServicesController> logger)
    {
        _db = db;
        _logger = logger;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _db.categories
            .OrderBy(c => c.sort_order)
            .ThenBy(c => c.name)
            .Select(c => new CategoryDto(c.id, c.name, c.slug, c.description, c.icon, c.is_active == true, c.sort_order))
            .ToListAsync();
        return Ok(categories);
    }

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var exists = await _db.categories.AnyAsync(c => c.name == request.Name.Trim());
        if (exists)
            return BadRequest(new { message = "Categoria ja existe." });

        var category = new Severino.Infrastructure.Entities.Generated.category
        {
            name = request.Name.Trim(),
            slug = GenerateSlug(request.Name.Trim()),
            description = request.Description,
            icon = request.Icon,
            sort_order = request.SortOrder,
            is_active = true,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.categories.Add(category);
        await _db.SaveChangesAsync();
        return StatusCode(201, new CategoryDto(category.id, category.name, category.slug, category.description, category.icon, true, category.sort_order));
    }

    [HttpPut("categories/{id:long}")]
    public async Task<IActionResult> UpdateCategory(long id, [FromBody] UpdateCategoryRequest request)
    {
        var category = await _db.categories.FindAsync((ulong)id);
        if (category is null)
            return NotFound();

        var nameExists = await _db.categories.AnyAsync(c => c.id != (ulong)id && c.name == request.Name.Trim());
        if (nameExists)
            return BadRequest(new { message = "Ja existe outra categoria com este nome." });

        category.name = request.Name.Trim();
        category.slug = GenerateSlug(request.Name.Trim());
        category.description = request.Description;
        category.icon = request.Icon;
        category.is_active = request.IsActive;
        category.sort_order = request.SortOrder;
        category.updated_at = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new CategoryDto(category.id, category.name, category.slug, category.description, category.icon, category.is_active == true, category.sort_order));
    }

    [HttpDelete("categories/{id:long}")]
    public async Task<IActionResult> DeleteCategory(long id)
    {
        var category = await _db.categories.FindAsync((ulong)id);
        if (category is null)
            return NotFound();

        var hasActiveService = await _db.services.AnyAsync(s => s.category_id == category.id && s.is_active == true);
        if (hasActiveService)
            return Conflict(new { message = "Nao e possivel remover: categoria possui servicos ativos vinculados." });

        category.is_active = false;
        category.name = category.name + " (removido)";
        category.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("services")]
    public async Task<IActionResult> GetAllServices(
        [FromQuery] ulong? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.services
            .AsNoTracking()
            .Include(s => s.category)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(s => s.category_id == categoryId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(s => s.category.name)
            .ThenBy(s => s.name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new ServiceDto(s.id, s.category_id, s.category.name, s.name, s.description, s.base_price, s.is_active == true))
            .ToListAsync();

        return Ok(new PagedResult<ServiceDto>(items, totalCount, page, pageSize));
    }

    [HttpPost("services")]
    public async Task<IActionResult> CreateService([FromBody] CreateServiceRequest request)
    {
        var categoryExists = await _db.categories.AnyAsync(c => c.id == request.CategoryId && c.is_active == true);
        if (!categoryExists)
            return BadRequest(new { message = "Categoria invalida ou inativa." });

        var nameExists = await _db.services.AnyAsync(s => s.category_id == request.CategoryId && s.name == request.Name.Trim());
        if (nameExists)
            return BadRequest(new { message = "Ja existe um servico com este nome na categoria." });

        var service = new Severino.Infrastructure.Entities.Generated.service
        {
            category_id = request.CategoryId,
            name = request.Name.Trim(),
            description = request.Description,
            base_price = request.BasePrice,
            is_active = true,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.services.Add(service);
        await _db.SaveChangesAsync();
        return StatusCode(201, new ServiceDto(service.id, service.category_id, "", service.name, service.description, service.base_price, true));
    }

    [HttpPut("services/{id:long}")]
    public async Task<IActionResult> UpdateService(long id, [FromBody] UpdateServiceRequest request)
    {
        var service = await _db.services.FindAsync((ulong)id);
        if (service is null)
            return NotFound();

        var nameExists = await _db.services.AnyAsync(s => s.id != (ulong)id && s.category_id == request.CategoryId && s.name == request.Name.Trim());
        if (nameExists)
            return BadRequest(new { message = "Ja existe outro servico com este nome na categoria." });

        service.category_id = request.CategoryId;
        service.name = request.Name.Trim();
        service.description = request.Description;
        service.base_price = request.BasePrice;
        service.is_active = request.IsActive;
        service.updated_at = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(new ServiceDto(service.id, service.category_id, "", service.name, service.description, service.base_price, service.is_active == true));
    }

    [HttpDelete("services/{id:long}")]
    public async Task<IActionResult> DeleteService(long id)
    {
        var service = await _db.services.FindAsync((ulong)id);
        if (service is null)
            return NotFound();

        var hasActiveProviderService = await _db.provider_services.AnyAsync(ps => ps.service_id == service.id && ps.is_active == true);
        if (hasActiveProviderService)
            return Conflict(new { message = "Nao e possivel remover: servico possui prestadores ativos vinculados." });

        service.is_active = false;
        service.name = service.name + " (removido)";
        service.updated_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("services/{id:long}/providers")]
    public async Task<IActionResult> GetServiceProviders(long id)
    {
        var exists = await _db.services.AnyAsync(s => s.id == (ulong)id);
        if (!exists)
            return NotFound();

        var items = await _db.provider_services
            .AsNoTracking()
            .Include(ps => ps.provider)
            .ThenInclude(p => p.user)
            .Where(ps => ps.service_id == (ulong)id)
            .Select(ps => new ProviderServiceDto(ps.id, ps.provider_id, ps.service_id, ps.provider.user.full_name, ps.provider.description, ps.custom_price, ps.custom_radius_km, ps.is_active == true))
            .ToListAsync();

        return Ok(items);
    }

    private static string GenerateSlug(string name)
    {
        return Regex.Replace(name.ToLowerInvariant().Trim(), @"[^a-z0-9\s-]", "").Replace(' ', '-');
    }
}