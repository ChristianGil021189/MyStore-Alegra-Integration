using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Application.Interfaces.Services.Products;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;
using MyStore.AlegraIntegration.Domain.Entities;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Resolvers;

public sealed class ProductReferenceResolver : IProductReferenceResolver
{
    private readonly AlegraIntegrationDbContext _dbContext;

    public ProductReferenceResolver(AlegraIntegrationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ProductCategory> ResolveProductCategoryAsync(
        ProductCategoryDto categoryDto,
        CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.ProductCategories
            .FirstOrDefaultAsync(
                x => x.AlegraId == categoryDto.Id.ToString(),
                cancellationToken);

        if (category is not null)
        {
            category.Name = categoryDto.Name;
            category.Description = categoryDto.Description;
            category.Status = categoryDto.Status;

            return category;
        }

        category = new ProductCategory
        {
            AlegraId = categoryDto.Id.ToString(),
            Name = categoryDto.Name,
            Description = categoryDto.Description,
            Status = categoryDto.Status
        };

        _dbContext.ProductCategories.Add(category);

        return category;
    }

    public async Task<PriceList> ResolvePriceListAsync(
        ProductPriceDto priceDto,
        CancellationToken cancellationToken = default)
    {
        var priceList = await _dbContext.PriceLists
            .FirstOrDefaultAsync(
                x => x.AlegraId == priceDto.IdPriceList,
                cancellationToken);

        if (priceList is not null)
        {
            priceList.Name = priceDto.Name;
            return priceList;
        }

        priceList = new PriceList
        {
            AlegraId = priceDto.IdPriceList,
            Name = priceDto.Name
        };

        _dbContext.PriceLists.Add(priceList);

        return priceList;
    }

    public async Task<Warehouse> ResolveWarehouseAsync(
        ProductWarehouseDto warehouseDto,
        CancellationToken cancellationToken = default)
    {
        var warehouse = await _dbContext.Warehouses
            .FirstOrDefaultAsync(
                x => x.AlegraId == warehouseDto.Id,
                cancellationToken);

        if (warehouse is not null)
        {
            warehouse.Name = warehouseDto.Name;
            return warehouse;
        }

        warehouse = new Warehouse
        {
            AlegraId = warehouseDto.Id,
            Name = warehouseDto.Name
        };

        _dbContext.Warehouses.Add(warehouse);

        return warehouse;
    }
}