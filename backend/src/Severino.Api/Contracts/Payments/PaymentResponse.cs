namespace Severino.Api.Contracts.Payments;

public sealed record PaymentResponse(
    ulong Id,
    ulong OrderId,
    decimal GrossAmount,
    string Status,
    string Gateway,
    string? PaymentMethod,
    DateTime? PaidAt,
    DateTime CreatedAt);
