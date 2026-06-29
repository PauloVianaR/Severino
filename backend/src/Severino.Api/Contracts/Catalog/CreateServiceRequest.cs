namespace Severino.Api.Contracts.Catalog;

public sealed record CreateServiceRequest(
    ulong CategoryId,
    string Name,
    string? Description,
    decimal? BasePrice);
