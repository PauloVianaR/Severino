namespace Severino.Api.Contracts.Catalog;

public sealed record ProviderServiceDto(
    ulong Id,
    ulong ProviderId,
    ulong ServiceId,
    string ServiceName,
    string? Description,
    decimal? CustomPrice,
    decimal? CustomRadiusKm,
    bool IsActive);
