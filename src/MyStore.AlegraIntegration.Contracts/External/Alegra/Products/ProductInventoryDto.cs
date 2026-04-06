namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

public class ProductInventoryDto
{
    public decimal? InitialQuantity { get; set; }
    public DateOnly? InitialQuantityDate { get; set; }
    public string Unit { get; set; } = null!;
    public decimal? UnitCost { get; set; }
    public decimal? AvailableQuantity { get; set; }
    public List<ProductWarehouseDto> Warehouses { get; set; } = new();
}