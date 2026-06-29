using Severino.Infrastructure.Entities.Generated;

namespace Severino.Api.Services.Auth;

public interface ITokenService
{
    string GenerateAccessToken(user user);
    string GenerateRefreshToken();
    string HashRefreshToken(string token);
}
