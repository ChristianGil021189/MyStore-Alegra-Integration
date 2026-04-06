using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Application.Interfaces.Services.Products;

public interface IProductDomainMapper
{
    Product Map(
        ProductDto dto,
        ProductCategory productCategory,
        IReadOnlyCollection<ProductPrice> productPrices,
        IReadOnlyCollection<ProductWarehouseStock> productWarehouseStocks);
}