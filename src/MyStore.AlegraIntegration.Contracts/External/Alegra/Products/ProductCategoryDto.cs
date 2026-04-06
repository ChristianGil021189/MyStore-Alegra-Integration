namespace MyStore.AlegraIntegration.Contracts.External.Alegra.Products;

public class ProductCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Status { get; set; } = null!;
}