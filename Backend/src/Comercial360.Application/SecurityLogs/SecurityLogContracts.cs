namespace Comercial360.Application.SecurityLogs;

public sealed record CreateSecurityLogRequest(
    string EventType,
    string Action,
    string UserIdentifier,
    string IpAddress,
    string Outcome,
    string? Details);

public sealed record SecurityLogItemDto(
    Guid Id,
    string EventType,
    string Action,
    string UserIdentifier,
    string IpAddress,
    string Outcome,
    string? Details,
    DateTimeOffset CreatedAtUtc);