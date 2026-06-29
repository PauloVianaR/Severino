using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Severino.Api.Services.Auth;
using Severino.Infrastructure.Data;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Api.Controllers.Admin;

[ApiController]
[Route("api/admin")]
public class BootstrapController : ControllerBase
{
    private readonly SeverinoDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BootstrapController> _logger;

    public BootstrapController(
        SeverinoDbContext db,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        ILogger<BootstrapController> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpPost("bootstrap")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Bootstrap()
    {
        var expectedKey = _configuration["AdminBootstrap:Key"];
        var providedKey = Request.Headers["X-Bootstrap-Key"].FirstOrDefault();

        if (string.IsNullOrEmpty(expectedKey) || providedKey != expectedKey)
        {
            return Problem(detail: "Chave de bootstrap invalida.", statusCode: 403, title: "Acesso negado");
        }

        var adminExists = await _db.users.AnyAsync(u => u.role == "Admin");
        if (adminExists)
        {
            return Problem(detail: "Ja existe um administrador cadastrado.", statusCode: 400, title: "Bootstrap ja realizado");
        }

        var admin = new user
        {
            full_name = "Administrador Severino",
            email = "admin@severino.app",
            password_hash = _passwordHasher.Hash("SeverinoAdmin@2025"),
            role = "Admin",
            status = "Active",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.users.Add(admin);
        await _db.SaveChangesAsync();

        _logger.LogWarning("Admin bootstrap realizado. UserId={AdminId}", admin.id);

        return StatusCode(StatusCodes.Status201Created, new { Message = "Admin criado com sucesso.", Email = admin.email });
    }
}
