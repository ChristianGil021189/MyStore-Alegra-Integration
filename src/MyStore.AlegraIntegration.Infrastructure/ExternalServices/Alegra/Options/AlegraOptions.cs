namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Options;

public sealed class AlegraOptions
{
    public const string SectionName = "Alegra";

    public string BaseUrl { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ApiToken { get; set; } = string.Empty;
    public AlegraEndpointsOptions Endpoints { get; set; } = new();
}

public sealed class AlegraEndpointsOptions
{
    public string Invoices { get; set; } = string.Empty;
    public string Items { get; set; } = null!;
}