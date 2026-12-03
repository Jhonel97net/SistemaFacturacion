using System.ComponentModel.DataAnnotations;
using Comercial360.WebMvc.Application;

namespace Comercial360.WebMvc.ViewModels;

public sealed class SecurityLogsIndexViewModel
{
    public string? FilterEventType { get; set; }
    public IReadOnlyCollection<SecurityLogItem> Logs { get; set; } = [];
    public string? ErrorMessage { get; set; }
    public string? SuccessMessage { get; set; }

    [Required(ErrorMessage = "Seleccione o ingrese el tipo de evento.")]
    public string EventType { get; set; } = "AUTH";

    [Required(ErrorMessage = "La acción es obligatoria.")]
    public string Action { get; set; } = string.Empty;

    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public string UserIdentifier { get; set; } = "admin@comercial360.local";

    [Required(ErrorMessage = "El resultado es obligatorio.")]
    public string Outcome { get; set; } = "SUCCESS";

    public string? Details { get; set; }
}