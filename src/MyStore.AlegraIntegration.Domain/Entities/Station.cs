namespace MyStore.AlegraIntegration.Domain.Entities;

public class Station
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string? TradeName { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Department { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }

    public ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}