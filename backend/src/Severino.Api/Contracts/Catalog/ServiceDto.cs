namespace Severino.Api.Contracts.Catalog;

public sealed record ServiceDto(
    ulong Id,
    ulong CategoryId,
    string CategoryName,
    string Name,
    string? Description,
    decimal? BasePrice,
    bool IsActive);
