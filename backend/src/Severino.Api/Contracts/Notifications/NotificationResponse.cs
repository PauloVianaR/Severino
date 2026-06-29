namespace Severino.Api.Contracts.Notifications;

public sealed record NotificationResponse(
    ulong Id,
    string Type,
    string Title,
    string Message,
    string? ReferenceType,
    ulong? ReferenceId,
    string Status,
    DateTime? ReadAt,
    DateTime CreatedAt);
