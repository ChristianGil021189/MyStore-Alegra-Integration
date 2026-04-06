namespace MyStore.AlegraIntegration.Domain.Entities;

public class ProductWarehouseStock
{
    public int Id { get; set; }
    public decimal InitialQuantity { get; set; }
    public decimal AvailableQuantity { get; set; }
    public decimal? MinQuantity { get; set; }
    public decimal? MaxQuantity { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
}