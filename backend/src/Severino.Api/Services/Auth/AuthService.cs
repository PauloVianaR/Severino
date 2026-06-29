using Microsoft.EntityFrameworkCore;
using Severino.Api.Contracts.Auth;
using Severino.Infrastructure.Data;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Api.Services.Auth;

public sealed class AuthService : IAuthService
{
    private const int RefreshTokenExpirationDays = 7;

    private readonly SeverinoDbContext _db;
    private readonly ILogger<AuthService> _logger;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        SeverinoDbContext db,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterClientAsync(RegisterClientRequest request, string? ip, string? userAgent)
    {
        await ValidateEmailUniqueAsync(request.Email);

        var user = new user
        {
            full_name = request.FullName,
            email = request.Email.ToLowerInvariant(),
            phone = request.Phone,
            password_hash = _passwordHasher.Hash(request.Password),
            role = "Client",
            status = "Active",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.users.Add(user);
        await _db.SaveChangesAsync();

        var client = new client
        {
            user_id = user.id,
            tax_id = request.TaxId,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.clients.Add(client);
        await _db.SaveChangesAsync();

        if (request.Address is not null)
        {
            await CreateAddressAsync(request.Address, user.id, client.id, null);
        }

        _logger.LogInformation("New client registered: {UserId} {Email}", user.id, user.email);
        return await GenerateAuthResponseAsync(user, ip, userAgent);
    }

    public async Task<AuthResponse> RegisterProviderAsync(RegisterProviderRequest request, string? ip, string? userAgent)
    {
        await ValidateEmailUniqueAsync(request.Email);

        var user = new user
        {
            full_name = request.FullName,
            email = request.Email.ToLowerInvariant(),
            phone = request.Phone,
            password_hash = _passwordHasher.Hash(request.Password),
            role = "Provider",
            status = "Active",
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.users.Add(user);
        await _db.SaveChangesAsync();

        var provider = new provider
        {
            user_id = user.id,
            primary_document = request.PrimaryDocument,
            description = request.Description,
            default_service_radius_km = request.ServiceRadiusKm > 0 ? request.ServiceRadiusKm : 10m,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.providers.Add(provider);
        await _db.SaveChangesAsync();

        if (request.Address is not null)
        {
            await CreateAddressAsync(request.Address, user.id, null, provider.id);
        }

        _logger.LogInformation("New provider registered: {UserId} {Email}", user.id, user.email);
        return await GenerateAuthResponseAsync(user, ip, userAgent);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, string? ip, string? userAgent)
    {
        var user = await _db.users.FirstOrDefaultAsync(u => u.email == request.Email.ToLowerInvariant());

        if (user is null || !_passwordHasher.Verify(request.Password, user.password_hash))
        {
            throw new UnauthorizedAccessException("Email ou senha invalidos.");
        }

        if (user.status is "Blocked" or "Inactive")
        {
            throw new UnauthorizedAccessException("Conta bloqueada ou inativa.");
        }

        user.last_login_at = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        _logger.LogInformation("Login completed: {UserId} {Email} Role={Role}", user.id, user.email, user.role);
        return await GenerateAuthResponseAsync(user, ip, userAgent);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken, string? ip, string? userAgent)
    {
        var tokenHash = _tokenService.HashRefreshToken(refreshToken);
        var existingToken = await _db.refresh_tokens
            .Include(token => token.user)
            .FirstOrDefaultAsync(token => token.token_hash == tokenHash);

        if (existingToken is null)
        {
            throw new UnauthorizedAccessException("Refresh token invalido.");
        }

        if (existingToken.revoked_at is not null)
        {
            await RevokeAllTokensAsync(existingToken.user_id);
            throw new UnauthorizedAccessException("Refresh token ja revogado. Todos os tokens foram invalidados.");
        }

        if (existingToken.expires_at < DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Refresh token expirado.");
        }

        var newPlainToken = _tokenService.GenerateRefreshToken();
        var newTokenHash = _tokenService.HashRefreshToken(newPlainToken);

        var newRefreshToken = new refresh_token
        {
            user_id = existingToken.user_id,
            token_hash = newTokenHash,
            created_at = DateTime.UtcNow,
            expires_at = DateTime.UtcNow.AddDays(RefreshTokenExpirationDays),
            origin_ip = ip,
            user_agent = userAgent
        };

        _db.refresh_tokens.Add(newRefreshToken);
        await _db.SaveChangesAsync();

        existingToken.revoked_at = DateTime.UtcNow;
        existingToken.replaced_by_id = newRefreshToken.id;
        await _db.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(existingToken.user);

        return new AuthResponse(
            accessToken,
            newPlainToken,
            900,
            existingToken.user.role,
            existingToken.user.id,
            existingToken.user.full_name);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var tokenHash = _tokenService.HashRefreshToken(refreshToken);
        var existingToken = await _db.refresh_tokens.FirstOrDefaultAsync(token => token.token_hash == tokenHash);

        if (existingToken is not null && existingToken.revoked_at is null)
        {
            existingToken.revoked_at = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public async Task RevokeAllTokensAsync(ulong userId)
    {
        var activeTokens = await _db.refresh_tokens
            .Where(token => token.user_id == userId && token.revoked_at == null)
            .ToListAsync();

        foreach (var token in activeTokens)
        {
            token.revoked_at = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
    }

    private async Task ValidateEmailUniqueAsync(string email)
    {
        var exists = await _db.users.AnyAsync(user => user.email == email.ToLowerInvariant());
        if (exists)
        {
            throw new InvalidOperationException("Email ja cadastrado.");
        }
    }

    private async Task<AuthResponse> GenerateAuthResponseAsync(user user, string? ip, string? userAgent)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);

        var refreshTokenEntity = new refresh_token
        {
            user_id = user.id,
            token_hash = refreshTokenHash,
            created_at = DateTime.UtcNow,
            expires_at = DateTime.UtcNow.AddDays(RefreshTokenExpirationDays),
            origin_ip = ip,
            user_agent = userAgent
        };

        _db.refresh_tokens.Add(refreshTokenEntity);
        await _db.SaveChangesAsync();

        return new AuthResponse(
            accessToken,
            refreshToken,
            900,
            user.role,
            user.id,
            user.full_name);
    }

    private async Task CreateAddressAsync(AddressRequest addressRequest, ulong userId, ulong? clientId, ulong? providerId)
    {
        var latitude = addressRequest.Latitude ?? -23.5505m;
        var longitude = addressRequest.Longitude ?? -46.6333m;

        var address = new address
        {
            user_id = userId,
            client_id = clientId,
            provider_id = providerId,
            address_type = "Primary",
            street = addressRequest.Street,
            number = addressRequest.Number,
            complement = addressRequest.Complement,
            district = addressRequest.District,
            city = addressRequest.City,
            state = addressRequest.State,
            zip_code = addressRequest.ZipCode,
            latitude = addressRequest.Latitude,
            longitude = addressRequest.Longitude,
            is_primary = true,
            created_at = DateTime.UtcNow,
            updated_at = DateTime.UtcNow
        };

        _db.addresses.Add(address);
        await _db.SaveChangesAsync();
    }
}