namespace Comercial360.WebMvc.Application;

public sealed record CreateSecurityLogRequest(
    string EventType,
    string Action,
    string UserIdentifier,
    string IpAddress,
    string Outcome,
    string? Details);

public sealed record SecurityLogItem(
    Guid Id,
    string EventType,
    string Action,
    string UserIdentifier,
    string IpAddress,
    string Outcome,
    string? Details,
    DateTimeOffset CreatedAtUtc);