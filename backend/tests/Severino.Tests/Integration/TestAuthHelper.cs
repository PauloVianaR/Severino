using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Tests.Integration;

public static class TestAuthHelper
{
    private const string TestKey = "TEST_KEY_32_CHARS_MINIMUM_LENGTH!!";
    private static readonly SymmetricSecurityKey SigningKey = new(Encoding.UTF8.GetBytes(TestKey));

    public static string GenerateAccessToken(user user)
    {
        var credentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);
        var handler = new JwtSecurityTokenHandler();

        var token = handler.CreateJwtSecurityToken(
            issuer: "Severino",
            audience: "Severino.Clients",
            subject: new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, user.role),
                new Claim("name", user.full_name)
            }),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        return handler.WriteToken(token);
    }

    public static string GenerateAccessToken(ulong userId, string email, string role, string fullName)
    {
        var credentials = new SigningCredentials(SigningKey, SecurityAlgorithms.HmacSha256);
        var handler = new JwtSecurityTokenHandler();

        var token = handler.CreateJwtSecurityToken(
            issuer: "Severino",
            audience: "Severino.Clients",
            subject: new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, role),
                new Claim("name", fullName)
            }),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        return handler.WriteToken(token);
    }
}