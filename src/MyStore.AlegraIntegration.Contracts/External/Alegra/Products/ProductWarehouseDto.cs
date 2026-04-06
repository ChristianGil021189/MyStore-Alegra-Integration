namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

public class ProductWarehouseDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Observations { get; set; }
    public bool IsDefault { get; set; }
    public string Status { get; set; } = null!;
    public string? CostCenter { get; set; }
    public string? Address { get; set; }
    public decimal? InitialQuantity { get; set; }
    public decimal? AvailableQuantity { get; set; }
    public decimal? MinQuantity { get; set; }
    public decimal? MaxQuantity { get; set; }
}