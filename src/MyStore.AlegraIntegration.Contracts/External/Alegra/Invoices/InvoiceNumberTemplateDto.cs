using System.Text.Json.Serialization;

namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

public sealed class InvoiceNumberTemplateDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("prefix")]
    public string? Prefix { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("documentType")]
    public string? DocumentType { get; set; }

    [JsonPropertyName("fullNumber")]
    public string? FullNumber { get; set; }

    [JsonPropertyName("formattedNumber")]
    public string? FormattedNumber { get; set; }
}