namespace MyStore.AlegraIntegration.Domain.Entities;

public class Warehouse
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;
    public string Name { get; set; } = null!;

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
    public ICollection<ProductWarehouseStock> ProductWarehouseStocks { get; set; } = new List<ProductWarehouseStock>();
}