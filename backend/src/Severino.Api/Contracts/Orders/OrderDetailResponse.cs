namespace Severino.Api.Contracts.Orders;

public sealed record OrderDetailResponse(
    ulong Id,
    string ServiceName,
    string? ProviderName,
    string? ClientName,
    string? ProviderPhone,
    string? ClientPhone,
    string Status,
    decimal BaseAmount,
    decimal? FinalAmount,
    DateTime? ScheduledDate,
    string? Notes,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<OrderTimelineEvent> Timeline);
