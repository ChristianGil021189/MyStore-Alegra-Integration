using Microsoft.EntityFrameworkCore;
using MyStore.AlegraIntegration.Application.Interfaces.Services.Products;
using MyStore.AlegraIntegration.Contracts.External.Alegra.Products;
using MyStore.AlegraIntegration.Domain.Entities;
using MyStore.AlegraIntegration.Infrastructure.Persistence.Contexts;

namespace MyStore.AlegraIntegration.Infrastructure.ExternalServices.Alegra.Services;

public sealed class ProductPersistenceService : IProductPersistenceService
{
    private readonly AlegraIntegrationDbContext _dbContext;
    private readonly IProductReferenceResolver _productReferenceResolver;
    private readonly IProductDomainMapper _productDomainMapper;

    public ProductPersistenceService(
        AlegraIntegrationDbContext dbContext,
        IProductReferenceResolver productReferenceResolver,
        IProductDomainMapper productDomainMapper)
    {
        _dbContext = dbContext;
        _productReferenceResolver = productReferenceResolver;
        _productDomainMapper = productDomainMapper;
    }

    public async Task PersistAsync(
        ProductDto productDto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(productDto);

        var productCategory = await _productReferenceResolver.ResolveProductCategoryAsync(
            productDto.ItemCategory,
            cancellationToken);

        var productPrices = await BuildProductPricesAsync(
            productDto.Price,
            cancellationToken);

        var productWarehouseStocks = await BuildProductWarehouseStocksAsync(
            productDto.Inventory.Warehouses,
            cancellationToken);

        var product = _productDomainMapper.Map(
            productDto,
            productCategory,
            productPrices,
            productWarehouseStocks);

        var existingProduct = await _dbContext.Products
            .Include(x => x.ProductPrices)
            .Include(x => x.ProductWarehouseStocks)
            .FirstOrDefaultAsync(
                x => x.AlegraId == product.AlegraId,
                cancellationToken);

        if (existingProduct is null)
        {
            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return;
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Reference = product.Reference;
        existingProduct.Status = product.Status;
        existingProduct.CalculationScale = product.CalculationScale;
        existingProduct.UnitCost = product.UnitCost;
        existingProduct.AvailableQuantity = product.AvailableQuantity;
        existingProduct.Type = product.Type;
        existingProduct.ItemType = product.ItemType;
        existingProduct.ProductKey = product.ProductKey;
        existingProduct.ProductCategoryId = productCategory.Id;

        _dbContext.ProductPrices.RemoveRange(existingProduct.ProductPrices);
        _dbContext.ProductWarehouseStocks.RemoveRange(existingProduct.ProductWarehouseStocks);

        await _dbContext.SaveChangesAsync(cancellationToken);

        existingProduct.ProductPrices = productPrices.ToList();
        existingProduct.ProductWarehouseStocks = productWarehouseStocks.ToList();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public void ClearTracking()
    {
        _dbContext.ChangeTracker.Clear();
    }

    private async Task<IReadOnlyCollection<ProductPrice>> BuildProductPricesAsync(
        IReadOnlyCollection<ProductPriceDto> priceDtos,
        CancellationToken cancellationToken)
    {
        var productPrices = new List<ProductPrice>();

        foreach (var priceDto in priceDtos)
        {
            var priceList = await _productReferenceResolver.ResolvePriceListAsync(
                priceDto,
                cancellationToken);

            productPrices.Add(new ProductPrice
            {
                Price = priceDto.Price ?? 0,
                PriceType = priceDto.Type,
                IsMain = priceDto.Main,
                IsEdited = priceDto.Edited,
                PriceList = priceList
            });
        }

        return productPrices;
    }

    private async Task<IReadOnlyCollection<ProductWarehouseStock>> BuildProductWarehouseStocksAsync(
        IReadOnlyCollection<ProductWarehouseDto> warehouseDtos,
        CancellationToken cancellationToken)
    {
        var productWarehouseStocks = new List<ProductWarehouseStock>();

        foreach (var warehouseDto in warehouseDtos)
        {
            var warehouse = await _productReferenceResolver.ResolveWarehouseAsync(
                warehouseDto,
                cancellationToken);

            productWarehouseStocks.Add(new ProductWarehouseStock
            {
                InitialQuantity = warehouseDto.InitialQuantity ?? 0,
                AvailableQuantity = warehouseDto.AvailableQuantity ?? 0,
                MinQuantity = warehouseDto.MinQuantity,
                MaxQuantity = warehouseDto.MaxQuantity,
                Warehouse = warehouse
            });
        }

        return productWarehouseStocks;
    }
}