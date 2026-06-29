namespace Severino.Api.Contracts.Admin;

public sealed record AdminOrderResponse(
    ulong Id,
    string ClientName,
    string ProviderName,
    string ServiceName,
    string Status,
    decimal BaseAmount,
    decimal? FinalAmount,
    DateTime? DesiredAt,
    DateTime CreatedAt);
