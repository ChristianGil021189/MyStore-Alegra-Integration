namespace MyStore.AlegraIntegration.Domain.Entities;

public class SalesInvoiceItem
{
    public int Id { get; set; }
    public int SalesInvoiceId { get; set; }
    public string AlegraId { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public string? Reference { get; set; }
    public decimal Quantity { get; set; }
    public string? ProductKey { get; set; }
    public string? Unit { get; set; }
    public decimal Total { get; set; }

    public SalesInvoice SalesInvoice { get; set; } = null!;
}