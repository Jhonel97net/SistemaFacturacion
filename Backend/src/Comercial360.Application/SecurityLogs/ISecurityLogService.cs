namespace Comercial360.Application.SecurityLogs;

public interface ISecurityLogService
{
    Task<SecurityLogItemDto> RegisterAsync(CreateSecurityLogRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<SecurityLogItemDto>> GetRecentAsync(string? eventType, int take, CancellationToken cancellationToken);
}