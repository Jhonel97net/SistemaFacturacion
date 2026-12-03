using Comercial360.WebMvc.Application;

namespace Comercial360.WebMvc.Infrastructure.ApiClients;

public interface ISecurityLogApiClient
{
    Task<IReadOnlyCollection<SecurityLogItem>> GetRecentAsync(
        string? eventType, int take, CancellationToken cancellationToken);

    Task<(SecurityLogItem? Log, string? Error)> RegisterAsync(
        CreateSecurityLogRequest request, CancellationToken cancellationToken);
}