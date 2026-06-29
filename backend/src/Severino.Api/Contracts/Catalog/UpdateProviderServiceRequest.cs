namespace Severino.Api.Contracts.Catalog;

public sealed record UpdateProviderServiceRequest(
    decimal? CustomPrice,
    decimal? CustomRadiusKm,
    bool IsActive);
