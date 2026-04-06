namespace MyStore.AlegraIntegration.Domain.Entities;

public class PrintingTemplate
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? PageSize { get; set; }
    public string? SupportedPdfEngine { get; set; }

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}