namespace Comercial360.Domain;

public sealed class SecurityLog
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string UserIdentifier { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}