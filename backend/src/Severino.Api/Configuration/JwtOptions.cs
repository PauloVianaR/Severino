namespace Severino.Api.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "Severino";
    public string Audience { get; set; } = "Severino.Clients";
    public string Key { get; set; } = "CHANGE_ME_MINIMUM_32_CHARACTERS!!";
    public string SecretKey => Key;
    public int ExpirationMinutes { get; set; } = 15;
}