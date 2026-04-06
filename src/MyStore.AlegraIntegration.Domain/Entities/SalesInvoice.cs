namespace MyStore.AlegraIntegration.Domain.Entities;

public class SalesInvoice
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;

    public DateTime Date { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime IssuedAt { get; set; }

    public string? Observations { get; set; }
    public string? Annotation { get; set; }
    public string? TermsConditions { get; set; }
    public string Status { get; set; } = null!;

    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Balance { get; set; }

    public int DecimalPrecision { get; set; }
    public string? Term { get; set; }
    public string? Type { get; set; }
    public string? PaymentForm { get; set; }
    public string? PaymentMethod { get; set; }
    public string? BarCodeContent { get; set; }
    public string? CostCenter { get; set; }

    public int ClientId { get; set; }
    public int NumberTemplateId { get; set; }
    public int WarehouseId { get; set; }
    public int? StationId { get; set; }
    public int? SellerId { get; set; }
    public int PriceListId { get; set; }
    public int PrintingTemplateId { get; set; }

    public Client Client { get; set; } = null!;
    public NumberTemplate NumberTemplate { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public Station? Station { get; set; } = null!;
    public Seller? Seller { get; set; } = null!;
    public PriceList PriceList { get; set; } = null!;
    public PrintingTemplate PrintingTemplate { get; set; } = null!;

    public ICollection<SalesInvoiceItem> Items { get; set; } = new List<SalesInvoiceItem>();
    public ICollection<SalesInvoicePayment> Payments { get; set; } = new List<SalesInvoicePayment>();
}