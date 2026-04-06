using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

namespace MyStore.AlegraIntegration.Application.Interfaces.External.Alegra;

public interface IAlegraProductApiClient
{
    Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(
        int start = 0,
        int limit = 30,
        CancellationToken cancellationToken = default);
}