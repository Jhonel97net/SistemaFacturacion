using Comercial360.Domain;

namespace Comercial360.Application.Ports.Out;

public interface ISecurityLogRepository
{
    void Add(SecurityLog log);
    Task<IReadOnlyCollection<SecurityLog>> GetRecentAsync(
        string? eventType,
        int take,
        CancellationToken cancellationToken);
}