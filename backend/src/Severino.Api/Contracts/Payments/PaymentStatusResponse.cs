namespace Severino.Api.Contracts.Payments;

public sealed record PaymentStatusResponse(
    ulong PaymentId,
    string Status,
    string? Message);
