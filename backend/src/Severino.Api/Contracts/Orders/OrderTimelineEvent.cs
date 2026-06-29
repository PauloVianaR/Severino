namespace Severino.Api.Contracts.Orders;

public sealed record OrderTimelineEvent(string Status, DateTime Timestamp, string? Note);
