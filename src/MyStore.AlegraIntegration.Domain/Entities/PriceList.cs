namespace MyStore.AlegraIntegration.Domain.Entities;

public class PriceList
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;
    public string Name { get; set; } = null!;

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();
}