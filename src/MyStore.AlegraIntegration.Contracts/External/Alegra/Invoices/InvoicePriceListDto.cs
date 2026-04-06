using System.Text.Json.Serialization;

namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

public sealed class InvoicePriceListDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}