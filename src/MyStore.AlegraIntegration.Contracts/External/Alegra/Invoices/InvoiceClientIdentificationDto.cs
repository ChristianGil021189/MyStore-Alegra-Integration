using System.Text.Json.Serialization;

namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

public sealed class InvoiceClientIdentificationDto
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }
}