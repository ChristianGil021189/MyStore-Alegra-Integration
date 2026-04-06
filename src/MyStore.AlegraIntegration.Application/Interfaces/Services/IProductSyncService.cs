using MyStore.AlegraIntegration.Application.Models.Products;

namespace MyStore.AlegraIntegration.Application.Interfaces.Services;

public interface IProductSyncService
{
    Task<ProductSyncResult> SyncAsync(
        ProductSyncRequest request,
        CancellationToken cancellationToken = default);
}   