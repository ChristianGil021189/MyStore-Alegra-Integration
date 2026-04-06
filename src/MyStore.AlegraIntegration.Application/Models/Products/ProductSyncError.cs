namespace MyStore.AlegraIntegration.Application.Models.Products;

public sealed class ProductSyncError
{
    public string AlegraProductId { get; set; } = null!;
    public string Message { get; set; } = null!;
}