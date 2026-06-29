namespace Severino.Api.Contracts.Orders;

public sealed record OrderResponse(
    ulong Id,
    string ServiceName,
    string? ProviderName,
    string? ClientName,
    string Status,
    decimal TotalPrice,
    DateTime CreatedAt);
