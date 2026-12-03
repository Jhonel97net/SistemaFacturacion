using Comercial360.Application.SecurityLogs;
using Microsoft.AspNetCore.Mvc;

namespace Comercial360.Api.Adapters.In.Http;

[ApiController]
[Route("api/security-logs")]
public sealed class SecurityLogsController(ISecurityLogService securityLogService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(SecurityLogItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SecurityLogItemDto>> Register(
        [FromBody] CreateSecurityLogRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.EventType) ||
            string.IsNullOrWhiteSpace(request.Action) ||
            string.IsNullOrWhiteSpace(request.Outcome))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Solicitud inválida",
                detail: "EventType, Action y Outcome son obligatorios.");
        }

        var clientIp = string.IsNullOrWhiteSpace(request.IpAddress)
            ? HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1"
            : request.IpAddress;

        var normalizedRequest = request with { IpAddress = clientIp };
        var created = await securityLogService.RegisterAsync(normalizedRequest, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<SecurityLogItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<SecurityLogItemDto>>> GetRecent(
        [FromQuery] string? eventType,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var logs = await securityLogService.GetRecentAsync(eventType, take, cancellationToken);
        return Ok(logs);
    }
}