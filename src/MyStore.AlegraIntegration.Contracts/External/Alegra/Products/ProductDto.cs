namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

public class ProductDto
{
    public string Id { get; set; } = null!;
    public ProductCategoryDto ItemCategory { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Reference { get; set; } = null!;
    public string Status { get; set; } = null!;
    public int CalculationScale { get; set; }
    public List<ProductPriceDto> Price { get; set; } = new();
    public ProductInventoryDto Inventory { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string? ItemType { get; set; }
    public string? ProductKey { get; set; }
}