namespace MyStore.AlegraIntegration.Domain.Entities;

public class NumberTemplate
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;

    public string? Prefix { get; set; }
    public string Number { get; set; } = null!;
    public string? Text { get; set; }
    public string? DocumentType { get; set; }
    public string? FullNumber { get; set; }
    public string? FormattedNumber { get; set; }

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}