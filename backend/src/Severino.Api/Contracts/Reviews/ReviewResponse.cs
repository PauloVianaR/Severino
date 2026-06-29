namespace Severino.Api.Contracts.Reviews;

public sealed record ReviewResponse(
    ulong Id,
    ulong OrderId,
    ulong ProviderId,
    string ProviderName,
    byte Rating,
    string? Comment,
    string ReviewerName,
    DateTime CreatedAt);
