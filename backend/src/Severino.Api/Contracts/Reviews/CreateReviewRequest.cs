namespace Severino.Api.Contracts.Reviews;

public sealed record CreateReviewRequest(
    ulong OrderId,
    byte Rating,
    string? Comment);
