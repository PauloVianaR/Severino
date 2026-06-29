namespace Severino.Api.Contracts.Payments;

public sealed record CreatePaymentRequest(
    ulong OrderId,
    string Method,
    string? CardToken);
