namespace MyStore.AlegraIntegration.Domain.Entities;

public class Seller
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? Identification { get; set; }
    public string? Observations { get; set; }

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}