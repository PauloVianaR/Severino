namespace Severino.Api.Contracts.Admin;

public sealed record DisputeResponse(
    ulong Id,
    ulong AppointmentId,
    ulong OpenedByUserId,
    string OpenedByName,
    string Reason,
    string? Description,
    string Status,
    DateTime CreatedAt,
    DateTime? ResolvedAt);
