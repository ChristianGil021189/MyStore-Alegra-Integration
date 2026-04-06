using System.Text.Json;
using Microsoft.Extensions.Options;
using MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;
using MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Options;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Clients;

public sealed class AlegraInvoiceApiClient : IAlegraInvoiceApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IAlegraApiClient _alegraApiClient;
    private readonly AlegraOptions _options;

    public AlegraInvoiceApiClient(
        IAlegraApiClient alegraApiClient,
        IOptions<AlegraOptions> options)
    {
        _alegraApiClient = alegraApiClient;
        _options = options.Value;
    }

    public async Task<IReadOnlyCollection<InvoiceDto>> GetInvoicesAsync(
        int start = 0,
        int limit = 30,
        CancellationToken cancellationToken = default)
    {
        var relativePath = $"{_options.Endpoints.Invoices}?start={start}&limit={limit}";

        var responseContent = await _alegraApiClient.GetAsync(
            relativePath,
            cancellationToken);

        var invoices = JsonSerializer.Deserialize<List<InvoiceDto>>(responseContent, JsonOptions);

        return invoices ?? [];
    }
}