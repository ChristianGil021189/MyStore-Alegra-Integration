using MyStore.AlegraIntegration.Application.Models.Invoices;

namespace MyStore.AlegraIntegration.Application.Interfaces.Services;

public interface ISalesInvoiceSyncService
{
    Task<SalesInvoiceSyncResult> SyncAsync(
        SalesInvoiceSyncRequest request,
        CancellationToken cancellationToken = default);
}