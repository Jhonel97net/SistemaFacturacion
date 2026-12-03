using Comercial360.Application.Ports.Out;
using Comercial360.Domain;
using Microsoft.EntityFrameworkCore;

namespace Comercial360.Adapters.Persistence;

public sealed class EfSecurityLogRepository(Comercial360DbContext db) : ISecurityLogRepository
{
    public void Add(SecurityLog log) => db.SecurityLogs.Add(log);

    public async Task<IReadOnlyCollection<SecurityLog>> GetRecentAsync(
        string? eventType,
        int take,
        CancellationToken cancellationToken)
    {
        var query = db.SecurityLogs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(eventType))
            query = query.Where(x => x.EventType == eventType.Trim());

        return await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}