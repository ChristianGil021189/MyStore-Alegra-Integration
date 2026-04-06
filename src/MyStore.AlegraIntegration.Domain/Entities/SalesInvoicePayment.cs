namespace MyStore.AlegraIntegration.Domain.Entities;

public class SalesInvoicePayment
{
    public int Id { get; set; }
    public int SalesInvoiceId { get; set; }
    public string AlegraId { get; set; } = null!;

    public string? Prefix { get; set; }
    public string Number { get; set; } = null!;
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Observations { get; set; }
    public string? Annotation { get; set; }
    public string? Status { get; set; }

    public SalesInvoice SalesInvoice { get; set; } = null!;
}