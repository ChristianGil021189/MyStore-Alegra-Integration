using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

namespace MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;

public interface IAlegraInvoiceApiClient
{
    Task<IReadOnlyCollection<InvoiceDto>> GetInvoicesAsync(
        int start = 0,
        int limit = 30,
        CancellationToken cancellationToken = default);
}