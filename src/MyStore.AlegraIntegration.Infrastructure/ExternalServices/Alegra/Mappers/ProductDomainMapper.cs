using MyStore.AlegraIntegration.Application.Interfaces.Services.Products;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;
using MyStore.AlegraIntegration.Domain.Entities;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Mappers;

public sealed class ProductDomainMapper : IProductDomainMapper
{
    public Product Map(
        ProductDto dto,
        ProductCategory productCategory,
        IReadOnlyCollection<ProductPrice> productPrices,
        IReadOnlyCollection<ProductWarehouseStock> productWarehouseStocks)
    {
        return new Product
        {
            AlegraId = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            Reference = dto.Reference,
            Status = dto.Status,
            CalculationScale = dto.CalculationScale,
            UnitCost = dto.Inventory.UnitCost ?? 0,
            AvailableQuantity = dto.Inventory.AvailableQuantity ?? 0,
            Type = dto.Type,
            ItemType = dto.ItemType,
            ProductKey = dto.ProductKey,
            ProductCategory = productCategory,
            ProductPrices = productPrices.ToList(),
            ProductWarehouseStocks = productWarehouseStocks.ToList()
        };
    }
}