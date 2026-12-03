using Comercial360.WebMvc.Application;

namespace Comercial360.WebMvc.ViewModels;

public sealed class SalesReportViewModel
{
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public IReadOnlyCollection<SaleReportItemResponse> Sales { get; set; } = [];
    public string? ErrorMessage { get; set; }
    public decimal GrandTotal => Sales.Sum(x => x.Total);
}