using System.Net.Http.Json;
using Comercial360.WebMvc.Application;
using Microsoft.AspNetCore.Mvc;

namespace Comercial360.WebMvc.Infrastructure.ApiClients;

public sealed class SecurityLogApiClient(HttpClient http) : ISecurityLogApiClient
{
    public async Task<IReadOnlyCollection<SecurityLogItem>> GetRecentAsync(
        string? eventType, int take, CancellationToken cancellationToken)
    {
        var uri = string.IsNullOrWhiteSpace(eventType)
            ? $"api/security-logs?take={take}"
            : $"api/security-logs?eventType={Uri.EscapeDataString(eventType.Trim())}&take={take}";

        using var response = await http.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyCollection<SecurityLogItem>>(cancellationToken)
            ?? [];
    }

    public async Task<(SecurityLogItem? Log, string? Error)> RegisterAsync(
        CreateSecurityLogRequest request, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync("api/security-logs", request, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            var created = await response.Content.ReadFromJsonAsync<SecurityLogItem>(cancellationToken);
            return (created, null);
        }

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(cancellationToken);
        var error = problem?.Detail ?? problem?.Title ?? $"La API respondió HTTP {(int)response.StatusCode}.";
        return (null, error);
    }
}