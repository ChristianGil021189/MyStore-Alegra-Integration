using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

namespace MyStore.AlegraIntegration.Application.Interfaces.Services.Products;

public interface IProductPersistenceService
{
    Task PersistAsync(
        ProductDto productDto,
        CancellationToken cancellationToken = default);

    void ClearTracking();
}