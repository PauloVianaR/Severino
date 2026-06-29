namespace Severino.Api.Contracts.Orders;

public sealed record OpenDisputeRequest(string Reason, string? Description);