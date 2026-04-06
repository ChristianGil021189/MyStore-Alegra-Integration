using System.Text.Json.Serialization;

namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

public sealed class InvoiceClientDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("identification")]
    public string? Identification { get; set; }

    [JsonPropertyName("phonePrimary")]
    public string? PhonePrimary { get; set; }

    [JsonPropertyName("phoneSecondary")]
    public string? PhoneSecondary { get; set; }

    [JsonPropertyName("fax")]
    public string? Fax { get; set; }

    [JsonPropertyName("mobile")]
    public string? Mobile { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("regime")]
    public string? Regime { get; set; }

    [JsonPropertyName("identificationType")]
    public string? IdentificationType { get; set; }

    [JsonPropertyName("address")]
    public InvoiceClientAddressDto? Address { get; set; }

    [JsonPropertyName("branchOffice")]
    public string? BranchOffice { get; set; }

    [JsonPropertyName("kindOfPerson")]
    public string? KindOfPerson { get; set; }

    [JsonPropertyName("identificationObject")]
    public InvoiceClientIdentificationDto? IdentificationObject { get; set; }
}