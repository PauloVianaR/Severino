using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Admin;
using Severino.Api.Services;
using Severino.Infrastructure.Data;

namespace Severino.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/configs")]
[Authorize(Policy = "AdminOnly")]
public class ConfigsController : ControllerBase
{
    private readonly IConfigService _configService;
    private readonly SeverinoDbContext _db;

    public ConfigsController(IConfigService configService, SeverinoDbContext db)
    {
        _configService = configService;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var configs = await _configService.GetAllAsync();
        return Ok(configs);
    }

    [HttpGet("{key}")]
    public async Task<IActionResult> GetByKey(string key)
    {
        var entry = await _configService.GetEntryAsync(key);
        if (entry is null)
            return NotFound(new { message = $"Config '{key}' not found." });

        return Ok(entry);
    }

    [HttpPut("{key}")]
    public async Task<IActionResult> Update(string key, [FromBody] UpdateConfigRequest request)
    {
        var entry = await _configService.GetEntryAsync(key);
        if (entry is null)
            return NotFound(new { message = $"Config '{key}' not found." });

        if (!entry.IsEditable)
            return BadRequest(new { message = $"Config '{key}' is not editable." });

        var adminId = long.TryParse(User.FindFirstValue("sub"), out var id) ? id : (long?)null;
        var previousValue = entry.Value;

        await _configService.UpdateAsync(key, request.Value, adminId);

        var originIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        await _db.Database.ExecuteSqlInterpolatedAsync(
            $@"INSERT INTO admin_logs (admin_user_id, action, entity_type, entity_id, payload_before_json, payload_after_json, origin_ip, user_agent, created_at)
               VALUES ({adminId}, {"UPDATE_CONFIG"}, {"config"}, {entry.Id}, {$"{{\"value\":\"{previousValue}\"}}"}, {$"{{\"value\":\"{request.Value}\"}}"}, {originIp}, {userAgent}, CURRENT_TIMESTAMP)");

        return Ok(new { key, value = request.Value, message = "Config updated successfully." });
    }
}
