using MyStore.AlegraIntegration.Contracts.External.Alegra.Invoices;

namespace MyStore.AlegraIntegration.Application.Services.Invoices;

public interface IInvoicePersistenceService
{
    Task PersistAsync(InvoiceDto invoiceDto, CancellationToken cancellationToken = default);

    void ClearTracking();
}