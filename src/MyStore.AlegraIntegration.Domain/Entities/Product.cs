namespace MyStore.AlegraIntegration.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Reference { get; set; } = null!;
    public string Status { get; set; } = null!;
    public int CalculationScale { get; set; }
    public decimal UnitCost { get; set; }
    public decimal AvailableQuantity { get; set; }
    public string Type { get; set; } = null!;
    public string? ItemType { get; set; }
    public string? ProductKey { get; set; }

    public int ProductCategoryId { get; set; }
    public ProductCategory ProductCategory { get; set; } = null!;

    public ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();
    public ICollection<ProductWarehouseStock> ProductWarehouseStocks { get; set; } = new List<ProductWarehouseStock>();
}