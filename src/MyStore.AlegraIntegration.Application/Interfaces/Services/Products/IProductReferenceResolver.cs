using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Application.Interfaces.Services.Products;

public interface IProductReferenceResolver
{
    Task<ProductCategory> ResolveProductCategoryAsync(
        ProductCategoryDto categoryDto,
        CancellationToken cancellationToken = default);

    Task<PriceList> ResolvePriceListAsync(
        ProductPriceDto priceDto,
        CancellationToken cancellationToken = default);

    Task<Warehouse> ResolveWarehouseAsync(
        ProductWarehouseDto warehouseDto,
        CancellationToken cancellationToken = default);
}