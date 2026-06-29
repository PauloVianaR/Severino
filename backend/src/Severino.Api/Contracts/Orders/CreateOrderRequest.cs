namespace Severino.Api.Contracts.Orders;

public sealed record CreateOrderRequest(
    ulong ProviderServiceId,
    DateTime? ScheduledDate,
    string? Notes);
