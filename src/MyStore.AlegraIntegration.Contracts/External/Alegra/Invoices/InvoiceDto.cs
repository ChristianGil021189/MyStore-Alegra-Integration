using System.Text.Json.Serialization;

namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

public sealed class InvoiceDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("dueDate")]
    public string? DueDate { get; set; }

    [JsonPropertyName("datetime")]
    public string? DateTime { get; set; }

    [JsonPropertyName("observations")]
    public string? Observations { get; set; }

    [JsonPropertyName("anotation")]
    public string? Anotation { get; set; }

    [JsonPropertyName("termsConditions")]
    public string? TermsConditions { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("subtotal")]
    public decimal? Subtotal { get; set; }

    [JsonPropertyName("discount")]
    public decimal? Discount { get; set; }

    [JsonPropertyName("tax")]
    public decimal? Tax { get; set; }

    [JsonPropertyName("total")]
    public decimal? Total { get; set; }

    [JsonPropertyName("totalPaid")]
    public decimal? TotalPaid { get; set; }

    [JsonPropertyName("balance")]
    public decimal? Balance { get; set; }

    [JsonPropertyName("decimalPrecision")]
    public string? DecimalPrecision { get; set; }

    [JsonPropertyName("term")]
    public string? Term { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("paymentForm")]
    public string? PaymentForm { get; set; }

    [JsonPropertyName("paymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonPropertyName("barCodeContent")]
    public string? BarCodeContent { get; set; }

    [JsonPropertyName("costCenter")]
    public string? CostCenter { get; set; }

    [JsonPropertyName("client")]
    public InvoiceClientDto? Client { get; set; }

    [JsonPropertyName("numberTemplate")]
    public InvoiceNumberTemplateDto? NumberTemplate { get; set; }

    [JsonPropertyName("warehouse")]
    public InvoiceWarehouseDto? Warehouse { get; set; }

    [JsonPropertyName("station")]
    public InvoiceStationDto? Station { get; set; }

    [JsonPropertyName("seller")]
    public InvoiceSellerDto? Seller { get; set; }

    [JsonPropertyName("priceList")]
    public InvoicePriceListDto? PriceList { get; set; }

    [JsonPropertyName("printingTemplate")]
    public InvoicePrintingTemplateDto? PrintingTemplate { get; set; }

    [JsonPropertyName("payments")]
    public List<InvoicePaymentDto> Payments { get; set; } = [];

    [JsonPropertyName("items")]
    public List<InvoiceItemDto> Items { get; set; } = [];
}