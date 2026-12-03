using Comercial360.Application.Ports.Out;
using Comercial360.Domain;

namespace Comercial360.Application.SecurityLogs;

public sealed class SecurityLogService(
    ISecurityLogRepository securityLogRepository,
    IUnitOfWork unitOfWork) : ISecurityLogService
{
    public async Task<SecurityLogItemDto> RegisterAsync(
        CreateSecurityLogRequest request,
        CancellationToken cancellationToken)
    {
        var log = new SecurityLog
        {
            Id = Guid.NewGuid(),
            EventType = request.EventType.Trim(),
            Action = request.Action.Trim(),
            UserIdentifier = string.IsNullOrWhiteSpace(request.UserIdentifier) ? "sistema" : request.UserIdentifier.Trim(),
            IpAddress = string.IsNullOrWhiteSpace(request.IpAddress) ? "0.0.0.0" : request.IpAddress.Trim(),
            Outcome = request.Outcome.Trim(),
            Details = request.Details?.Trim(),
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        securityLogRepository.Add(log);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SecurityLogItemDto(
            log.Id,
            log.EventType,
            log.Action,
            log.UserIdentifier,
            log.IpAddress,
            log.Outcome,
            log.Details,
            log.CreatedAtUtc);
    }

    public async Task<IReadOnlyCollection<SecurityLogItemDto>> GetRecentAsync(
        string? eventType,
        int take,
        CancellationToken cancellationToken)
    {
        var safeTake = Math.Clamp(take, 1, 200);
        var logs = await securityLogRepository.GetRecentAsync(eventType, safeTake, cancellationToken);

        return logs
            .Select(x => new SecurityLogItemDto(
                x.Id,
                x.EventType,
                x.Action,
                x.UserIdentifier,
                x.IpAddress,
                x.Outcome,
                x.Details,
                x.CreatedAtUtc))
            .ToArray();
    }
}