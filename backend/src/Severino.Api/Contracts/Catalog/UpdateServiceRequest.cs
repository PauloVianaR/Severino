namespace Severino.Api.Contracts.Catalog;

public sealed record UpdateServiceRequest(
    ulong CategoryId,
    string Name,
    string? Description,
    decimal? BasePrice,
    bool IsActive);
