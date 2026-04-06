namespace MyStore.AlegraIntegration.Domain.Entities;

public class ProductCategory
{
    public int Id { get; set; }
    public string AlegraId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public string Status { get; set; } = null!;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}