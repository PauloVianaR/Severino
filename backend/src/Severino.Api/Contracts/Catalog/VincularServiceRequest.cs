namespace Severino.Api.Contracts.Catalog;

public sealed record VincularServiceRequest(
    ulong ServiceId,
    decimal? CustomPrice,
    decimal? CustomRadiusKm);
