using System.Text.Json.Serialization;

namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

public sealed class InvoiceClientAddressDto
{
    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("department")]
    public string? Department { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }
}