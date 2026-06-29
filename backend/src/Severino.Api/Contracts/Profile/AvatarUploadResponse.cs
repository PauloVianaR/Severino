namespace Severino.Api.Contracts.Profile;

public sealed record AvatarUploadResponse(
    string Message,
    string? AvatarPath);
