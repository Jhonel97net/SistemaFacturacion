using Comercial360.WebMvc.Application;
using Comercial360.WebMvc.Infrastructure.ApiClients;
using Comercial360.WebMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Comercial360.WebMvc.Controllers;

public sealed class SecurityLogsController(
    ISecurityLogApiClient securityLogApiClient,
    ILogger<SecurityLogsController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? eventType, CancellationToken cancellationToken)
    {
        var model = new SecurityLogsIndexViewModel { FilterEventType = eventType };
        await LoadLogsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(SecurityLogsIndexViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadLogsAsync(model, cancellationToken);
            return View(nameof(Index), model);
        }

        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        var request = new CreateSecurityLogRequest(
            model.EventType,
            model.Action,
            model.UserIdentifier,
            clientIp,
            model.Outcome,
            model.Details);

        try
        {
            var (created, error) = await securityLogApiClient.RegisterAsync(request, cancellationToken);
            if (created is null)
            {
                model.ErrorMessage = error ?? "No se pudo registrar el evento de seguridad.";
            }
            else
            {
                model.SuccessMessage = $"Evento registrado correctamente (ID: {created.Id}).";
                model.Action = string.Empty;
                model.Details = string.Empty;
            }
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "No se pudo conectar con la API de seguridad.");
            model.ErrorMessage = "No se pudo conectar con el backend. Verifique que la API esté ejecutándose.";
        }

        await LoadLogsAsync(model, cancellationToken);
        return View(nameof(Index), model);
    }

    private async Task LoadLogsAsync(SecurityLogsIndexViewModel model, CancellationToken cancellationToken)
    {
        try
        {
            model.Logs = await securityLogApiClient.GetRecentAsync(model.FilterEventType, 50, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "No se pudo consultar la bitácora de seguridad.");
            model.ErrorMessage ??= "No se pudo conectar con el backend. Verifique que la API esté ejecutándose.";
        }
    }
}